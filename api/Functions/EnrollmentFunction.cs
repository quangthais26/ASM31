using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace api.Functions
{
    public class EnrollmentFunction
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public EnrollmentFunction(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            _configuration = configuration;
            _logger = loggerFactory.CreateLogger<EnrollmentFunction>();
        }

        // =========================
        // GET ALL ENROLLMENTS (JOIN)
        // =========================
        [Function("GetEnrollments")]
        public async Task<HttpResponseData> GetEnrollments(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "enrollments")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            var enrollments = new System.Collections.Generic.List<object>();

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var sql = @"
                SELECT 
                    e.Id,
                    s.Id AS StudentId,
                    s.Name AS StudentName,
                    c.Id AS CourseId,
                    c.Name AS CourseName
                FROM Enrollments e
                JOIN Students s ON e.StudentId = s.Id
                JOIN Courses c ON e.CourseId = c.Id";

            var cmd = new SqlCommand(sql, conn);
            var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                enrollments.Add(new
                {
                    Id = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    StudentName = reader.GetString(2),
                    CourseId = reader.GetInt32(3),
                    CourseName = reader.GetString(4)
                });
            }

            await response.WriteAsJsonAsync(enrollments);
            return response;
        }

        // =========================
        // CREATE ENROLLMENT
        // =========================
        [Function("CreateEnrollment")]
        public async Task<HttpResponseData> CreateEnrollment(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "enrollments")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var enrollment = JsonSerializer.Deserialize<EnrollmentDto>(body);

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)", conn);
            cmd.Parameters.AddWithValue("@StudentId", enrollment!.StudentId);
            cmd.Parameters.AddWithValue("@CourseId", enrollment.CourseId);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                response.StatusCode = System.Net.HttpStatusCode.Created;
                await response.WriteStringAsync("Enrollment created");
            }
            catch (SqlException ex)
            {
                response.StatusCode = System.Net.HttpStatusCode.BadRequest;
                await response.WriteStringAsync(ex.Message);
            }

            return response;
        }

        // =========================
        // DELETE ENROLLMENT
        // =========================
        [Function("DeleteEnrollment")]
        public async Task<HttpResponseData> DeleteEnrollment(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "enrollments/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "DELETE FROM Enrollments WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            var rows = await cmd.ExecuteNonQueryAsync();
            if (rows == 0)
            {
                response.StatusCode = System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync("Enrollment not found");
                return response;
            }

            await response.WriteStringAsync("Enrollment deleted");
            return response;
        }
    }

    // DTO đúng với bảng Enrollments
    public class EnrollmentDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
}
