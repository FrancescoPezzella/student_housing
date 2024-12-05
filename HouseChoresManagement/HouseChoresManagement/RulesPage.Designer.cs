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
            btReturnToDashboard = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lbRules
            // 
            lbRules.AutoSize = true;
            lbRules.Font = new Font("Microsoft Sans Serif", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbRules.ForeColor = SystemColors.ButtonFace;
            lbRules.Location = new Point(486, 69);
            lbRules.Margin = new Padding(5, 0, 5, 0);
            lbRules.Name = "lbRules";
            lbRules.Size = new Size(752, 86);
            lbRules.TabIndex = 0;
            lbRules.Text = "These are our rules!!!";
            // 
            // lbRule1
            // 
            lbRule1.AutoSize = true;
            lbRule1.Font = new Font("Microsoft Sans Serif", 20F);
            lbRule1.ForeColor = SystemColors.ButtonFace;
            lbRule1.Location = new Point(81, 249);
            lbRule1.Margin = new Padding(5, 0, 5, 0);
            lbRule1.Name = "lbRule1";
            lbRule1.Size = new Size(552, 63);
            lbRule1.TabIndex = 1;
            lbRule1.Text = "..rules to be displayed";
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.FlatStyle = FlatStyle.Flat;
            btReturnToDashboard.Font = new Font("Nirmala UI", 16F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = Color.FromArgb(0, 126, 249);
            btReturnToDashboard.Location = new Point(681, 1019);
            btReturnToDashboard.Margin = new Padding(5);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(302, 80);
            btReturnToDashboard.TabIndex = 6;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = true;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Nirmala UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(0, 126, 249);
            button1.Location = new Point(1337, 19);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(325, 80);
            button1.TabIndex = 7;
            button1.Text = "Change Rules";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btAddRules_Click;
            // 
            // Rules
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            ClientSize = new Size(1682, 1118);
            Controls.Add(button1);
            Controls.Add(btReturnToDashboard);
            Controls.Add(lbRule1);
            Controls.Add(lbRules);
            Margin = new Padding(5);
            Name = "Rules";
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
        private Button btReturnToDashboard;
        private Button button1;
        private Label lbRule6;
        private Label lbRule7;
        private Label lbRule8;
        private Label lbRule9;
        private Label label1;
    }
}