
namespace ActressMas
{
    partial class AlertForm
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
            this.alertLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.alertRichTextBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // alertLabel
            // 
            this.alertLabel.AutoSize = true;
            this.alertLabel.Location = new System.Drawing.Point(27, 17);
            this.alertLabel.Name = "alertLabel";
            this.alertLabel.Size = new System.Drawing.Size(98, 13);
            this.alertLabel.TabIndex = 0;
            this.alertLabel.Text = "Alert for ambulance";
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(605, 276);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 23);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // alertRichTextBox
            // 
            this.alertRichTextBox.Location = new System.Drawing.Point(29, 45);
            this.alertRichTextBox.Name = "alertRichTextBox";
            this.alertRichTextBox.Size = new System.Drawing.Size(650, 217);
            this.alertRichTextBox.TabIndex = 2;
            this.alertRichTextBox.Text = "";
            // 
            // AlertForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 300);
            this.Controls.Add(this.alertRichTextBox);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.alertLabel);
            this.Name = "AlertForm";
            this.Text = "Alerts for ambulance";
            this.Load += new System.EventHandler(this.AlertForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label alertLabel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.RichTextBox alertRichTextBox;
    }
}