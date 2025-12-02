using Kibana_Logging;
using Microsoft.AspNetCore.Mvc;

namespace TesterSolution.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };
        private ILoggerService _loggerService;

        public WeatherForecastController( ILoggerService loggerService)
        {
            _loggerService = loggerService;    
        }

        Array arr = new Array[2];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            try
            {
                _loggerService.LogInformation("Getting Weather Forecast");
                _loggerService.LogWarning("Warning!! Cyclone approaching...");
                var value = arr.GetValue(30);
            }
            catch (Exception ex)
            {
                _loggerService.LogError($"Exception Occurred: {ex.Message}", ex);
            }


            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
