using System;
using System.Collections.Generic;

namespace EmployeeTimeTrackingSystem
{
    abstract class WorkHoursCalculator
    {
        public abstract double ComputeHours(DateTime timeIn, DateTime timeOut);
    }

    class HoursCalculator : WorkHoursCalculator
    {
        public override double ComputeHours(DateTime timeIn, DateTime timeOut)
        {
            return (timeOut - timeIn).TotalHours;
        }
    }

    class Employee
    {
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Location { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
    }

    class Program
    {
        static Dictionary<string, string> EmployeeRecord = new Dictionary<string, string>();

        static void Main(string[] args)
        {
            Console.Write("Enter Employee Number: ");
            string empNum = Console.ReadLine();

            Console.Write("Enter Employee Name: ");
            string empName = Console.ReadLine();

            Console.Write("Enter Location (Philippines / United States / India): ");
            string location = Console.ReadLine();

            TimeZoneInfo tz = GetTimeZone(location);
            if (tz == null)
            {
                Console.WriteLine("Invalid location.");
                return;
            }

            DateTime timeIn = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

            Console.WriteLine("\nTime-In Recorded:");
            Console.WriteLine(timeIn.ToString("MM/dd/yyyy hh:mm:ss tt"));

            Console.Write("\nPress ENTER to Time-Out...");
            Console.ReadLine();

            DateTime timeOut = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

            HoursCalculator calc = new HoursCalculator();
            double totalHours = calc.ComputeHours(timeIn, timeOut);

            string note = GenerateNote(totalHours);

            string record = $@"
Employee Number: {empNum}
Name: {empName}
Location: {location}
Time-In: {timeIn:MM/dd/yyyy hh:mm:ss tt}
Time-Out: {timeOut:MM/dd/yyyy hh:mm:ss tt}
Total Hours: {totalHours:F2}
Note: {note}
";

            EmployeeRecord[empNum] = record;

            Console.WriteLine("\n--- Employee Log ---");
            Console.WriteLine(record);
        }

        static TimeZoneInfo GetTimeZone(string location)
        {
            switch (location.ToLower())
            {
                case "philippines":
                    return TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
                case "united states":
                    return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                case "india":
                    return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                default:
                    return null;
            }
        }

        static string GenerateNote(double hours)
        {
            if (Math.Round(hours, 2) == 9)
                return "";

            if (hours < 9)
            {
                double remaining = 9 - hours;
                return $"Early Out. Hours left: {remaining:F2}";
            }
            else
            {
                double extra = hours - 9;
                return $"Overtime. Hours extended: {extra:F2}";
            }
        }
    }
}