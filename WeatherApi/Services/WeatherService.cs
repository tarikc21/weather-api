using System.Text.Json;
using WeatherApi.DTOs;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "67d475c04208c298ea367fc82a209c6c";
        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<WeatherDto> GetWeatherAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Error fetching weather");

            var json = await response.Content.ReadAsStringAsync();

            var data = JsonDocument.Parse(json);

            var weather = new WeatherDto
            {
                City = data.RootElement.GetProperty("name").GetString(),
                Temperature = data.RootElement.GetProperty("main").GetProperty("temp").GetDouble(),
                Description = data.RootElement.GetProperty("weather")[0].GetProperty("description").GetString()
            };

            return weather;
        }

    }
}
