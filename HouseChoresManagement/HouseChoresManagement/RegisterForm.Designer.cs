namespace HouseChoresManagement
{
    partial class RegisterForm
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
            lblRegister = new Label();
            gbRegister = new GroupBox();
            btnRegister = new Button();
            tbUsernameRegister = new TextBox();
            tbFirstNameRegister = new TextBox();
            lblFirstNameRegister = new Label();
            lblUsernameRegister = new Label();
            tbEmailRegister = new TextBox();
            tbLastNameResigter = new TextBox();
            lblLastNameRegister = new Label();
            lblEmailRegister = new Label();
            tbDateOfBirthRegister = new TextBox();
            tbPasswordRegister = new TextBox();
            lblPasswordRegister = new Label();
            lblDateOfBirthRegister = new Label();
            gbRegister.SuspendLayout();
            SuspendLayout();
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Nirmala UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegister.ForeColor = SystemColors.Window;
            lblRegister.Location = new Point(322, -2);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(263, 81);
            lblRegister.TabIndex = 1;
            lblRegister.Text = "Register";
            // 
            // gbRegister
            // 
            gbRegister.Controls.Add(tbDateOfBirthRegister);
            gbRegister.Controls.Add(tbPasswordRegister);
            gbRegister.Controls.Add(lblPasswordRegister);
            gbRegister.Controls.Add(lblDateOfBirthRegister);
            gbRegister.Controls.Add(tbEmailRegister);
            gbRegister.Controls.Add(tbLastNameResigter);
            gbRegister.Controls.Add(lblLastNameRegister);
            gbRegister.Controls.Add(lblEmailRegister);
            gbRegister.Controls.Add(btnRegister);
            gbRegister.Controls.Add(tbUsernameRegister);
            gbRegister.Controls.Add(tbFirstNameRegister);
            gbRegister.Controls.Add(lblFirstNameRegister);
            gbRegister.Controls.Add(lblUsernameRegister);
            gbRegister.Location = new Point(27, 82);
            gbRegister.Name = "gbRegister";
            gbRegister.Size = new Size(894, 425);
            gbRegister.TabIndex = 6;
            gbRegister.TabStop = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 126, 249);
            btnRegister.Font = new Font("Nirmala UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.Window;
            btnRegister.Location = new Point(272, 317);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(331, 77);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // tbUsernameRegister
            // 
            tbUsernameRegister.Location = new Point(183, 140);
            tbUsernameRegister.Multiline = true;
            tbUsernameRegister.Name = "tbUsernameRegister";
            tbUsernameRegister.Size = new Size(220, 34);
            tbUsernameRegister.TabIndex = 4;
            // 
            // tbFirstNameRegister
            // 
            tbFirstNameRegister.Location = new Point(183, 55);
            tbFirstNameRegister.Multiline = true;
            tbFirstNameRegister.Name = "tbFirstNameRegister";
            tbFirstNameRegister.Size = new Size(220, 34);
            tbFirstNameRegister.TabIndex = 3;
            // 
            // lblFirstNameRegister
            // 
            lblFirstNameRegister.AutoSize = true;
            lblFirstNameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstNameRegister.ForeColor = SystemColors.Window;
            lblFirstNameRegister.Location = new Point(14, 51);
            lblFirstNameRegister.Name = "lblFirstNameRegister";
            lblFirstNameRegister.Size = new Size(163, 38);
            lblFirstNameRegister.TabIndex = 1;
            lblFirstNameRegister.Text = "First name:";
            // 
            // lblUsernameRegister
            // 
            lblUsernameRegister.AutoSize = true;
            lblUsernameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameRegister.ForeColor = SystemColors.Window;
            lblUsernameRegister.Location = new Point(21, 136);
            lblUsernameRegister.Name = "lblUsernameRegister";
            lblUsernameRegister.Size = new Size(156, 38);
            lblUsernameRegister.TabIndex = 2;
            lblUsernameRegister.Text = "Username:";
            // 
            // tbEmailRegister
            // 
            tbEmailRegister.Location = new Point(649, 144);
            tbEmailRegister.Multiline = true;
            tbEmailRegister.Name = "tbEmailRegister";
            tbEmailRegister.Size = new Size(220, 34);
            tbEmailRegister.TabIndex = 9;
            // 
            // tbLastNameResigter
            // 
            tbLastNameResigter.Location = new Point(649, 51);
            tbLastNameResigter.Multiline = true;
            tbLastNameResigter.Name = "tbLastNameResigter";
            tbLastNameResigter.Size = new Size(220, 34);
            tbLastNameResigter.TabIndex = 8;
            // 
            // lblLastNameRegister
            // 
            lblLastNameRegister.AutoSize = true;
            lblLastNameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastNameRegister.ForeColor = SystemColors.Window;
            lblLastNameRegister.Location = new Point(485, 47);
            lblLastNameRegister.Name = "lblLastNameRegister";
            lblLastNameRegister.Size = new Size(158, 38);
            lblLastNameRegister.TabIndex = 6;
            lblLastNameRegister.Text = "Last name:";
            // 
            // lblEmailRegister
            // 
            lblEmailRegister.AutoSize = true;
            lblEmailRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailRegister.ForeColor = SystemColors.Window;
            lblEmailRegister.Location = new Point(546, 140);
            lblEmailRegister.Name = "lblEmailRegister";
            lblEmailRegister.Size = new Size(97, 38);
            lblEmailRegister.TabIndex = 7;
            lblEmailRegister.Text = "Email:";
            // 
            // tbDateOfBirthRegister
            // 
            tbDateOfBirthRegister.Location = new Point(649, 229);
            tbDateOfBirthRegister.Multiline = true;
            tbDateOfBirthRegister.Name = "tbDateOfBirthRegister";
            tbDateOfBirthRegister.Size = new Size(220, 34);
            tbDateOfBirthRegister.TabIndex = 13;
            // 
            // tbPasswordRegister
            // 
            tbPasswordRegister.Location = new Point(183, 229);
            tbPasswordRegister.Multiline = true;
            tbPasswordRegister.Name = "tbPasswordRegister";
            tbPasswordRegister.Size = new Size(220, 34);
            tbPasswordRegister.TabIndex = 12;
            // 
            // lblPasswordRegister
            // 
            lblPasswordRegister.AutoSize = true;
            lblPasswordRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordRegister.ForeColor = SystemColors.Window;
            lblPasswordRegister.Location = new Point(30, 225);
            lblPasswordRegister.Name = "lblPasswordRegister";
            lblPasswordRegister.Size = new Size(147, 38);
            lblPasswordRegister.TabIndex = 10;
            lblPasswordRegister.Text = "Password:";
            // 
            // lblDateOfBirthRegister
            // 
            lblDateOfBirthRegister.AutoSize = true;
            lblDateOfBirthRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateOfBirthRegister.ForeColor = SystemColors.Window;
            lblDateOfBirthRegister.Location = new Point(448, 225);
            lblDateOfBirthRegister.Name = "lblDateOfBirthRegister";
            lblDateOfBirthRegister.Size = new Size(195, 38);
            lblDateOfBirthRegister.TabIndex = 11;
            lblDateOfBirthRegister.Text = "Date of birth:";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(933, 530);
            Controls.Add(gbRegister);
            Controls.Add(lblRegister);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            gbRegister.ResumeLayout(false);
            gbRegister.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegister;
        private GroupBox gbRegister;
        private Button btnRegister;
        private TextBox tbUsernameRegister;
        private TextBox tbFirstNameRegister;
        private Label lblFirstNameRegister;
        private Label lblUsernameRegister;
        private TextBox tbEmailRegister;
        private TextBox tbLastNameResigter;
        private Label lblLastNameRegister;
        private Label lblEmailRegister;
        private TextBox tbDateOfBirthRegister;
        private TextBox tbPasswordRegister;
        private Label lblPasswordRegister;
        private Label lblDateOfBirthRegister;
    }
}