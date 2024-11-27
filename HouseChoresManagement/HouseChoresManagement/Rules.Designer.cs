namespace HouseChoresManagement
{
    partial class Rules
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
            lbRule2 = new Label();
            lbRule3 = new Label();
            lbRule4 = new Label();
            lbRule5 = new Label();
            btReturnToDashboard = new Button();
            SuspendLayout();
            // 
            // lbRules
            // 
            lbRules.AutoSize = true;
            lbRules.Font = new Font("Tempus Sans ITC", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbRules.ForeColor = SystemColors.ButtonFace;
            lbRules.Location = new Point(299, 43);
            lbRules.Name = "lbRules";
            lbRules.Size = new Size(431, 61);
            lbRules.TabIndex = 0;
            lbRules.Text = "These are our rules!!!";
            // 
            // lbRule1
            // 
            lbRule1.AutoSize = true;
            lbRule1.Font = new Font("Tempus Sans ITC", 14F);
            lbRule1.ForeColor = SystemColors.ButtonFace;
            lbRule1.Location = new Point(360, 152);
            lbRule1.Name = "lbRule1";
            lbRule1.Size = new Size(291, 31);
            lbRule1.TabIndex = 1;
            lbRule1.Text = "1. No meddling after 11 PM.";
            // 
            // lbRule2
            // 
            lbRule2.AutoSize = true;
            lbRule2.Font = new Font("Tempus Sans ITC", 14F);
            lbRule2.ForeColor = SystemColors.ButtonFace;
            lbRule2.Location = new Point(360, 207);
            lbRule2.Name = "lbRule2";
            lbRule2.Size = new Size(288, 31);
            lbRule2.TabIndex = 2;
            lbRule2.Text = "2. No pre-approved parties!";
            // 
            // lbRule3
            // 
            lbRule3.AutoSize = true;
            lbRule3.Font = new Font("Tempus Sans ITC", 14F);
            lbRule3.ForeColor = SystemColors.ButtonFace;
            lbRule3.Location = new Point(181, 264);
            lbRule3.Name = "lbRule3";
            lbRule3.Size = new Size(648, 31);
            lbRule3.TabIndex = 3;
            lbRule3.Text = "3. No alcoholic beverages on house grounds (inside is allowed)!";
            // 
            // lbRule4
            // 
            lbRule4.AutoSize = true;
            lbRule4.Font = new Font("Tempus Sans ITC", 14F);
            lbRule4.ForeColor = SystemColors.ButtonFace;
            lbRule4.Location = new Point(360, 324);
            lbRule4.Name = "lbRule4";
            lbRule4.Size = new Size(318, 31);
            lbRule4.TabIndex = 4;
            lbRule4.Text = "4. No destruction of property!";
            // 
            // lbRule5
            // 
            lbRule5.AutoSize = true;
            lbRule5.Font = new Font("Tempus Sans ITC", 14F);
            lbRule5.ForeColor = SystemColors.ButtonFace;
            lbRule5.Location = new Point(152, 379);
            lbRule5.Name = "lbRule5";
            lbRule5.Size = new Size(748, 31);
            lbRule5.TabIndex = 5;
            lbRule5.Text = "5. No bullying, harassing or assaulting others! Zero tolerance for violence!";
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.FlatStyle = FlatStyle.Flat;
            btReturnToDashboard.Font = new Font("Nirmala UI", 16F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = Color.FromArgb(0, 126, 249);
            btReturnToDashboard.Location = new Point(410, 467);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(186, 50);
            btReturnToDashboard.TabIndex = 6;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = true;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // Rules
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            ClientSize = new Size(1035, 587);
            Controls.Add(btReturnToDashboard);
            Controls.Add(lbRule5);
            Controls.Add(lbRule4);
            Controls.Add(lbRule3);
            Controls.Add(lbRule2);
            Controls.Add(lbRule1);
            Controls.Add(lbRules);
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
    }
}