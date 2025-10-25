using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ActressMas
{
    public partial class AlertForm : Form
    {
        private Queue<string> _alertMessages;
        private Timer _timer;

        public AlertForm()
        {
            InitializeComponent();
            _alertMessages = new Queue<string>();
            _timer = new Timer();
            _timer.Interval = 100; // 0.1 secunde
            _timer.Tick += Timer_Tick;
        }

        public void AddAlert(string alertMessage)
        {
            _alertMessages.Enqueue(alertMessage);
            if (!_timer.Enabled)
            {
                ShowNextAlert();
                _timer.Start();
            }
        }

        private void ShowNextAlert()
        {
            if (_alertMessages.Count > 0)
            {
                string alert = _alertMessages.Dequeue();
                string timestamp = DateTime.Now.ToString("HH:mm:ss");
                alertRichTextBox.AppendText($"[{timestamp}] {alert}\n");

                // Derulează la sfârșit
                alertRichTextBox.SelectionStart = alertRichTextBox.Text.Length;
                alertRichTextBox.ScrollToCaret();
            }
            else
            {
                _timer.Stop();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ShowNextAlert();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            this.Close();
        }

        private void AlertForm_Load(object sender, EventArgs e)
        {
            // Poți adăuga orice cod de inițializare suplimentar aici, dacă este necesar.
        }
    }
}
