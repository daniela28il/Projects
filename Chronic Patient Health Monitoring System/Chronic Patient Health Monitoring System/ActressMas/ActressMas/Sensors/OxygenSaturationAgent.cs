using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class OxygenSaturationAgent : Agent
    {
        private double OxygenSaturation { get; set; }
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        private double Threshold { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; } // To store weekly readings per patient
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; } // To store weekly averages per patient
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; } // To count readings per patient
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public OxygenSaturationAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();
            Threshold = 90;
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            try
            {
                if (message.Content.StartsWith("Oxygen Saturation: "))
                {
                    PacientId = parts[5];
                    if (double.TryParse(parts[2], out double newOxygenSaturation))
                    {
                        OxygenSaturation = newOxygenSaturation;

                        if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                        {
                            WeeklyReadingsPerPatient[PacientId] = new List<double>();
                            WeeklyAveragesPerPatient[PacientId] = new List<double>();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }

                        if (OxygenSaturation < Threshold - 5)
                        {
                            SendImmediateAlert();
                        }

                        WeeklyReadingsPerPatient[PacientId].Add(OxygenSaturation);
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
                            Send("MainFormAgent", $"OxygenSaturationSensor {weeklyAverage} {averages} {PacientId}");

                            WeeklyReadingsPerPatient[PacientId].Clear();
                            ReadingsCountPerPatient[PacientId] = 0;
                        }
                    }
                    else
                    {
                        throw new FormatException("Failed to parse Oxygen Saturation");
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
                string condition = "Low Oxygen Saturation";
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

        private void CheckThreshold(double averageOxygenSaturation)
        {
            try
            {
                if (int.TryParse(PacientId.Replace("Pacient", ""), out int conversationID))
                {
                    if (averageOxygenSaturation < Threshold)
                    {
                        Send("Coordinator", $"Pacient {PacientId} = {averageOxygenSaturation} = Low Oxygen Saturation");
                    }
                    else
                    {
                        Send("Coordinator", $"Pacient {PacientId} = {averageOxygenSaturation} = Normal Oxygen Saturation");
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
