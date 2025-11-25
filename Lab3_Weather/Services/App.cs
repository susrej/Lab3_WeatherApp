using CsvHelper;
using CsvHelper.Configuration;
using Lab3_Weather.Data;
using Lab3_Weather.Models;
using Microsoft.Identity.Client;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Lab3_Weather.Services
{
    public static class App
    {

        public static void ShowMenu(WeatherContext context)
        {
           
            bool running = true;
            while (running)
            {
                Console.Clear();
                //Utomhus
                Console.WriteLine("• Utomhus:");
                Console.WriteLine(" 1. Medeltemperatur för valt datum");
                Console.WriteLine(" 2. Sortering av varmaste till kallaste dagen (medeltemperatur per dag)");
                Console.WriteLine(" 3. Sortering av torraste till fuktigaste dagen (medelluftfuktighet per dag)");
                Console.WriteLine(" 4. Sortering av minst till störst risk för mögel");
                Console.WriteLine(" 5. Datum för meteorologisk Höst");
                Console.WriteLine(" 6. Datum för meteorologisk Vinter\n");

                //Inomhus
                Console.WriteLine("\n• Inomhus:");
                Console.WriteLine(" 7. Medeltemperatur för valt datum");
                Console.WriteLine(" 8. Sortering av varmaste till kallaste dagen (medeltemperatur per dag)");
                Console.WriteLine(" 9. Sortering av torraste till fuktigaste dagen (medelluftfuktighet per dag)");
                Console.WriteLine("10. Sortering av minst till störst risk för mögel\n");

                Console.WriteLine("0. Avsluta");
                Console.Write("Val: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AverageTemp(context, "Ute");
                        break;
                    case "2":
                        SortByTemp(context, "Ute");
                        break;
                    case "3":
                        SortByHumidity(context, "Ute");
                        break;
                    case "4":
                        SortByMoldRisk(context, "Ute");
                        break;
                    case "5":
                        MeteorologicalAutumn(context, "Ute");
                        break;
                    case "6":
                        MeteorologicalWinter(context, "Ute");
                        break;
                    case "7":
                        AverageTemp(context, "Inne");
                        break;
                    case "8":
                        SortByTemp(context, "Inne");
                        break;
                    case "9":
                        SortByHumidity(context, "Inne");
                        break;
                    case "10":
                        SortByMoldRisk(context, "Inne");
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Felaktig inmatning");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nTryck valfri tangent för att gå tillbaka till menyn...");
                    Console.ReadKey();
                }
            }
        }
        //Metod för att beräkna medeltemperatur för valt datum
        private static void AverageTemp(WeatherContext context, string location)
        {
            Console.Clear();
            Console.Write("Ange datum (yyyy-MM-dd): ");
            var input = Console.ReadLine();

            if (!DateTime.TryParse(input, out DateTime date))
            {
                Console.WriteLine("Felaktigt datumformat.");
                return;
            }

            var temps = context.WeatherRecords
                .Where(r => r.Date.Date == date.Date && r.Location == location && r.Temperature.HasValue)
                .Select(r => r.Temperature.Value);

            if (!temps.Any())
            {
                Console.WriteLine($"Ingen data för {location} den {date:yyyy-MM-dd}.");
                return;
            }

            Console.WriteLine($"Medeltemperatur för {location} den {date:yyyy-MM-dd}: {temps.Average():0.0} °C");
        }

        //Metod för att sortera ut varmaste till kallaste dag
        public static void SortByTemp(WeatherContext context, string location)
        {
            // Gruppera per datum och plats, räkna medeltemperatur
            var result = context.WeatherRecords
                .Where(r => r.Location == location && r.Temperature.HasValue)
                .GroupBy(r => new { r.Date.Date, r.Location })
                .Select(g => new
                {
                    Date = g.Key.Date,
                    Location = g.Key.Location,
                    AvgTemp = g.Average(r => r.Temperature.Value)
                })
                .OrderByDescending(x => x.AvgTemp) // Varmaste först
                .ToList();

            Console.WriteLine("\nVarmaste till kallaste dag per plats:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Date:yyyy-MM-dd} | {item.Location} | Medeltemp: {item.AvgTemp:0.0} °C");
            }
        }

        //Metod för att sortera torraste till fuktigaste dag
        private static void SortByHumidity(WeatherContext context, string location)
        {
            var result = context.WeatherRecords
                .Where(r => r.Location == location && r.Humidity.HasValue)
                .GroupBy(r => new { r.Date.Date, r.Location })
                .Select(g => new
                {
                    Date = g.Key.Date,
                    Location = g.Key.Location,
                    AvgHumidity = g.Average(r => r.Humidity.Value)
                })
                .OrderBy(x => x.AvgHumidity) // Torrast först
                .ToList();

            Console.WriteLine("\nTorraste till fuktigaste dagar per plats:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Date:yyyy-MM-dd} | {item.Location} | Avg Humidity: {item.AvgHumidity:0.0}%");
            }
        }

        //Metod för att beräkna och sortera dagarna från lägst till högst mögelrisk per plats
        public static void SortByMoldRisk(WeatherContext context, string location)
        {
            // Hämta allt för platsen till minnet
            var data = context.WeatherRecords
                .Where(r => r.Location == location
                         && r.Temperature.HasValue
                         && r.Humidity.HasValue)
                .ToList(); 

            // Grupp & sortera i C#
            var result = data
                .GroupBy(r => r.Date.Date)   // Gruppera per dag
                .Select(g => new
                {
                    Date = g.Key,
                    Location = location,
                    AvgMoldRisk = g.Average(r =>
                        WeatherRecord.MoldRisk(
                            r.Humidity!.Value,
                            r.Temperature!.Value))
                })
                .OrderBy(x => x.AvgMoldRisk)
                .ToList();

            Console.WriteLine("\nLägst till högst mögelrisk per plats:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Date:yyyy-MM-dd} | {item.Location} | Avg Mold Risk: {item.AvgMoldRisk:0.0}");
            }
        }

        public static void MeteorologicalAutumn(WeatherContext context, string location)
        {
            // Hämta dagliga medeltemperaturer utomhus
            var dailyAverage = context.WeatherRecords
                .Where(r => r.Location == location && r.Temperature.HasValue)
                .GroupBy(r => r.Date.Date)
                .Select(g => new { Date = g.Key, AvgTemp = g.Average(r => r.Temperature.Value) })
                .OrderBy(x => x.Date)
                .ToList();

            int consecutiveDays = 0;
            DateTime? autumnStart = null;

            foreach (var day in dailyAverage)
            {
                // Temperatur mellan 0°C och 10°C räknas mot höst
                if (day.AvgTemp < 10.0 && day.AvgTemp > 0.0)
                {
                    consecutiveDays++;
                    if (consecutiveDays == 5)
                    {
                        autumnStart = day.Date.AddDays(-4); // första dagen av fem
                        break;
                    }
                }
                else
                {
                    consecutiveDays = 0; // period bryts om temperaturen går över 10 eller under 0
                }
            }

            if (autumnStart.HasValue)
                Console.WriteLine($"Meteorologisk höst startade den {autumnStart.Value:yyyy-MM-dd}.");
            else
                Console.WriteLine($"Meteorologisk höst har inte inträffat detta år.");
        }

        public static void MeteorologicalWinter(WeatherContext context, string location)
        {
            // Beräknar startdatum för meteorologisk vinter (fem dygn i rad med medeltemp <= 0°C)
            // Om ingen period hittas före 15 februari, skrivs att vintern har uteblivit

            var dailyAverage = context.WeatherRecords
                .Where(r => r.Location == location && r.Temperature.HasValue)
                .GroupBy(r => r.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    AvgTemp = g.Average(r => r.Temperature.Value)
                })
                .OrderBy(x => x.Date)
                .ToList();

            int consecutiveDays = 0;
            DateTime? winterStart = null;

            foreach (var day in dailyAverage)
            {
                if (day.AvgTemp <= 0.0)
                {
                    consecutiveDays++;
                    if (consecutiveDays == 5)
                    {
                        winterStart = day.Date.AddDays(-4); // första dagen i femdagarsperioden
                        break;
                    }
                }
                else
                {
                    consecutiveDays = 0;
                }

                // Kontrollera om vi passerat 15 februari
                if (day.Date > new DateTime(day.Date.Year, 2, 15))
                    break;
            }

            if (winterStart.HasValue)
                Console.WriteLine($"Meteorologisk vinter startade den {winterStart.Value:yyyy-MM-dd}.");
            else
                Console.WriteLine($"Meteorologisk vinter har uteblivit detta år.");
        }

    }
}

