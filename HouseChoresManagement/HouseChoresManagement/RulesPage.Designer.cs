namespace HouseChoresManagement
{
    partial class RulesPage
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
            lbRules = new Label();
            lbRule1 = new Label();
            button1 = new Button();
            btReturnToDashboard = new Button();
            SuspendLayout();
            // 
            // lbRules
            // 
            lbRules.AutoSize = true;
            lbRules.BackColor = Color.FromArgb(192, 255, 192);
            lbRules.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lbRules.ForeColor = SystemColors.ControlText;
            lbRules.Location = new Point(266, 47);
            lbRules.Name = "lbRules";
            lbRules.Size = new Size(401, 54);
            lbRules.TabIndex = 0;
            lbRules.Text = "These are our rules!!!";
            lbRules.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbRule1
            // 
            lbRule1.AutoSize = true;
            lbRule1.BackColor = Color.FromArgb(192, 255, 192);
            lbRule1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbRule1.ForeColor = SystemColors.ControlText;
            lbRule1.Location = new Point(114, 132);
            lbRule1.Name = "lbRule1";
            lbRule1.Size = new Size(212, 28);
            lbRule1.TabIndex = 1;
            lbRule1.Text = "..rules to be displayed";
            lbRule1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 192);
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(765, 1);
            button1.Name = "button1";
            button1.Size = new Size(166, 42);
            button1.TabIndex = 7;
            button1.Text = "Change Rules";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btAddRules_Click;
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.BackColor = Color.FromArgb(192, 255, 192);
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = SystemColors.ControlText;
            btReturnToDashboard.Location = new Point(332, 469);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(269, 39);
            btReturnToDashboard.TabIndex = 8;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = false;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // RulesPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            BackgroundImage = Properties.Resources.green_frame;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 530);
            Controls.Add(btReturnToDashboard);
            Controls.Add(button1);
            Controls.Add(lbRule1);
            Controls.Add(lbRules);
            Name = "RulesPage";
            Text = "Rules";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbRules;
        private Label lbRule1;
        private Label lbRule2;
        private Label lbRule3;
        private Label lbRule4;
        private Label lbRule5;
        private Button button1;
        private Label lbRule6;
        private Label lbRule7;
        private Label lbRule8;
        private Label lbRule9;
        private Label label1;
        private Button btReturnToDashboard;
    }
}