using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ActressMas.Receivers
{
    public class Doctor : Agent
    {
        public string DoctorName { get; set; }
        private Dictionary<string, string> Treatments { get; set; }
        private Dictionary<string, string> Recommendations { get; set; }

        public Doctor(string name)
        {
            DoctorName = name;
            Treatments = new Dictionary<string, string>();
            Recommendations = new Dictionary<string, string>();
            LoadDataFromFile("Treatment.txt");
        }

        public void PrescribeTreatment(string patientId, List<string> conditions)
        {
            int conversationID = int.Parse(patientId.Replace("Pacient", ""));
            foreach (var condition in conditions)
            {
                string treatment = GetTreatment(condition);
                string recommendation = GetRecommendations(condition);
                string treatmentKey = $"{patientId}_with_{condition}";
                string recommendationKey = $"{patientId}_with_{condition}";

                if (Treatments.ContainsKey(treatmentKey))
                {
                    Treatments[treatmentKey] = $"Prescribed treatment '{treatment}'";
                }
                else
                {
                    Treatments.Add(treatmentKey, $"Prescribed treatment '{treatment}'");
                }

                if (Recommendations.ContainsKey(recommendationKey))
                {
                    Recommendations[recommendationKey] = $"Recommendations: {recommendation}";
                }
                else
                {
                    Recommendations.Add(recommendationKey, $"Recommendations: {recommendation}");
                }

                Send($"Family{conversationID}", $"Notification: Prescribed treatment for {patientId} with condition {condition}: {treatment}");
                Send($"Family{conversationID}", $"Notification: Recommendations for {patientId} with condition {condition}: {treatment}");
                Send("MainFormAgent", $"Notification: Patient {patientId} with condition {condition} has been prescribed treatment '{treatment}' and recommendation '{recommendation}'");
            }
        }

        private void LoadDataFromFile(string filePath)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    string condition = "";
                    string treatment = "";
                    string recommendation = "";

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.StartsWith("Treatment: "))
                        {
                            treatment = line.Substring("Treatment: ".Length);
                        }
                        else if (line.StartsWith("Recommendation: "))
                        {
                            recommendation = line.Substring("Recommendation: ".Length);
                            Treatments.Add(condition, treatment);
                            Recommendations.Add(condition, recommendation);
                        }
                        else
                        {
                            condition = line;
                        }
                    }
                }
                Console.WriteLine("Loaded data from file successfully.");

            }
            catch (Exception e)
            {
                Console.WriteLine("An error occurred while reading the file: " + e.Message);
            }
        }

        public void PrescribeTreatment(string patientId, string condition)
        {
            PrescribeTreatment(patientId, new List<string> { condition });
        }

        private string GetTreatment(string condition)
        {
            if (Treatments.ContainsKey(condition))
            {
                return Treatments[condition];
            }
            else
            {
                return "Normal values, no treatment needed";
            }
        }

        private string GetRecommendations(string condition)
        {
            if (Recommendations.ContainsKey(condition))
            {
                return Recommendations[condition];
            }
            else
            {
                return "Normal values, no recommendations needed";
            }
        }

        public override void Act(Message message)
        {
            if (message.Content.Contains("Collected values"))
            {
                string[] information = message.Content.Split(new[] { " for patient " }, StringSplitOptions.None);
                if (information.Length == 2)
                {
                    string pacientId = information[1].Trim();
                    List<string> conditions = information[0].Replace("Collected values:", "").Trim().Split(',').Select(s => s.Trim()).ToList();
                    PrescribeTreatment(pacientId, conditions);
        
                }
            }
            else if (message.Content.Contains("Ambulance alert:"))
            {
                string[] parts = message.Content.Split(' ');

                string pacientId = parts[4];
                string condition = string.Join(" ", parts.Skip(7));
                PrescribeTreatment(pacientId, condition);
            }
        }
    }
}
