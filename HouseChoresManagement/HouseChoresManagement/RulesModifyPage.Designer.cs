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
            nudRuleNum = new NumericUpDown();
            button1 = new Button();
            rbAdd = new RadioButton();
            rbEdit = new RadioButton();
            rbDelete = new RadioButton();
            tbRuleThing = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudRuleNum).BeginInit();
            SuspendLayout();
            // 
            // lbQuestion1
            // 
            lbQuestion1.AutoSize = true;
            lbQuestion1.BackColor = Color.FromArgb(192, 255, 192);
            lbQuestion1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lbQuestion1.ForeColor = SystemColors.ControlText;
            lbQuestion1.Location = new Point(207, 117);
            lbQuestion1.Name = "lbQuestion1";
            lbQuestion1.Size = new Size(518, 54);
            lbQuestion1.TabIndex = 2;
            lbQuestion1.Text = "What would you like to do?";
            // 
            // nudRuleNum
            // 
            nudRuleNum.Location = new Point(438, 271);
            nudRuleNum.Margin = new Padding(2);
            nudRuleNum.Name = "nudRuleNum";
            nudRuleNum.Size = new Size(57, 27);
            nudRuleNum.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 192);
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button1.Location = new Point(346, 361);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(240, 29);
            button1.TabIndex = 8;
            button1.Text = "Confirm changes";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // rbAdd
            // 
            rbAdd.AutoSize = true;
            rbAdd.BackColor = Color.FromArgb(192, 255, 192);
            rbAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            rbAdd.ForeColor = SystemColors.ControlText;
            rbAdd.Location = new Point(300, 195);
            rbAdd.Margin = new Padding(2);
            rbAdd.Name = "rbAdd";
            rbAdd.Size = new Size(70, 32);
            rbAdd.TabIndex = 9;
            rbAdd.TabStop = true;
            rbAdd.Text = "Add";
            rbAdd.UseVisualStyleBackColor = false;
            rbAdd.CheckedChanged += rbAdd_CheckedChanged;
            // 
            // rbEdit
            // 
            rbEdit.AutoSize = true;
            rbEdit.BackColor = Color.FromArgb(192, 255, 192);
            rbEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            rbEdit.ForeColor = SystemColors.ControlText;
            rbEdit.Location = new Point(433, 222);
            rbEdit.Margin = new Padding(2);
            rbEdit.Name = "rbEdit";
            rbEdit.Size = new Size(67, 32);
            rbEdit.TabIndex = 10;
            rbEdit.TabStop = true;
            rbEdit.Text = "Edit";
            rbEdit.UseVisualStyleBackColor = false;
            rbEdit.CheckedChanged += rbEdit_CheckedChanged;
            // 
            // rbDelete
            // 
            rbDelete.AutoSize = true;
            rbDelete.BackColor = Color.FromArgb(192, 255, 192);
            rbDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            rbDelete.ForeColor = SystemColors.ControlText;
            rbDelete.Location = new Point(566, 195);
            rbDelete.Margin = new Padding(2);
            rbDelete.Name = "rbDelete";
            rbDelete.Size = new Size(92, 32);
            rbDelete.TabIndex = 11;
            rbDelete.TabStop = true;
            rbDelete.Text = "Delete";
            rbDelete.UseVisualStyleBackColor = false;
            rbDelete.CheckedChanged += rbDelete_CheckedChanged;
            // 
            // tbRuleThing
            // 
            tbRuleThing.Location = new Point(305, 318);
            tbRuleThing.Name = "tbRuleThing";
            tbRuleThing.Size = new Size(322, 27);
            tbRuleThing.TabIndex = 12;
            // 
            // RulesModifyPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 30, 54);
            BackgroundImage = Properties.Resources.green_frame;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 530);
            Controls.Add(tbRuleThing);
            Controls.Add(rbDelete);
            Controls.Add(rbEdit);
            Controls.Add(rbAdd);
            Controls.Add(button1);
            Controls.Add(nudRuleNum);
            Controls.Add(lbQuestion1);
            Name = "RulesModifyPage";
            Text = "RulesModify";
            ((System.ComponentModel.ISupportInitialize)nudRuleNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbQuestion1;
        private TextBox tbEditRule;
        private NumericUpDown nudEditRuleNum;
        private TextBox rtbRule;
        private NumericUpDown nudRuleNum;
        private Button button1;
        private RadioButton rbAdd;
        private RadioButton rbEdit;
        private RadioButton rbDelete;
        private TextBox tbRuleThing;
    }
}