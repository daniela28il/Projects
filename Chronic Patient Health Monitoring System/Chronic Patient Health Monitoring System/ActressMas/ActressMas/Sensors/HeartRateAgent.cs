using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class HeartRateAgent : Agent
    {
        private double HeartRate { get; set; }
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        public Dictionary<string, double> Threshold { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; } // To store weekly readings per patient
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; } // To store weekly averages per patient
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; } // To count readings per patient
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public HeartRateAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();

            Threshold = new Dictionary<string, double>
            {
                {"Too fast", 100 },
                {"Too slow", 60}
            };
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            try
            {
                if (message.Content.StartsWith("Heart Rate: "))
                {
                    PacientId = parts[5];
                    if (double.TryParse(parts[2], out double newHeartRate))
                    {
                        HeartRate = newHeartRate;

                        if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                        {
                            WeeklyReadingsPerPatient[PacientId] = new List<double>();
                            WeeklyAveragesPerPatient[PacientId] = new List<double>();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }

                        if (HeartRate > Threshold["Too fast"] + 15 || HeartRate < Threshold["Too slow"] - 15)
                        {
                            SendImmediateAlert();
                        }

                        WeeklyReadingsPerPatient[PacientId].Add(HeartRate);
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
                            Send("MainFormAgent", $"HeartRateSensor {weeklyAverage} {averages} {PacientId}");

                            WeeklyReadingsPerPatient[PacientId].Clear();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }
                    }
                    else
                    {
                        throw new FormatException("Failed to parse Heart Rate");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in Act: {ex.Message}");
                throw;
            }
        }

        private void SendImmediateAlert()
        {
            try
            {
                string patientId = ExtractPatientId(PacientId);
                if (!string.IsNullOrEmpty(patientId))
                {
                    string condition = HeartRate > Threshold["Too fast"] ? "High Heart Rate" : "Low Heart Rate";
                    string alertMessage = $"Ambulance needed: Patient {PacientId} has a critical {condition}";

                    if (!LastAlerts.ContainsKey(PacientId) || LastAlerts[PacientId] != condition)
                    {
                        LastAlerts[PacientId] = condition;
                        Send("Ambulance", alertMessage);
                    }
                }
                else
                {
                    Console.WriteLine($"Failed to parse PatientId: {PacientId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in SendImmediateAlert: {ex.Message}");
                throw;
            }
        }

        private void CheckThreshold(double averageHeartRate)
        {
            try
            {
                string patientId = ExtractPatientId(PacientId);
                if (!string.IsNullOrEmpty(patientId))
                {
                    if (averageHeartRate > Threshold["Too fast"])
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageHeartRate} = High Heart Rate");
                    }
                    else if (averageHeartRate < Threshold["Too slow"])
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageHeartRate} = Low Heart Rate");
                    }
                    else
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageHeartRate} = Normal Heart Rate");
                    }
                }
                else
                {
                    Console.WriteLine($"Failed to parse PatientId: {PacientId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CheckThreshold: {ex.Message}");
                throw;
            }
        }

        private string ExtractPatientId(string id)
        {
            if (id.StartsWith("Pacient"))
            {
                string patientId = id.Substring(7);
                if (int.TryParse(patientId, out int _))
                {
                    return patientId;
                }
                else
                {
                    Console.WriteLine($"Failed to convert numeric part to integer: {patientId}");
                }
            }
            else
            {
                Console.WriteLine($"ID does not start with 'Pacient': {id}");
            }
            return null;
        }
    }
}
