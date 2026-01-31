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
    public class CourseFunction
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public CourseFunction(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            _configuration = configuration;
            _logger = loggerFactory.CreateLogger<CourseFunction>();
        }

        // =========================
        // GET ALL COURSES
        // =========================
        [Function("GetCourses")]
        public async Task<HttpResponseData> GetCourses(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "courses")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            var courses = new System.Collections.Generic.List<object>();

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand("SELECT Id, Name, Credit FROM Courses", conn);
            var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(new
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Credit = reader.GetInt32(2)
                });
            }

            await response.WriteAsJsonAsync(courses);
            return response;
        }

        // =========================
        // GET COURSE BY ID
        // =========================
        [Function("GetCourseById")]
        public async Task<HttpResponseData> GetCourseById(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "courses/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "SELECT Id, Name, Credit FROM Courses WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                response.StatusCode = System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync("Course not found");
                return response;
            }

            var course = new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Credit = reader.GetInt32(2)
            };

            await response.WriteAsJsonAsync(course);
            return response;
        }

        // =========================
        // CREATE COURSE
        // =========================
        [Function("CreateCourse")]
        public async Task<HttpResponseData> CreateCourse(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "courses")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var course = JsonSerializer.Deserialize<CourseDto>(body);

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "INSERT INTO Courses (Name, Credit) VALUES (@Name, @Credit)", conn);
            cmd.Parameters.AddWithValue("@Name", course!.Name);
            cmd.Parameters.AddWithValue("@Credit", course.Credit);

            await cmd.ExecuteNonQueryAsync();

            response.StatusCode = System.Net.HttpStatusCode.Created;
            await response.WriteStringAsync("Course created");
            return response;
        }

        // =========================
        // UPDATE COURSE
        // =========================
        [Function("UpdateCourse")]
        public async Task<HttpResponseData> UpdateCourse(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "courses/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var course = JsonSerializer.Deserialize<CourseDto>(body);

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "UPDATE Courses SET Name=@Name, Credit=@Credit WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Name", course!.Name);
            cmd.Parameters.AddWithValue("@Credit", course.Credit);

            var rows = await cmd.ExecuteNonQueryAsync();
            if (rows == 0)
            {
                response.StatusCode = System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync("Course not found");
                return response;
            }

            await response.WriteStringAsync("Course updated");
            return response;
        }

        // =========================
        // DELETE COURSE
        // =========================
        [Function("DeleteCourse")]
        public async Task<HttpResponseData> DeleteCourse(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "courses/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();
            var connStr = _configuration["SqlConnectionString"];

            using SqlConnection conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "DELETE FROM Courses WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            var rows = await cmd.ExecuteNonQueryAsync();
            if (rows == 0)
            {
                response.StatusCode = System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync("Course not found");
                return response;
            }

            await response.WriteStringAsync("Course deleted");
            return response;
        }
    }

    // DTO đúng với DB
    public class CourseDto
    {
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }
    }
}
