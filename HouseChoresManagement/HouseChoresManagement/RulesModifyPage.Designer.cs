namespace HouseChoresManagement
{
    partial class RulesModifyPage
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
            tbWriteRule = new TextBox();
            nudRuleNum = new NumericUpDown();
            button1 = new Button();
            rbAdd = new RadioButton();
            rbEdit = new RadioButton();
            rbDelete = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)nudRuleNum).BeginInit();
            SuspendLayout();
            // 
            // lbQuestion1
            // 
            lbQuestion1.AutoSize = true;
            lbQuestion1.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbQuestion1.ForeColor = SystemColors.ButtonFace;
            lbQuestion1.Location = new Point(212, 63);
            lbQuestion1.Margin = new Padding(5, 0, 5, 0);
            lbQuestion1.Name = "lbQuestion1";
            lbQuestion1.Size = new Size(499, 50);
            lbQuestion1.TabIndex = 2;
            lbQuestion1.Text = "What would you like to do?";
            // 
            // tbWriteRule
            // 
            tbWriteRule.Location = new Point(352, 422);
            tbWriteRule.Name = "tbWriteRule";
            tbWriteRule.Size = new Size(359, 39);
            tbWriteRule.TabIndex = 6;
            // 
            // nudRuleNum
            // 
            nudRuleNum.Location = new Point(212, 422);
            nudRuleNum.Name = "nudRuleNum";
            nudRuleNum.Size = new Size(93, 39);
            nudRuleNum.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(212, 509);
            button1.Name = "button1";
            button1.Size = new Size(499, 46);
            button1.TabIndex = 8;
            button1.Text = "Confirm changes";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // rbAdd
            // 
            rbAdd.AutoSize = true;
            rbAdd.ForeColor = SystemColors.ButtonHighlight;
            rbAdd.Location = new Point(216, 169);
            rbAdd.Name = "rbAdd";
            rbAdd.Size = new Size(88, 36);
            rbAdd.TabIndex = 9;
            rbAdd.TabStop = true;
            rbAdd.Text = "Add";
            rbAdd.UseVisualStyleBackColor = true;
            rbAdd.CheckedChanged += rbAdd_CheckedChanged;
            // 
            // rbEdit
            // 
            rbEdit.AutoSize = true;
            rbEdit.ForeColor = SystemColors.ButtonHighlight;
            rbEdit.Location = new Point(214, 251);
            rbEdit.Name = "rbEdit";
            rbEdit.Size = new Size(85, 36);
            rbEdit.TabIndex = 10;
            rbEdit.TabStop = true;
            rbEdit.Text = "Edit";
            rbEdit.UseVisualStyleBackColor = true;
            rbEdit.CheckedChanged += rbEdit_CheckedChanged;
            // 
            // rbDelete
            // 
            rbDelete.AutoSize = true;
            rbDelete.ForeColor = SystemColors.ButtonHighlight;
            rbDelete.Location = new Point(212, 337);
            rbDelete.Name = "rbDelete";
            rbDelete.Size = new Size(115, 36);
            rbDelete.TabIndex = 11;
            rbDelete.TabStop = true;
            rbDelete.Text = "Delete";
            rbDelete.UseVisualStyleBackColor = true;
            rbDelete.CheckedChanged += rbDelete_CheckedChanged;
            // 
            // RulesModify
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            ClientSize = new Size(906, 615);
            Controls.Add(rbDelete);
            Controls.Add(rbEdit);
            Controls.Add(rbAdd);
            Controls.Add(button1);
            Controls.Add(nudRuleNum);
            Controls.Add(tbWriteRule);
            Controls.Add(lbQuestion1);
            Margin = new Padding(5);
            Name = "RulesModify";
            Text = "RulesModify";
            ((System.ComponentModel.ISupportInitialize)nudRuleNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbQuestion1;
        private TextBox tbEditRule;
        private NumericUpDown nudEditRuleNum;
        private TextBox tbWriteRule;
        private NumericUpDown nudRuleNum;
        private Button button1;
        private RadioButton rbAdd;
        private RadioButton rbEdit;
        private RadioButton rbDelete;
    }
}