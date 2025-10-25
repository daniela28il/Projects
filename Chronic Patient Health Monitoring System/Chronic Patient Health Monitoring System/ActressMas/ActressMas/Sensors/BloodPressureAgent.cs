using System;
using System.Collections.Generic;
using System.Linq;
using ActressMas.Receivers;

namespace ActressMas.Sensors
{
    public class BloodPressureAgent : Agent
    {
        private double BloodPressure { get; set; }
        private string PacientId { get; set; }
        public string SensorName { get; set; }
        public Dictionary<string, double> Threshold { get; set; }
        private Dictionary<string, List<double>> WeeklyReadingsPerPatient { get; set; }
        private Dictionary<string, List<double>> WeeklyAveragesPerPatient { get; set; }
        private Dictionary<string, int> ReadingsCountPerPatient { get; set; }
        private Dictionary<string, string> LastAlerts { get; set; } // To store last alert for each patient

        public BloodPressureAgent(string name)
        {
            SensorName = name;
            WeeklyReadingsPerPatient = new Dictionary<string, List<double>>();
            WeeklyAveragesPerPatient = new Dictionary<string, List<double>>();
            ReadingsCountPerPatient = new Dictionary<string, int>();
            LastAlerts = new Dictionary<string, string>();

            Threshold = new Dictionary<string, double>
            {
                {"Too high", 130 },
                {"Too low", 90}
            };
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            if (message.Content.StartsWith("Blood Pressure: "))
            {
                PacientId = parts[5];
                if (double.TryParse(parts[2], out double newBloodPressure))
                {
                    BloodPressure = newBloodPressure;

                    if (!WeeklyReadingsPerPatient.ContainsKey(PacientId))
                    {
                        WeeklyReadingsPerPatient[PacientId] = new List<double>();
                        WeeklyAveragesPerPatient[PacientId] = new List<double>();
                        ReadingsCountPerPatient[PacientId] = 0;
                    }

                    if (BloodPressure > Threshold["Too high"] + 5 || BloodPressure < Threshold["Too low"] - 2)
                    {
                        SendImmediateAlert();
                    }

                    WeeklyReadingsPerPatient[PacientId].Add(BloodPressure);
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
                        Send("MainFormAgent", $"BloodPressureSensor {weeklyAverage} {averages} {PacientId}");

                        WeeklyReadingsPerPatient[PacientId].Clear();
                        ReadingsCountPerPatient[PacientId] = 0;
                    }
                }
                else
                {
                    Console.WriteLine("Failed to parse Blood Pressure");
                }
            }
        }

        private void SendImmediateAlert()
        {
            if (int.TryParse(PacientId.Replace("Pacient", ""), out int conversationID))
            {
                string condition = BloodPressure > Threshold["Too high"] ? "High Blood Pressure" : "Low Blood Pressure";
                string alertMessage = $"Ambulance needed: Patient {PacientId} has a critical {condition}";

                if (!LastAlerts.ContainsKey(PacientId) || LastAlerts[PacientId] != condition)
                {
                    LastAlerts[PacientId] = condition;
                    Send("Ambulance", alertMessage);
                }
            }
        }

        private void CheckThreshold(double averageBloodPressure)
        {
            if (int.TryParse(PacientId.Replace("Pacient", ""), out int conversationID))
            {
                if (averageBloodPressure > Threshold["Too high"])
                {
                    Send("Coordinator", $"Patient {PacientId} = {averageBloodPressure} = High Blood Pressure");
                }
                else if (averageBloodPressure < Threshold["Too low"])
                {
                    Send("Coordinator", $"Patient {PacientId} = {averageBloodPressure} = Low Blood Pressure");
                }
                else
                {
                    Send("Coordinator", $"Patient {PacientId} = {averageBloodPressure} = Normal Blood Pressure");
                }
            }
            else
            {
                Console.WriteLine($"Failed to parse PatientId: {PacientId}");
            }
        }
    }
}
