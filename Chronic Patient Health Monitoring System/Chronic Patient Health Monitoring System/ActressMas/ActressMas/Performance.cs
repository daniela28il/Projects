using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;

namespace ActressMas
{
    public partial class Performance : Form
    {
        public Performance()
        {
            InitializeComponent();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void CPULoadButton_Click(object sender, EventArgs e)
        {
            LoadPerformanceData("performance_startMAS.log", "performance_1000.log", simulationCPUChart, "CPU Load");
        }

        private void RamConsumptionButton_Click(object sender, EventArgs e)
        {
            LoadPerformanceData("performance_startMAS.log", "performance_1000.log", simulationRAMChart, "Remaining RAM");
        }

        private void LoadPerformanceData(string fileName1, string fileName2, Chart chart, string seriesType)
        {
            chart.Series.Clear();
            AddSeriesToChart(chart, "3 Patients " + seriesType);
            AddSeriesToChart(chart, "1000 Patients " + seriesType);

            if (seriesType == "Remaining RAM")
            {
                chart.ChartAreas[0].AxisY.Minimum = 3000;
                
            }
            else
            {
                chart.ChartAreas[0].AxisY.Minimum = Double.NaN; 
                chart.ChartAreas[0].AxisY.Maximum = Double.NaN;
            }

            LoadDataFromFile(fileName1, chart.Series["3 Patients " + seriesType], seriesType);
            LoadDataFromFile(fileName2, chart.Series["1000 Patients " + seriesType], seriesType);
        }

        private void AddSeriesToChart(Chart chart, string seriesName)
        {
            if (chart.Series.IndexOf(seriesName) == -1)
            {
                var series = new Series(seriesName)
                {
                    ChartType = SeriesChartType.Line
                };
                chart.Series.Add(series);
            }
        }

        private void LoadDataFromFile(string fileName, Series series, string seriesType)
        {
            if (File.Exists(fileName))
            {
                var lines = File.ReadAllLines(fileName);
                foreach (var line in lines)
                {
                    try
                    {
                        var dateTimePart = line.Substring(0, line.IndexOf(": CPU Usage")).Trim();
                        var dateTime = DateTime.ParseExact(dateTimePart, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture);
                        var time = dateTime.ToString("HH:mm:ss");

                        if (seriesType == "CPU Load")
                        {
                            var cpuPart = line.Split(new[] { "CPU Usage:" }, StringSplitOptions.None)[1].Split('%')[0].Trim();
                            var cpuUsage = float.Parse(cpuPart, CultureInfo.InvariantCulture);
                            series.Points.AddXY(time, cpuUsage);
                        }
                        else if (seriesType == "Remaining RAM")
                        {
                            var ramPart = line.Split(new[] { "Available Memory:" }, StringSplitOptions.None)[1].Split('M')[0].Trim();
                            var ramUsage = float.Parse(ramPart, CultureInfo.InvariantCulture);
                            series.Points.AddXY(time, ramUsage);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error processing line: {line}\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show($"File {fileName} not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Performance_Load(object sender, EventArgs e)
        {

        }
    }
}
