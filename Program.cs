using System;
using System.Collections.Generic;
using System.Globalization;

namespace IPT101_Activity
{
    public abstract class ShiftCalculator
    {
        public abstract (double totalHours, string note) CalculateShift(DateTime timeIn, DateTime timeOut);
    }

    public class EmployeeShiftCalculator : ShiftCalculator
    {
        public override (double totalHours, string note) CalculateShift(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;
            double totalHours = duration.TotalHours;
            string note = "";

            if (totalHours == 9)
            {
                note = "";
            }
            else if (totalHours < 9)
            {
                double hoursLeft = 9 - totalHours;
                note = $"Early Out. Hours left: {hoursLeft:F0} hours";
            }
            else
            {
                double hoursExtended = totalHours - 9;
                note = $"Overtime. Hours extended: {hoursExtended:F0} hours";
            }

            return (totalHours, note);
        }
    }

    public class EmployeeRecord
    {
        private string _employeeNumber;
        private string _employeeName;
        private string _officeLocation;
        private DateTime _timeIn;
        private DateTime? _timeOut;
        private double _totalHours;
        private string _note;

        public string EmployeeNumber { get => _employeeNumber; set => _employeeNumber = value; }
        public string EmployeeName { get => _employeeName; set => _employeeName = value; }
        public string OfficeLocation { get => _officeLocation; set => _officeLocation = value; }
        public DateTime TimeIn { get => _timeIn; set => _timeIn = value; }
        public DateTime? TimeOut { get => _timeOut; set => _timeOut = value; }
        public double TotalHours { get => _totalHours; set => _totalHours = value; }
        public string Note { get => _note; set => _note = value; }
    }

    class Program
    {
        private static Dictionary<string, EmployeeRecord> EmployeeTimeinTimeOutRecord = new Dictionary<string, EmployeeRecord>();
        private static ShiftCalculator calculator = new EmployeeShiftCalculator();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    EMPLOYEE TIME-IN & TIME-OUT SYSTEM   ");
                Console.WriteLine("========================================");
                
                Console.Write("Employee Number: ");
                string empNum = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(empNum))
                {
                    Console.WriteLine("\nHindi pwedeng walang laman ang Employee Number!");
                    Console.WriteLine("Press any key to restart...");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("Which office are you located? (Philippines / United States / India)");
                Console.Write("Location: ");
                string locationInput = Console.ReadLine().Trim();

                if (locationInput.ToLower() != "philippines" && 
                    locationInput.ToLower() != "united states" && 
                    locationInput.ToLower() != "india")
                {
                    Console.WriteLine("\nInvalid location! Philippines, United States, at India lang po.");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                    continue;
                }

                string location = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(locationInput.ToLower());
                DateTime locationTime = GetTimeZoneDateTime(location);

                Console.WriteLine("\n[1] Time-In");
                Console.WriteLine("[2] Time-Out");
                Console.Write("Piliin ang transaksyon (1 o 2): ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Enter Employee Name: ");
                    string empName = Console.ReadLine().Trim();

                    if (string.IsNullOrEmpty(empName)) { empName = "Unknown Employee"; }

                    EmployeeRecord newLog = new EmployeeRecord
                    {
                        EmployeeNumber = empNum,
                        EmployeeName = empName,
                        OfficeLocation = location,
                        TimeIn = locationTime,
                        TimeOut = null,
                        TotalHours = 0,
                        Note = ""
                    };

                    EmployeeTimeinTimeOutRecord[empNum] = newLog;

                    Console.WriteLine("\nYou clocked in at:");
                    Console.WriteLine($"Date: {newLog.TimeIn.ToString("MM/dd/yy")}");
                    Console.WriteLine($"Time: {newLog.TimeIn.ToString("hh:mm:ss tt")}");
                    Console.WriteLine("\nEmployee Log:");
                    Console.WriteLine($"Name: {newLog.EmployeeName}");
                    Console.WriteLine($"Location: {newLog.OfficeLocation}");
                    Console.WriteLine($"Time-In: {newLog.TimeIn.ToString("MM/dd/yy hh:mm:ss tt")}");
                }
                else if (choice == "2")
                {
                    if (EmployeeTimeinTimeOutRecord.ContainsKey(empNum))
                    {
                        EmployeeRecord existingLog = EmployeeTimeinTimeOutRecord[empNum];
                        existingLog.TimeOut = locationTime;

                        var result = calculator.CalculateShift(existingLog.TimeIn, existingLog.TimeOut.Value);
                        existingLog.TotalHours = result.totalHours;
                        existingLog.Note = result.note;

                        Console.WriteLine("\nYou clocked out at:");
                        Console.WriteLine($"Date: {existingLog.TimeOut.Value.ToString("MM/dd/yy")}");
                        Console.WriteLine($"Time: {existingLog.TimeOut.Value.ToString("hh:mm:ss tt")}");
                        Console.WriteLine("\nEmployee Log Summary:");
                        Console.WriteLine($"Name: {existingLog.EmployeeName}");
                        Console.WriteLine($"Location: {existingLog.OfficeLocation}");
                        Console.WriteLine($"Time-In: {existingLog.TimeIn.ToString("MM/dd/yy hh:mm:ss tt")}");
                        Console.WriteLine($"Time-Out: {existingLog.TimeOut.Value.ToString("MM/dd/yy hh:mm:ss tt")}");
                        Console.WriteLine($"Total Hours: {existingLog.TotalHours:F2} hours");
                        
                        if (!string.IsNullOrEmpty(existingLog.Note))
                        {
                            Console.WriteLine($"Note: {existingLog.Note}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"\n[Error] Walang active Time-In record para sa Employee Number: {empNum}");
                    }
                }
                else
                {
                    Console.WriteLine("\nMaling pili. Bumalik sa umpisa.");
                }

                Console.WriteLine("\nMagpatuloy sa panibagong transaksyon? (Y/N): ");
                if (Console.ReadLine().Trim().ToUpper() != "Y")
                    break;
            }
        }

        private static DateTime GetTimeZoneDateTime(string location)
        {
            DateTime utcNow = DateTime.UtcNow;
            string timeZoneId = "";

            switch (location.ToLower())
            {
                case "philippines":
                    timeZoneId = "Singapore Standard Time";
                    break;
                case "united states":
                    timeZoneId = "Eastern Standard Time";
                    break;
                case "india":
                    timeZoneId = "India Standard Time";
                    break;
                default:
                    return DateTime.Now;
            }

            try
            {
                TimeZoneInfo targetZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, targetZone);
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }
    }
}