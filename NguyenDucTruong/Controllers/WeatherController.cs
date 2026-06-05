using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using NguyenDucTruong.Models;

namespace NguyenDucTruong.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WeatherController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new WeatherViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(WeatherViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.SearchText))
            {
                model.ErrorMessage = "Vui long nhap ten thanh pho hoac toa do.";
                return View(model);
            }

            try
            {
                var location = await GetLocationAsync(model.SearchText.Trim());

                if (location == null)
                {
                    model.ErrorMessage = "Khong tim thay dia diem. Vui long thu lai.";
                    return View(model);
                }

                var result = await GetWeatherAsync(location);
                result.SearchText = model.SearchText;

                return View(result);
            }
            catch
            {
                model.ErrorMessage = "Khong the lay du lieu thoi tiet luc nay.";
                return View(model);
            }
        }

        private async Task<LocationInfo?> GetLocationAsync(string searchText)
        {
            if (TryReadCoordinates(searchText, out var latitude, out var longitude))
            {
                return new LocationInfo
                {
                    Name = $"Toa do {latitude}, {longitude}",
                    Latitude = latitude,
                    Longitude = longitude
                };
            }

            var url = "https://geocoding-api.open-meteo.com/v1/search"
                + $"?name={Uri.EscapeDataString(searchText)}&count=1&language=vi&format=json";

            var httpClient = _httpClientFactory.CreateClient();
            var json = await httpClient.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<GeoResponse>(json, GetJsonOptions());
            var firstResult = data?.Results?.FirstOrDefault();

            if (firstResult == null)
            {
                return null;
            }

            return new LocationInfo
            {
                Name = BuildLocationName(firstResult),
                Latitude = firstResult.Latitude,
                Longitude = firstResult.Longitude
            };
        }

        private async Task<WeatherViewModel> GetWeatherAsync(LocationInfo location)
        {
            var latitude = location.Latitude.ToString(CultureInfo.InvariantCulture);
            var longitude = location.Longitude.ToString(CultureInfo.InvariantCulture);

            var url = "https://api.open-meteo.com/v1/forecast"
                + $"?latitude={latitude}&longitude={longitude}"
                + "&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m"
                + "&daily=weather_code,temperature_2m_max,temperature_2m_min"
                + "&forecast_days=5&timezone=auto";

            var httpClient = _httpClientFactory.CreateClient();
            var json = await httpClient.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<WeatherResponse>(json, GetJsonOptions());

            var model = new WeatherViewModel
            {
                LocationName = location.Name,
                Temperature = data?.Current?.Temperature2m ?? 0,
                Humidity = data?.Current?.RelativeHumidity2m ?? 0,
                WindSpeed = data?.Current?.WindSpeed10m ?? 0,
                WeatherStatus = GetWeatherStatus(data?.Current?.WeatherCode ?? 0)
            };

            if (data?.Daily?.Time != null)
            {
                for (var i = 0; i < data.Daily.Time.Count; i++)
                {
                    model.ForecastDays.Add(new ForecastDayViewModel
                    {
                        Date = data.Daily.Time[i],
                        MaxTemperature = data.Daily.Temperature2mMax.ElementAtOrDefault(i),
                        MinTemperature = data.Daily.Temperature2mMin.ElementAtOrDefault(i),
                        WeatherStatus = GetWeatherStatus(data.Daily.WeatherCode.ElementAtOrDefault(i))
                    });
                }
            }

            return model;
        }

        private static bool TryReadCoordinates(string text, out double latitude, out double longitude)
        {
            latitude = 0;
            longitude = 0;

            var parts = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            return parts.Length == 2
                && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out latitude)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out longitude);
        }

        private static string BuildLocationName(GeoLocation location)
        {
            var parts = new List<string?> { location.Name, location.Admin1, location.Country };

            return string.Join(", ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
        }

        private static string GetWeatherStatus(int code)
        {
            return code switch
            {
                0 => "Troi quang",
                1 or 2 or 3 => "Co may",
                45 or 48 => "Suong mu",
                51 or 53 or 55 => "Mua phun",
                61 or 63 or 65 => "Mua",
                71 or 73 or 75 => "Tuyet roi",
                80 or 81 or 82 => "Mua rao",
                95 or 96 or 99 => "Giong bao",
                _ => "Khong xac dinh"
            };
        }

        private static JsonSerializerOptions GetJsonOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        private class LocationInfo
        {
            public string Name { get; set; } = string.Empty;

            public double Latitude { get; set; }

            public double Longitude { get; set; }
        }

        private class GeoResponse
        {
            public List<GeoLocation>? Results { get; set; }
        }

        private class GeoLocation
        {
            public string Name { get; set; } = string.Empty;

            public string? Admin1 { get; set; }

            public string? Country { get; set; }

            public double Latitude { get; set; }

            public double Longitude { get; set; }
        }

        private class WeatherResponse
        {
            public CurrentWeather? Current { get; set; }

            public DailyWeather? Daily { get; set; }
        }

        private class CurrentWeather
        {
            [JsonPropertyName("temperature_2m")]
            public double Temperature2m { get; set; }

            [JsonPropertyName("relative_humidity_2m")]
            public int RelativeHumidity2m { get; set; }

            [JsonPropertyName("weather_code")]
            public int WeatherCode { get; set; }

            [JsonPropertyName("wind_speed_10m")]
            public double WindSpeed10m { get; set; }
        }

        private class DailyWeather
        {
            public List<string> Time { get; set; } = new List<string>();

            [JsonPropertyName("weather_code")]
            public List<int> WeatherCode { get; set; } = new List<int>();

            [JsonPropertyName("temperature_2m_max")]
            public List<double> Temperature2mMax { get; set; } = new List<double>();

            [JsonPropertyName("temperature_2m_min")]
            public List<double> Temperature2mMin { get; set; } = new List<double>();
        }
    }
}
