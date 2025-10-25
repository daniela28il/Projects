using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class TemperatureAgent : Agent
    {
        private double Temperature { get; set; }
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        public Dictionary<string, double> Threshold { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; } // To store weekly readings per patient
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; } // To store weekly averages per patient
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; } // To count readings per patient
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public TemperatureAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();

            Threshold = new Dictionary<string, double>
            {
                {"Low", 36.1 },
                {"High", 37.2}
            };
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            try
            {
                if (message.Content.StartsWith("Temperature value: "))
                {
                    PacientId = parts[5];
                    if (double.TryParse(parts[2], out double newTemperature))
                    {
                        Temperature = newTemperature;

                        if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                        {
                            WeeklyReadingsPerPatient[PacientId] = new List<double>();
                            WeeklyAveragesPerPatient[PacientId] = new List<double>();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }

                        if (Temperature > Threshold["High"] + 1.5 || Temperature < Threshold["Low"] - 1.0)
                        {
                            SendImmediateAlert();
                        }

                        WeeklyReadingsPerPatient[PacientId].Add(Temperature);
                        ReadingsCountPerPatient[PacientId]++;

                        if (ReadingsCountPerPatient[PacientId] >= 10)
                        {
                            double weeklyAverage = WeeklyReadingsPerPatient[PacientId].Average();
                            WeeklyAveragesPerPatient[PacientId].Add(weeklyAverage);

                            Console.WriteLine($"Weekly average Temperature for {PacientId} = {weeklyAverage}");

                            CheckThreshold(weeklyAverage);

                            if (WeeklyAveragesPerPatient[PacientId].Count > 10)
                            {
                                WeeklyAveragesPerPatient[PacientId] = WeeklyAveragesPerPatient[PacientId].Skip(1).Take(10).ToList();
                            }

                            string averages = string.Join(",", WeeklyAveragesPerPatient[PacientId]);
                            Send("MainFormAgent", $"TemperatureSensor {weeklyAverage} {averages} {PacientId}");

                            WeeklyReadingsPerPatient[PacientId].Clear();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }
                    }
                    else
                    {
                        throw new FormatException("Failed to parse Temperature");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in Act: {ex.Message}");
                throw;
            }
        }

        private void CheckThreshold(double temperatureToCheck = 0)
        {
            try
            {
                double tempToCheck = temperatureToCheck == 0 ? Temperature : temperatureToCheck;
                if (tempToCheck > Threshold["High"])
                {
                    Send("Coordinator", $"Patient {PacientId} = {tempToCheck} = Hyperthermia");
                }
                else if (tempToCheck < Threshold["Low"])
                {
                    Send("Coordinator", $"Patient {PacientId} = {tempToCheck} = Hypothermia");
                }
                else
                {
                    Send("Coordinator", $"Patient {PacientId} = {tempToCheck} = Normal Temperature");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CheckThreshold: {ex.Message}");
                throw;
            }
        }

        private void SendImmediateAlert()
        {
            try
            {
                string condition = Temperature > Threshold["High"] ? "Hyperthermia" : "Hypothermia";
                if (!LastAlerts.ContainsKey(PacientId) || LastAlerts[PacientId] != condition)
                {
                    LastAlerts[PacientId] = condition;
                    Send("Ambulance", $"Ambulance needed: Patient {PacientId} has a critical {condition}");
                    Console.WriteLine($"Ambulance needed: Patient {PacientId} has a critical {condition}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in SendImmediateAlert: {ex.Message}");
                throw;
            }
        }
    }
}
