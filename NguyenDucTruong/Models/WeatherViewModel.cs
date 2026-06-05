namespace NguyenDucTruong.Models
{
    public class WeatherViewModel
    {
        public string? SearchText { get; set; }

        public string? ErrorMessage { get; set; }

        public string LocationName { get; set; } = string.Empty;

        public double Temperature { get; set; }

        public string WeatherStatus { get; set; } = string.Empty;

        public int Humidity { get; set; }

        public double WindSpeed { get; set; }

        public List<ForecastDayViewModel> ForecastDays { get; set; } = new List<ForecastDayViewModel>();

        public bool HasResult => !string.IsNullOrWhiteSpace(LocationName);
    }
}
