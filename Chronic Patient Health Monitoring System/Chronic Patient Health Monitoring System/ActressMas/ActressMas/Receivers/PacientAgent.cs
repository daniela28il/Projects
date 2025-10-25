using ActressMas.Sensors;
using System;
using System.Threading;

namespace ActressMas.Receivers
{
    public class PacientAgent : Agent
    {
        private readonly string _pacientId;
        private readonly Random _random;

        public PacientAgent(string pacientId)
        {
            Console.WriteLine("A new pacient was added");
            _pacientId = pacientId;
            _random = new Random(Guid.NewGuid().GetHashCode());

        }

        private void GenerateAndSendValues()
        {
            int conversationID = int.Parse(_pacientId.Replace("Pacient", ""));

            Send("BloodPressureSensor", $"Blood Pressure: {GenerateBloodPressure()} for pacient Pacient{conversationID}");
            Send("HeartRateSensor", $"Heart Rate: {GenerateHeartRate()} for pacient Pacient{conversationID}");

            bool isActivity = GenerateMuscularActivity(out double duration);
            Send("MuscularActivitySensor", $"Muscular Activity: {isActivity} {duration} for pacient Pacient{conversationID}");

            Send("OxygenSaturationSensor", $"Oxygen Saturation: {GenerateOxygenSaturation()} for pacient Pacient{conversationID}");
            Send("RespiratoryRateSensor", $"Respiratory Rate: {GenerateRespiratoryRate()} for pacient Pacient{conversationID}");
            Send("TemperatureSensor", $"Temperature value: {GenerateTemperature()} for pacient Pacient{conversationID}");
        }

        public override void ActDefault()
        {
            GenerateAndSendValues();
        }

        private double GenerateBloodPressure()
        {
            return _random.Next(80, 140);
        }

        private double GenerateHeartRate()
        {
            return _random.Next(50, 120);
        }

        private bool GenerateMuscularActivity(out double duration)
        {
            bool isActivity = _random.Next(0, 2) == 1;
            duration = isActivity ? _random.NextDouble() * 10 : 0;
            return isActivity;
        }

        private double GenerateOxygenSaturation()
        {
            return _random.Next(82, 100);
        }

        private double GenerateRespiratoryRate()
        {
            return _random.Next(7, 25);
        }

        private double GenerateTemperature()
        {
            return _random.Next(35, 41);
        }
    }
}
