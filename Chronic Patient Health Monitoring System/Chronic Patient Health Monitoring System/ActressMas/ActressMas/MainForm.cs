using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Diagnostics;

namespace ActressMas
{
    public partial class MainForm : Form, IAgent
    {
        private EnvironmentMas _env3;
        private EnvironmentMas _env1000;
        private Dictionary<string, Dictionary<string, List<double>>> _weeklyAverages;
        private Dictionary<string, List<string>> _prescriptions;

        private Thread _simulationThread3;
        private Thread _simulationThread1000;
        private bool _isSimulationRunning3;
        private bool _isSimulationRunning1000;

        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private System.Threading.Timer performanceTimer3;
        private System.Threading.Timer performanceTimer1000;

        public MainForm()
        {
            InitializeComponent();
            _weeklyAverages = new Dictionary<string, Dictionary<string, List<double>>>();
            _prescriptions = new Dictionary<string, List<string>>();
            this.FormClosing += MainForm_FormClosing;

            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "Available MBytes");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeBloodPressureChart();
            InitializeHeartRateChart();
            InitializeMuscularActivityChart();
            InitializeOxygenSaturationChart();
            InitializeRespiratoryRateChart();
            InitializeTemperatureChart();
        }

        private void InitializeBloodPressureChart()
        {
            bloodPressureChart.Titles.Add("Blood Pressure Over Time");
            bloodPressureChart.ChartAreas.Clear();
            bloodPressureChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            bloodPressureChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            bloodPressureChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;

            bloodPressureChart.ChartAreas["ChartArea1"].AxisY.Title = "Blood Pressure (mmHg)";
            bloodPressureChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in bloodPressureChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void InitializeHeartRateChart()
        {
            heartRateChart.Titles.Add("Heart Rate Over Time");
            heartRateChart.ChartAreas.Clear();
            heartRateChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            heartRateChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            heartRateChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;
                        

            heartRateChart.ChartAreas["ChartArea1"].AxisY.Title = "Heart Rate (bpm)";
            heartRateChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in heartRateChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void InitializeMuscularActivityChart()
        {
            muscularActivityChart.Titles.Add("Muscular Activity Over Time");
            muscularActivityChart.ChartAreas.Clear();
            muscularActivityChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            muscularActivityChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            muscularActivityChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;

            muscularActivityChart.ChartAreas["ChartArea1"].AxisY.Title = "Muscular Activity";
            muscularActivityChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in muscularActivityChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void InitializeOxygenSaturationChart()
        {
            oxygenSaturationChart.Titles.Add("Oxygen Saturation Over Time");
            oxygenSaturationChart.ChartAreas.Clear();
            oxygenSaturationChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            oxygenSaturationChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            oxygenSaturationChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;
                        
            oxygenSaturationChart.ChartAreas["ChartArea1"].AxisY.Title = "Oxygen Saturation (%)";
            oxygenSaturationChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in oxygenSaturationChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void InitializeRespiratoryRateChart()
        {
            respiratoryRateChart.Titles.Add("Respiratory Rate Over Time");
            respiratoryRateChart.ChartAreas.Clear();
            respiratoryRateChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            respiratoryRateChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            respiratoryRateChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;
            respiratoryRateChart.ChartAreas["ChartArea1"].AxisY.Title = "Respiratory Rate";
            respiratoryRateChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in respiratoryRateChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void InitializeTemperatureChart()
        {
            temperatureChart.Titles.Add("Temperature Over Time");
            temperatureChart.ChartAreas.Clear();
            temperatureChart.ChartAreas.Add(new ChartArea("ChartArea1"));

            temperatureChart.ChartAreas["ChartArea1"].AxisX.Title = "Time";
            temperatureChart.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineColor = Color.LightGray;
                        
            temperatureChart.ChartAreas["ChartArea1"].AxisY.Title = "Temperature";
            temperatureChart.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineColor = Color.LightGray;

            foreach (var series in temperatureChart.Series)
            {
                series.ChartType = SeriesChartType.Line;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopSimulation();
            OpenPerformanceForm();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            AppendToPacientRichTextBox("Pacient1", "MAS started...\n");
            AppendToPacientRichTextBox("Pacient2", "MAS started...\n");
            AppendToPacientRichTextBox("Pacient3", "MAS started...\n");

            DeleteLogFile("performance_startMAS.log");
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "Available MBytes");
            performanceTimer3 = new System.Threading.Timer((state) => LogPerformance("performance_startMAS.log"), null, 0, 1000);
            _isSimulationRunning3 = true;

            _simulationThread3 = new Thread(() =>
            {
                try
                {
                    _env3 = new EnvironmentMas(delayAfterTurn: 60);

                    var bloodPressureSensor = new ActressMas.Sensors.BloodPressureAgent("BloodPressureSensor");
                    var heartRateSensor = new ActressMas.Sensors.HeartRateAgent("HeartRateSensor");
                    var muscularActivitySensor = new ActressMas.Sensors.MuscularActivityAgent("MuscularActivitySensor");
                    var oxygenSaturationSensor = new ActressMas.Sensors.OxygenSaturationAgent("OxygenSaturationSensor");
                    var respiratoryRateSensor = new ActressMas.Sensors.RespiratoryRateAgent("RespiratoryRateSensor");
                    var temperatureSensor = new ActressMas.Sensors.TemperatureAgent("TemperatureSensor");

                    _env3.Add(bloodPressureSensor, "BloodPressureSensor");
                    _env3.Add(heartRateSensor, "HeartRateSensor");
                    _env3.Add(muscularActivitySensor, "MuscularActivitySensor");
                    _env3.Add(oxygenSaturationSensor, "OxygenSaturationSensor");
                    _env3.Add(respiratoryRateSensor, "RespiratoryRateSensor");
                    _env3.Add(temperatureSensor, "TemperatureSensor");

                    for (int i = 0; i < 3; i++)
                    {
                        var pacient = new ActressMas.Receivers.PacientAgent($"Pacient{i + 1}");
                        var familie = new ActressMas.Receivers.Family($"Family{i}", $"Pacient{i + 1}");
                        _env3.Add(pacient, $"Pacient{i + 1}");
                        _env3.Add(familie, $"Family{i + 1}");
                    }

                    var coordinator = new CoordinatorAgent();
                    var doctor = new ActressMas.Receivers.Doctor("Doctor");
                    var ambulance = new ActressMas.Receivers.Ambulance("Ambulance");

                    _env3.Add(coordinator, "Coordinator");
                    _env3.Add(doctor, "Doctor");
                    _env3.Add(ambulance, "Ambulance");
                    _env3.Add(new MainFormAgent(this), "MainFormAgent");

                    _env3.Start();

                    while (_isSimulationRunning3)
                    {
                        Thread.Sleep(100);
                    }

                    _env3.SimulationFinished();
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() =>
                    {
                        AppendToPacientRichTextBox("Pacient1", "Error: " + ex.Message + "\n");
                        AppendToPacientRichTextBox("Pacient2", "Error: " + ex.Message + "\n");
                        AppendToPacientRichTextBox("Pacient3", "Error: " + ex.Message + "\n");
                    }));
                }
            });

            _simulationThread3.Start();
        }

        private void StopButton_Click(object sender, EventArgs e)
        {

            StopSimulation();
            OpenPerformanceForm();
        }

        private void UpdateChart(System.Windows.Forms.DataVisualization.Charting.Chart chart, List<double> data, string pacientId)
        {
            var series = chart.Series[pacientId];
            series.Points.Clear();
            foreach (var value in data)
            {
                series.Points.AddY(value);
            }
        }

        public void UpdateAlertDetails(string alertDetails)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateAlertDetails), alertDetails);
            }
            else
            {
                AlertForm alertForm = Application.OpenForms.OfType<AlertForm>().FirstOrDefault();
                if (alertForm == null)
                {
                    alertForm = new AlertForm();
                    alertForm.Show();
                }

                alertForm.AddAlert(alertDetails);

                string pacientId = alertDetails.Split(' ')[5];
                SaveToFile(pacientId, alertDetails);
            }
        }

        public void UpdateChartForPacient(string pacientId, string sensorName, List<double> data)
        {
            if (!_weeklyAverages.ContainsKey(pacientId))
            {
                _weeklyAverages[pacientId] = new Dictionary<string, List<double>>
                {
                    { "BloodPressureSensor", new List<double>() },
                    { "HeartRateSensor", new List<double>() },
                    { "MuscularActivitySensor", new List<double>() },
                    { "OxygenSaturationSensor", new List<double>() },
                    { "RespiratoryRateSensor", new List<double>() },
                    { "TemperatureSensor", new List<double>() }
                };
            }

            _weeklyAverages[pacientId][sensorName] = data;

            if (InvokeRequired)
            {
                Invoke(new Action<string, string, List<double>>(UpdateChartForPacient), pacientId, sensorName, data);
            }
            else
            {
                Chart chart = null;
                switch (sensorName)
                {
                    case "BloodPressureSensor":
                        chart = bloodPressureChart;
                        break;
                    case "HeartRateSensor":
                        chart = heartRateChart;
                        break;
                    case "MuscularActivitySensor":
                        chart = muscularActivityChart;
                        break;
                    case "OxygenSaturationSensor":
                        chart = oxygenSaturationChart;
                        break;
                    case "RespiratoryRateSensor":
                        chart = respiratoryRateChart;
                        break;
                    case "TemperatureSensor":
                        chart = temperatureChart;
                        break;
                }

                if (chart != null)
                {
                    UpdateChart(chart, data, pacientId);
                }
            }
        }

        public void DisplayTreatmentAndRecommendation(string details, string pacientID)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, string>(DisplayTreatmentAndRecommendation), details, pacientID);
            }
            else
            {
                if (pacientID != null)
                {
                    if (!_prescriptions.ContainsKey(pacientID))
                    {
                        _prescriptions[pacientID] = new List<string>();
                    }
                    _prescriptions[pacientID].Add(details);
                }

                AppendToPacientRichTextBox(pacientID, details + "\n");

                SaveToFile(pacientID, details);
            }
        }

        public void Act(ActressMas.Message message)
        {
            string[] parts = message.Content.Split(' ');
            string pacientId = parts[2];
            if (message.Content.StartsWith("Alert:"))
            {
                UpdateAlertDetails(message.Content);
            }
            else if (message.Content.StartsWith("Notification:"))
            {
                DisplayTreatmentAndRecommendation(message.Content, pacientId);
            }
        }

        private void SaveToFile(string pacientId, string content)
        {
            string filePath = $"{pacientId}_log.txt";
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine($"{DateTime.Now}: {content}");
            }
        }

        private void AppendToRichTextBox(RichTextBox richTextBox, string text)
        {
            richTextBox.AppendText(text);
            richTextBox.SelectionStart = richTextBox.Text.Length;
            richTextBox.ScrollToCaret();
        }

        private void AppendToPacientRichTextBox(string pacientId, string text)
        {
            RichTextBox targetRichTextBox = null;

            switch (pacientId)
            {
                case "Pacient1":
                    targetRichTextBox = pacient1RichTextBox;
                    break;
                case "Pacient2":
                    targetRichTextBox = pacient2RichTextBox;
                    break;
                case "Pacient3":
                    targetRichTextBox = pacient3RichTextBox;
                    break;
            }

            if (targetRichTextBox != null)
            {
                AppendToRichTextBox(targetRichTextBox, text);
            }
        }

        public void UpdateFamilyNotifications(string familyName, string notification)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, string>(UpdateFamilyNotifications), familyName, notification);
            }
            else
            {
                familyNotificationsRichTextBox.AppendText($"{DateTime.Now} - {familyName}: {notification}\n");
                familyNotificationsRichTextBox.ScrollToCaret();
            }
        }

        private void LogPerformance(object state)
        {
            try
            {
                string logFileName = state as string;

                float cpuUsage = cpuCounter.NextValue();
                float availableMemory = ramCounter.NextValue();

                string logMessage = $"{DateTime.Now}: CPU Usage: {cpuUsage}% , Available Memory: {availableMemory}MB";
                SaveToLogFile(logMessage, logFileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveToLogFile(string logMessage, string logFileName)
        {
            using (StreamWriter writer = new StreamWriter(logFileName, true))
            {
                writer.WriteLine(logMessage);
            }
        }

        public void StopSimulation()
        {
            if (_env3 != null)
            {
                _env3.SimulationFinished();
            }
            if (_env1000 != null)
            {
                _env1000.SimulationFinished();
            }
            if (_simulationThread3 != null && _simulationThread3.IsAlive)
            {
                _simulationThread3.Abort();
            }
            if (_simulationThread1000 != null && _simulationThread1000.IsAlive)
            {
                _simulationThread1000.Abort();
            }

            if (performanceTimer3 != null)
            {
                performanceTimer3.Dispose();
            }
            if (performanceTimer1000 != null)
            {
                performanceTimer1000.Dispose();
            }

            AppendToPacientRichTextBox("Pacient1", "MAS stopped...\n");
            AppendToPacientRichTextBox("Pacient2", "MAS stopped...\n");
            AppendToPacientRichTextBox("Pacient3", "MAS stopped...\n");

            _isSimulationRunning3 = false;
            _isSimulationRunning1000 = false;
        }

        private void Simulation1000Button_Click(object sender, EventArgs e)
        {
            DeleteLogFile("performance_1000.log");
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "Available MBytes");
            performanceTimer1000 = new System.Threading.Timer((state) => LogPerformance("performance_1000.log"), null, 0, 1000);
            _isSimulationRunning1000 = true;

            _simulationThread1000 = new Thread(() =>
            {
                try
                {
                    _env1000 = new EnvironmentMas(delayAfterTurn: 60);

                    var bloodPressureSensor = new ActressMas.Sensors.BloodPressureAgent("BloodPressureSensor");
                    var heartRateSensor = new ActressMas.Sensors.HeartRateAgent("HeartRateSensor");
                    var muscularActivitySensor = new ActressMas.Sensors.MuscularActivityAgent("MuscularActivitySensor");
                    var oxygenSaturationSensor = new ActressMas.Sensors.OxygenSaturationAgent("OxygenSaturationSensor");
                    var respiratoryRateSensor = new ActressMas.Sensors.RespiratoryRateAgent("RespiratoryRateSensor");
                    var temperatureSensor = new ActressMas.Sensors.TemperatureAgent("TemperatureSensor");

                    _env1000.Add(bloodPressureSensor, "BloodPressureSensor");
                    _env1000.Add(heartRateSensor, "HeartRateSensor");
                    _env1000.Add(muscularActivitySensor, "MuscularActivitySensor");
                    _env1000.Add(oxygenSaturationSensor, "OxygenSaturationSensor");
                    _env1000.Add(respiratoryRateSensor, "RespiratoryRateSensor");
                    _env1000.Add(temperatureSensor, "TemperatureSensor");

                    for (int i = 0; i < 1000; i++)
                    {
                        var pacient = new ActressMas.Receivers.PacientAgent($"Pacient{i + 4}");
                        var familie = new ActressMas.Receivers.Family($"Family{i + 4}", $"Pacient{i + 4}");
                        _env1000.Add(pacient, $"Pacient{i + 4}");
                        _env1000.Add(familie, $"Family{i + 4}");
                    }

                    var coordinator = new CoordinatorAgent();
                    var doctor = new ActressMas.Receivers.Doctor("Doctor");
                    var ambulance = new ActressMas.Receivers.Ambulance("Ambulance");

                    _env1000.Add(coordinator, "Coordinator");
                    _env1000.Add(doctor, "Doctor");
                    _env1000.Add(ambulance, "Ambulance");
                    _env1000.Add(new MainFormAgent(this), "MainFormAgent");

                    _env1000.Start();

                    while (_isSimulationRunning1000)
                    {
                        Thread.Sleep(100);
                    }

                    _env1000.SimulationFinished();
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() =>
                    {
                        AppendToPacientRichTextBox("Pacient1", "Error: " + ex.Message + "\n");
                        AppendToPacientRichTextBox("Pacient2", "Error: " + ex.Message + "\n");
                        AppendToPacientRichTextBox("Pacient3", "Error: " + ex.Message + "\n");
                    }));
                }
            });

            _simulationThread1000.Start();

        }

        private void DeleteLogFile(string logFileName)
        {
            if (File.Exists(logFileName))
            {
                File.Delete(logFileName);
            }
        }

        private void OpenPerformanceForm()
        {
            Performance performanceForm = new Performance();
            this.Hide(); 
            performanceForm.ShowDialog(); 
            this.Close();
        }
    }
}
