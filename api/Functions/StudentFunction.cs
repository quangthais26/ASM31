using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Collections.Generic;

namespace api.Functions
{
    public class StudentFunction
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public StudentFunction(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            _configuration = configuration;
            _logger = loggerFactory.CreateLogger<StudentFunction>();
        }

        // =========================
        // GET ALL STUDENTS
        // =========================
        [Function("GetStudents")]
        public async Task<HttpResponseData> GetStudents(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "students")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            var students = new List<object>();

            using SqlConnection conn = new SqlConnection(_configuration["SqlConnectionString"]);
            await conn.OpenAsync();

            var cmd = new SqlCommand("SELECT Id, Name, Email FROM Students", conn);
            var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                students.Add(new
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2)
                });
            }

            await response.WriteAsJsonAsync(students);
            return response;
        }

        // =========================
        // CREATE STUDENT
        // =========================
        [Function("CreateStudent")]
        public async Task<HttpResponseData> CreateStudent(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "students")] HttpRequestData req)
        {
            var response = req.CreateResponse();

            try
            {
                string body = await new StreamReader(req.Body).ReadToEndAsync();

                var student = JsonSerializer.Deserialize<StudentDto>(
                    body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (student == null ||
                    string.IsNullOrWhiteSpace(student.Name) ||
                    string.IsNullOrWhiteSpace(student.Email))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Name and Email are required");
                    return response;
                }

                using SqlConnection conn = new SqlConnection(_configuration["SqlConnectionString"]);
                await conn.OpenAsync();

                var cmd = new SqlCommand(
                    "INSERT INTO Students (Name, Email) VALUES (@Name, @Email)",
                    conn);

                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);

                await cmd.ExecuteNonQueryAsync();

                response.StatusCode = HttpStatusCode.Created;
                await response.WriteStringAsync("Student created");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateStudent failed");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(ex.Message);
                return response;
            }
        }

        // =========================
        // UPDATE STUDENT
        // =========================
        [Function("UpdateStudent")]
        public async Task<HttpResponseData> UpdateStudent(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "students/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();

            try
            {
                string body = await new StreamReader(req.Body).ReadToEndAsync();

                var student = JsonSerializer.Deserialize<StudentDto>(
                    body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (student == null ||
                    string.IsNullOrWhiteSpace(student.Name) ||
                    string.IsNullOrWhiteSpace(student.Email))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Name and Email are required");
                    return response;
                }

                using SqlConnection conn = new SqlConnection(_configuration["SqlConnectionString"]);
                await conn.OpenAsync();

                var cmd = new SqlCommand(
                    "UPDATE Students SET Name=@Name, Email=@Email WHERE Id=@Id",
                    conn);

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);

                int rows = await cmd.ExecuteNonQueryAsync();

                if (rows == 0)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    await response.WriteStringAsync("Student not found");
                    return response;
                }

                await response.WriteStringAsync("Student updated");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateStudent failed");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(ex.Message);
                return response;
            }
        }

        // =========================
        // DELETE STUDENT
        // =========================
        [Function("DeleteStudent")]
        public async Task<HttpResponseData> DeleteStudent(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "students/{id:int}")] HttpRequestData req,
            int id)
        {
            var response = req.CreateResponse();

            using SqlConnection conn = new SqlConnection(_configuration["SqlConnectionString"]);
            await conn.OpenAsync();

            var cmd = new SqlCommand("DELETE FROM Students WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            int rows = await cmd.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                await response.WriteStringAsync("Student not found");
                return response;
            }

            await response.WriteStringAsync("Student deleted");
            return response;
        }
    }

    // =========================
    // DTO
    // =========================
    public class StudentDto
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
