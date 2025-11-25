using Microsoft.EntityFrameworkCore;


namespace Lab3_Weather.Models
{
    public class WeatherRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public double? Temperature { get; set; } 
        public double? Humidity { get; set; }

        //Metod för att räkna ut mögelrisk
        public static double MoldRisk(double? humidity, double? temperature)
        {
            if (!humidity.HasValue || !temperature.HasValue) return 0;

            // Säkerställ värden ≥0
            double hum = Math.Max(humidity.Value, 0);
            double temp = Math.Max(temperature.Value, 0);

            // Ny baslinje: RH 30% → 0, 100% → 1
            double humidityFactor = (hum - 30) / 70.0;
            humidityFactor = Math.Max(0, humidityFactor); // inga negativa värden

            // Temperaturfaktor: temp 0°C → 0, 25°C → 1
            double tempFactor = temp / 25.0;
            tempFactor = Math.Min(1, tempFactor);       // max 1

            // Beräkna risk
            double risk = humidityFactor * tempFactor * 100.0;

            // Clamp 0–100
            risk = Math.Max(0, Math.Min(100, risk));

            return Math.Round(risk, 1);
        }
    }
}
