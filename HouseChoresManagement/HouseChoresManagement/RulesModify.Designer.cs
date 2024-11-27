namespace HouseChoresManagement
{
    partial class RulesModify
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
            lbQuestion1 = new Label();
            SuspendLayout();
            // 
            // lbQuestion1
            // 
            lbQuestion1.AutoSize = true;
            lbQuestion1.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbQuestion1.ForeColor = SystemColors.ButtonFace;
            lbQuestion1.Location = new Point(282, 35);
            lbQuestion1.Name = "lbQuestion1";
            lbQuestion1.Size = new Size(374, 31);
            lbQuestion1.TabIndex = 2;
            lbQuestion1.Text = "Would you like to modify a rule?";
            // 
            // RulesModify
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            ClientSize = new Size(921, 514);
            Controls.Add(lbQuestion1);
            Name = "RulesModify";
            Text = "RulesModify";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbQuestion1;
    }
}