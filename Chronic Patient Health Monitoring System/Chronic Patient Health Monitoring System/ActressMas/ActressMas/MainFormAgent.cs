using System;
using System.Collections.Generic;
using System.Linq;

namespace ActressMas
{
    public class MainFormAgent : Agent
    {
        private MainForm _mainForm;

        public MainFormAgent(MainForm mainForm)
        {
            _mainForm = mainForm;
        }

        public override void Act(Message message)
        {
            string[] parts = message.Content.Split(' ');

            if (message.Content.StartsWith("Ambulance alert:"))
            {
                string alertDetails = string.Join(" ", parts.Skip(1));

                _mainForm.UpdateAlertDetails(alertDetails);
            }
            else if (message.Content.StartsWith("Notification:"))
            {
                string details = string.Join(" ", parts.Skip(1));
                string pacientId = parts[2];
                _mainForm.DisplayTreatmentAndRecommendation(details, pacientId);
            }
            else if(message.Content.StartsWith("Notify family:"))
            {
                string familyName = parts[2];
                string notification = string.Join(" ", parts.Skip(6));

                _mainForm.UpdateFamilyNotifications(familyName, notification);
            }
            else
            {
                string sensorName = parts[0];
                double average = double.Parse(parts[1]);
                string readings = parts[2];
                string pacientId = parts[3];

                List<double> data = readings.Split(',').Select(double.Parse).ToList();
                _mainForm.UpdateChartForPacient(pacientId, sensorName, data);
            }
        }
    }
}
