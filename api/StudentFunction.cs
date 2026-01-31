using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;

public class StudentFunction
{
    private readonly IConfiguration _configuration;
    private readonly ILogger _logger;

    public StudentFunction(IConfiguration configuration, ILoggerFactory loggerFactory)
    {
        _configuration = configuration;
        _logger = loggerFactory.CreateLogger<StudentFunction>();
    }

    [Function("TestDatabaseConnection")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);

        string connectionString = _configuration["SqlConnectionString"];

        try
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await response.WriteStringAsync("✅ CONNECT AZURE SQL SUCCESS");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            response.StatusCode = HttpStatusCode.InternalServerError;
            await response.WriteStringAsync("❌ SQL ERROR: " + ex.Message);
        }

        return response;
    }
}
