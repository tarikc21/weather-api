using WeatherApi.DTOs;

namespace WeatherApi.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherDto> GetWeatherAsync(string city);
    }
}
