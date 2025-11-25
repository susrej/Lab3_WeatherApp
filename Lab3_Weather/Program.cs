using CsvHelper;
using Lab3_Weather.Data;
using Lab3_Weather.Models;
using Lab3_Weather.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

public class Program
{
    private static void Main(string[] args)
        
    {
        Console.WriteLine("Startar applikationen...\n");

        // --- Hämta CSV-fil ---
        string csvPath = Path.Combine(AppContext.BaseDirectory, "TempFuktData.csv");
        Console.WriteLine($"Söker CSV: {csvPath}");

        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV-filen hittades inte!");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("CSV hittades! Läser in...");

        var csvRecords = ImportCsv(csvPath);
        Console.WriteLine($"Antal rader inlästa: {csvRecords.Count}");

        if (csvRecords.Count > 0)
        {
            Console.WriteLine($"Exempelrad: {csvRecords[0].Date} | {csvRecords[0].Location}");
        }

        // --- Databas ---
        var options = new DbContextOptionsBuilder<WeatherContext>()
     .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=SusanneRejaei_WeatherDB;Trusted_Connection=True;TrustServerCertificate=True;")
     .Options;

        using var context = new WeatherContext(options);

        //Säkerställ att databas existererar
        context.Database.EnsureCreated();


        Console.WriteLine("Sparar data till databas...");
        context.WeatherRecords.AddRange(csvRecords);
            context.SaveChanges();

        Console.WriteLine("Import klar!");

        // --- Visa meny ---
        App.ShowMenu(context);

        Console.WriteLine("\nTryck valfri tangent för att avsluta...");
        Console.ReadKey();
    }

    // ----------------- CSV-import -----------------

    private static List<WeatherRecord> ImportCsv(string filePath)
    {
        var records = new List<WeatherRecord>();

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        csv.Context.RegisterClassMap<WeatherRecordMap>();

        try
        {
            while (csv.Read())
            {
                try
                {
                    var r = csv.GetRecord<WeatherRecord>();
                    if (r != null) records.Add(r);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Fel vid tolkning av rad: " + ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Kritiskt fel vid CSV-läsning: " + ex.Message);
        }

        return records;
       
    }
}