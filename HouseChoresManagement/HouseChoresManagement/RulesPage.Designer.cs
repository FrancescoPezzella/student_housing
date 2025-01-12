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
            listBox1 = new ListBox();
            btnNewRule = new Button();
            lblNewRule = new Label();
            rtbNewRule = new RichTextBox();
            btnConfirmRule = new Button();
            SuspendLayout();
            // 
            // lbRules
            // 
            lbRules.AutoSize = true;
            lbRules.Font = new Font("Microsoft Sans Serif", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbRules.ForeColor = Color.RoyalBlue;
            lbRules.Location = new Point(42, 45);
            lbRules.Margin = new Padding(5, 0, 5, 0);
            lbRules.Name = "lbRules";
            lbRules.Size = new Size(734, 86);
            lbRules.TabIndex = 0;
            lbRules.Text = "HOUSE RULES >>>";
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 14F);
            listBox1.ForeColor = Color.RoyalBlue;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 50;
            listBox1.Location = new Point(56, 179);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1556, 804);
            listBox1.TabIndex = 8;
            listBox1.DoubleClick += listBox1_DoubleClick;
            // 
            // btnNewRule
            // 
            btnNewRule.Location = new Point(1430, 62);
            btnNewRule.Name = "btnNewRule";
            btnNewRule.Size = new Size(182, 69);
            btnNewRule.TabIndex = 9;
            btnNewRule.Text = "Add rule";
            btnNewRule.UseVisualStyleBackColor = true;
            btnNewRule.Click += btnAddRule_Click;
            // 
            // lblNewRule
            // 
            lblNewRule.AutoSize = true;
            lblNewRule.ForeColor = Color.Gray;
            lblNewRule.Location = new Point(932, 62);
            lblNewRule.Name = "lblNewRule";
            lblNewRule.Size = new Size(115, 32);
            lblNewRule.TabIndex = 10;
            lblNewRule.Text = "New rule:";
            // 
            // rtbNewRule
            // 
            rtbNewRule.Location = new Point(1069, 62);
            rtbNewRule.Name = "rtbNewRule";
            rtbNewRule.Size = new Size(331, 69);
            rtbNewRule.TabIndex = 11;
            rtbNewRule.Text = "";
            // 
            // btnConfirmRule
            // 
            btnConfirmRule.Location = new Point(1430, 62);
            btnConfirmRule.Name = "btnConfirmRule";
            btnConfirmRule.Size = new Size(182, 69);
            btnConfirmRule.TabIndex = 12;
            btnConfirmRule.Text = "Confirm";
            btnConfirmRule.UseVisualStyleBackColor = true;
            btnConfirmRule.Click += btnConfirmRule_Click;
            // 
            // RulesPage
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            ClientSize = new Size(1668, 1055);
            Controls.Add(btnConfirmRule);
            Controls.Add(rtbNewRule);
            Controls.Add(lblNewRule);
            Controls.Add(btnNewRule);
            Controls.Add(listBox1);
            Controls.Add(lbRules);
            ForeColor = SystemColors.ControlDarkDark;
            Margin = new Padding(5);
            Name = "RulesPage";
            Text = "Rules";
            FormClosing += RulesPage_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbRules;
        private Label lbRule2;
        private Label lbRule3;
        private Label lbRule4;
        private Label lbRule5;
        private Label lbRule6;
        private Label lbRule7;
        private Label lbRule8;
        private Label lbRule9;
        private Label label1;
        private ListBox listBox1;
        private Button btnNewRule;
        private Label lblNewRule;
        private RichTextBox rtbNewRule;
        private Button btnConfirmRule;
    }
}