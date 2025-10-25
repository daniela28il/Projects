using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class RespiratoryRateAgent : Agent
    {
        private double RespiratoryRate { get; set; }
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        public Dictionary<string, double> Threshold { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; } // To store weekly readings per patient
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; } // To store weekly averages per patient
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; } // To count readings per patient
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public RespiratoryRateAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();

            Threshold = new Dictionary<string, double>
            {
                {"Too high", 20 },
                {"Too low", 12}
            };
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            try
            {
                if (message.Content.StartsWith("Respiratory Rate: "))
                {
                    PacientId = parts[5];
                    if (double.TryParse(parts[2], out double newRespiratoryRate))
                    {
                        RespiratoryRate = newRespiratoryRate;

                        if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                        {
                            WeeklyReadingsPerPatient[PacientId] = new List<double>();
                            WeeklyAveragesPerPatient[PacientId] = new List<double>();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }

                        if (RespiratoryRate > Threshold["Too high"] + 3 || RespiratoryRate < Threshold["Too low"] - 4)
                        {
                            SendImmediateAlert();
                        }

                        WeeklyReadingsPerPatient[PacientId].Add(RespiratoryRate);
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
                            Send("MainFormAgent", $"RespiratoryRateSensor {weeklyAverage} {averages} {PacientId}");

                            WeeklyReadingsPerPatient[PacientId].Clear();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }
                    }
                    else
                    {
                        throw new FormatException("Failed to parse Respiratory Rate");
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
                string condition = RespiratoryRate > Threshold["Too high"] ? "High Respiratory Rate" : "Low Respiratory Rate";
                if (!LastAlerts.ContainsKey(PacientId) || LastAlerts[PacientId] != condition)
                {
                    LastAlerts[PacientId] = condition;
                    Send("Ambulance", $"Ambulance needed: Patient {PacientId} has a critical {condition}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in SendImmediateAlert: {ex.Message}");
                throw;
            }
        }

        private void CheckThreshold(double averageRespiratoryRate)
        {
            try
            {
                if (int.TryParse(PacientId.Replace("Pacient", ""), out int conversationID))
                {
                    if (averageRespiratoryRate > Threshold["Too high"])
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageRespiratoryRate} = High Respiratory Rate");
                    }
                    else if (averageRespiratoryRate < Threshold["Too low"])
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageRespiratoryRate} = Low Respiratory Rate");
                    }
                    else
                    {
                        Send("Coordinator", $"Patient {PacientId} = {averageRespiratoryRate} = Normal Respiratory Rate");
                    }
                }
                else
                {
                    throw new FormatException($"Failed to parse PatientId: {PacientId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CheckThreshold: {ex.Message}");
                throw;
            }
        }
    }
}
