using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActressMas;

namespace ActressMas.Receivers
{
    public class Family : Agent
    {
        public string FamilyName { get; set; }
        public string PacientId { get; set; }
        public List<string> Notifications { get; set; }

        public Family(string name, string pacientId)
        {
            FamilyName = name;
            PacientId = pacientId;
            Notifications = new List<string>();

        }

        public void ReceiveNotification(string notification)
        {
            Notifications.Add(notification);
            Console.WriteLine($"{FamilyName} was informed about: {notification}");
            Send("MainFormAgent", $"Notify family: {FamilyName} was informed about: {notification}");
        }

        public override void Act(Message message)
        {
            if (message.Content.Contains("Notification:"))
            {
                ReceiveNotification(message.Content);
            }
        }
    }
}
