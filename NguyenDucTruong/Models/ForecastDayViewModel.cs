namespace NguyenDucTruong.Models
{
    public class ForecastDayViewModel
    {
        public string Date { get; set; } = string.Empty;

        public double MaxTemperature { get; set; }

        public double MinTemperature { get; set; }

        public string WeatherStatus { get; set; } = string.Empty;
    }
}
