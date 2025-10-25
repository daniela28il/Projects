
namespace ActressMas
{
    partial class Performance
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.performanceTabControl = new System.Windows.Forms.TabControl();
            this.CPULoadTabPage = new System.Windows.Forms.TabPage();
            this.simulationCPUChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.RAMTabPage = new System.Windows.Forms.TabPage();
            this.simulationRAMChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.CPULoadButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.RamConsumptionButton = new System.Windows.Forms.Button();
            this.performanceTabControl.SuspendLayout();
            this.CPULoadTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.simulationCPUChart)).BeginInit();
            this.RAMTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.simulationRAMChart)).BeginInit();
            this.SuspendLayout();
            // 
            // performanceTabControl
            // 
            this.performanceTabControl.Controls.Add(this.CPULoadTabPage);
            this.performanceTabControl.Controls.Add(this.RAMTabPage);
            this.performanceTabControl.Location = new System.Drawing.Point(12, 12);
            this.performanceTabControl.Name = "performanceTabControl";
            this.performanceTabControl.SelectedIndex = 0;
            this.performanceTabControl.Size = new System.Drawing.Size(942, 418);
            this.performanceTabControl.TabIndex = 0;
            // 
            // CPULoadTabPage
            // 
            this.CPULoadTabPage.Controls.Add(this.simulationCPUChart);
            this.CPULoadTabPage.Location = new System.Drawing.Point(4, 22);
            this.CPULoadTabPage.Name = "CPULoadTabPage";
            this.CPULoadTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.CPULoadTabPage.Size = new System.Drawing.Size(934, 392);
            this.CPULoadTabPage.TabIndex = 0;
            this.CPULoadTabPage.Text = "CPU Load";
            this.CPULoadTabPage.UseVisualStyleBackColor = true;
            // 
            // simulationCPUChart
            // 
            chartArea1.Name = "ChartArea1";
            this.simulationCPUChart.ChartAreas.Add(chartArea1);
            this.simulationCPUChart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.simulationCPUChart.Legends.Add(legend1);
            this.simulationCPUChart.Location = new System.Drawing.Point(3, 3);
            this.simulationCPUChart.Name = "simulationCPUChart";
            this.simulationCPUChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Simulation for 3 patients";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Simulation for 1000 patients";
            this.simulationCPUChart.Series.Add(series1);
            this.simulationCPUChart.Series.Add(series2);
            this.simulationCPUChart.Size = new System.Drawing.Size(928, 386);
            this.simulationCPUChart.TabIndex = 0;
            this.simulationCPUChart.Text = "CPU Load results";
            // 
            // RAMTabPage
            // 
            this.RAMTabPage.Controls.Add(this.simulationRAMChart);
            this.RAMTabPage.Location = new System.Drawing.Point(4, 22);
            this.RAMTabPage.Name = "RAMTabPage";
            this.RAMTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.RAMTabPage.Size = new System.Drawing.Size(934, 392);
            this.RAMTabPage.TabIndex = 1;
            this.RAMTabPage.Text = "Remaining RAM";
            this.RAMTabPage.UseVisualStyleBackColor = true;
            // 
            // simulationRAMChart
            // 
            chartArea2.Name = "ChartArea1";
            this.simulationRAMChart.ChartAreas.Add(chartArea2);
            this.simulationRAMChart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.simulationRAMChart.Legends.Add(legend2);
            this.simulationRAMChart.Location = new System.Drawing.Point(3, 3);
            this.simulationRAMChart.Name = "simulationRAMChart";
            this.simulationRAMChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Legend = "Legend1";
            series3.Name = "Simulation for 3 patients";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Simulation for 1000 patients";
            this.simulationRAMChart.Series.Add(series3);
            this.simulationRAMChart.Series.Add(series4);
            this.simulationRAMChart.Size = new System.Drawing.Size(928, 386);
            this.simulationRAMChart.TabIndex = 0;
            this.simulationRAMChart.Text = "Remaining RAM";
            // 
            // CPULoadButton
            // 
            this.CPULoadButton.Location = new System.Drawing.Point(233, 436);
            this.CPULoadButton.Name = "CPULoadButton";
            this.CPULoadButton.Size = new System.Drawing.Size(132, 23);
            this.CPULoadButton.TabIndex = 1;
            this.CPULoadButton.Text = "CPU Load";
            this.CPULoadButton.UseVisualStyleBackColor = true;
            this.CPULoadButton.Click += new System.EventHandler(this.CPULoadButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(400, 436);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(75, 23);
            this.exitButton.TabIndex = 2;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // RamConsumptionButton
            // 
            this.RamConsumptionButton.Location = new System.Drawing.Point(512, 436);
            this.RamConsumptionButton.Name = "RamConsumptionButton";
            this.RamConsumptionButton.Size = new System.Drawing.Size(129, 23);
            this.RamConsumptionButton.TabIndex = 3;
            this.RamConsumptionButton.Text = "Remaining RAM";
            this.RamConsumptionButton.UseVisualStyleBackColor = true;
            this.RamConsumptionButton.Click += new System.EventHandler(this.RamConsumptionButton_Click);
            // 
            // Performance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(983, 500);
            this.Controls.Add(this.RamConsumptionButton);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.CPULoadButton);
            this.Controls.Add(this.performanceTabControl);
            this.Name = "Performance";
            this.Text = "Performances";
            this.Load += new System.EventHandler(this.Performance_Load);
            this.performanceTabControl.ResumeLayout(false);
            this.CPULoadTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.simulationCPUChart)).EndInit();
            this.RAMTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.simulationRAMChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl performanceTabControl;
        private System.Windows.Forms.TabPage CPULoadTabPage;
        private System.Windows.Forms.TabPage RAMTabPage;
        private System.Windows.Forms.Button CPULoadButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Button RamConsumptionButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart simulationCPUChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart simulationRAMChart;
    }
}