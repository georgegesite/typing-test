using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using typing_test.Server.Data;

namespace typing_test.Server.Controllers
{
   
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IConfiguration _configuration;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IConfiguration configuration) 
        {
            _logger = logger;
            _configuration = configuration; 
        }

        //[Authorize]
        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            try
            {
                var results =  Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                }).ToArray();

                _logger.LogInformation(" WeatherForecastController: Generated {ForecastCount} weather forecasts.", results.Length);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError("WeatherForecastController: ", ex.Message);
                _logger.LogError("WeatherForecastController: ", ex.StackTrace);
                throw;
            }
        }
    }
}
