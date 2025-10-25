using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class MuscularActivityAgent : Agent
    {
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; } // To store weekly readings per patient
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; } // To store weekly averages per patient
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; } // To count readings per patient
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public MuscularActivityAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            try
            {
                Console.WriteLine($"Received message: {message.Content}"); // Debug
                if (message.Content.StartsWith("Muscular Activity: "))
                {
                    PacientId = parts[6];
                    if (double.TryParse(parts[3], out double duration))
                    {
                        Console.WriteLine($"Received muscular activity update for {PacientId} with duration {duration}");
                        UpdateStatus(duration);
                    }
                    else
                    {
                        throw new FormatException("Failed to parse duration");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in Act: {ex.Message}");
                throw;
            }
        }

        private void UpdateStatus(double duration)
        {
            try
            {
                Console.WriteLine($"Updating status for {PacientId} with duration {duration}"); // Debug

                if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                {
                    WeeklyReadingsPerPatient[PacientId] = new List<double>();
                    WeeklyAveragesPerPatient[PacientId] = new List<double>();
                    ReadingsCountPerPatient[PacientId] = 0;
                }

                if (duration > 3)
                {
                    SendImmediateAlert(duration);
                }

                WeeklyReadingsPerPatient[PacientId].Add(duration);
                ReadingsCountPerPatient[PacientId]++;

                if (ReadingsCountPerPatient[PacientId] >= 10)
                {
                    double weeklyAverage = WeeklyReadingsPerPatient[PacientId].Average();

                    WeeklyAveragesPerPatient[PacientId].Add(weeklyAverage);
                    CheckThreshold(weeklyAverage);

                    if (WeeklyAveragesPerPatient[PacientId].Count > 10)
                    {
                        WeeklyAveragesPerPatient[PacientId] = WeeklyAveragesPerPatient[PacientId].Skip(1).Take(10).ToList();
                    }

                    string averages = string.Join(",", WeeklyAveragesPerPatient[PacientId]);
                    Send("MainFormAgent", $"MuscularActivitySensor {weeklyAverage} {averages} {PacientId}");

                    WeeklyReadingsPerPatient[PacientId].Clear();
                    ReadingsCountPerPatient[PacientId] = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in UpdateStatus: {ex.Message}");
                throw;
            }
        }

        private void CheckThreshold(double durationToCheck = 0)
        {
            try
            {
                double duration = durationToCheck == 0 ? durationToCheck : durationToCheck;
                if (duration > 3)
                {
                    SendImmediateAlert(duration);
                }
                else
                {
                    Send("Coordinator", $"Patient {PacientId} = {duration} = Normal Muscular Activity");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CheckThreshold: {ex.Message}");
                throw;
            }
        }

        private void SendImmediateAlert(double duration)
        {
            try
            {
                string condition = "Abnormal Muscular Activity";
                if (!LastAlerts.ContainsKey(PacientId) || LastAlerts[PacientId] != condition)
                {
                    LastAlerts[PacientId] = condition;
                    Send("Ambulance", $"Ambulance needed: Pacient {PacientId} has a critical {condition}");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
