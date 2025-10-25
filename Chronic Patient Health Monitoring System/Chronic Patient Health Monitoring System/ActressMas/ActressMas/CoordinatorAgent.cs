using System;
using System.Collections.Generic;
using ActressMas;
using System.Linq;

namespace ActressMas
{
    public class CoordinatorAgent : Agent
    {
        private readonly Dictionary<string, List<string>> patientData;
        private readonly Dictionary<string, HashSet<string>> patientSensors;

        public CoordinatorAgent()
        {
            patientData = new Dictionary<string, List<string>>();
            patientSensors = new Dictionary<string, HashSet<string>>();
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            if (parts.Length >= 6)
            {
                string patientId = parts[1];
                string condition = string.Join(" ", parts.Skip(5));

                if (!patientData.ContainsKey(patientId))
                {
                    patientData[patientId] = new List<string>();
                    patientSensors[patientId] = new HashSet<string>();
                }

                string sensorType = GetSensorType(condition);
                if (!string.IsNullOrEmpty(sensorType))
                {
                    if (!patientSensors[patientId].Contains(sensorType))
                    {
                        patientData[patientId].Add(condition);
                        patientSensors[patientId].Add(sensorType);
                    }

                }
                else
                {
                    Console.WriteLine($"Unrecognized sensor type for condition: {condition}");
                }
                if (patientSensors[patientId].Count >= 6)
                {
                    string compiledMessage = $"Collected values: {string.Join(", ", patientData[patientId])} for patient {patientId}";
                    Console.WriteLine($"Sending to Doctor: {compiledMessage}");
                    Send("Doctor", compiledMessage);
                    patientData[patientId].Clear();
                    patientSensors[patientId].Clear();
                }
            }
        }

        private string GetSensorType(string condition)
        {
            if (condition.Contains("Heart Rate"))
                return "HeartRate";
            if (condition.Contains("Blood Pressure"))
                return "BloodPressure";
            if (condition.Contains("Oxygen Saturation"))
                return "OxygenSaturation";
            if (condition.Contains("Respiratory Rate"))
                return "RespiratoryRate";
            if (condition.Contains("Temperature"))
                return "Temperature";
            if (condition.Contains("Muscular Activity"))
                return "MuscularActivity";
            return null;
        }
    }
}
