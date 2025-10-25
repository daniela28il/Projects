using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActressMas.Receivers
{
    public class Ambulance : Agent
    {
        public string AmbulanceName { get; set; }
        public List<string> Alerts { get; set; }

        public Ambulance(string name)
        {
            AmbulanceName = name;
            Alerts = new List<string>();
        }

        public void TriggerAmbulanceCall(string patientId, string condition)
        {
            Alerts.Add($"Ambulance called for patient {patientId}");
            Send("Doctor", $"Ambulance alert: For patient {patientId} critical condition {condition}");
            Send("MainFormAgent", $"Ambulance alert: Ambulance needed for patient {patientId} due to {condition}");
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');
            if (message.Content.Contains("Ambulance needed"))
            {
                string patientId = parts[3];
                string condition = string.Join(" ", parts.Skip(7));
                Console.WriteLine($"Conditia pe care o transmit este => {condition}");
                TriggerAmbulanceCall(patientId, condition);
            }
        }
    }
}
