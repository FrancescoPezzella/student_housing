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
            pickDateOfBirthRegister = new DateTimePicker();
            tbPasswordRegister = new TextBox();
            lblPasswordRegister = new Label();
            lblDateOfBirthRegister = new Label();
            tbEmailRegister = new TextBox();
            tbLastNameResigter = new TextBox();
            lblLastNameRegister = new Label();
            lblEmailRegister = new Label();
            btnRegister = new Button();
            tbUsernameRegister = new TextBox();
            tbFirstNameRegister = new TextBox();
            lblFirstNameRegister = new Label();
            lblUsernameRegister = new Label();
            gbRegister.SuspendLayout();
            SuspendLayout();
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Nirmala UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegister.ForeColor = SystemColors.Window;
            lblRegister.Location = new Point(319, -2);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(263, 81);
            lblRegister.TabIndex = 1;
            lblRegister.Text = "Register";
            // 
            // gbRegister
            // 
            gbRegister.Controls.Add(pickDateOfBirthRegister);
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
            gbRegister.Location = new Point(12, 82);
            gbRegister.Name = "gbRegister";
            gbRegister.Size = new Size(909, 425);
            gbRegister.TabIndex = 6;
            gbRegister.TabStop = false;
            // 
            // pickDateOfBirthRegister
            // 
            pickDateOfBirthRegister.Location = new Point(501, 282);
            pickDateOfBirthRegister.Name = "pickDateOfBirthRegister";
            pickDateOfBirthRegister.Size = new Size(264, 27);
            pickDateOfBirthRegister.TabIndex = 14;
            // 
            // tbPasswordRegister
            // 
            tbPasswordRegister.Location = new Point(133, 275);
            tbPasswordRegister.Name = "tbPasswordRegister";
            tbPasswordRegister.PasswordChar = '*';
            tbPasswordRegister.Size = new Size(220, 27);
            tbPasswordRegister.TabIndex = 12;
            tbPasswordRegister.UseSystemPasswordChar = true;
            // 
            // lblPasswordRegister
            // 
            lblPasswordRegister.AutoSize = true;
            lblPasswordRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordRegister.ForeColor = SystemColors.Window;
            lblPasswordRegister.Location = new Point(167, 225);
            lblPasswordRegister.Name = "lblPasswordRegister";
            lblPasswordRegister.Size = new Size(139, 38);
            lblPasswordRegister.TabIndex = 10;
            lblPasswordRegister.Text = "Password";
            // 
            // lblDateOfBirthRegister
            // 
            lblDateOfBirthRegister.AutoSize = true;
            lblDateOfBirthRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateOfBirthRegister.ForeColor = SystemColors.Window;
            lblDateOfBirthRegister.Location = new Point(538, 225);
            lblDateOfBirthRegister.Name = "lblDateOfBirthRegister";
            lblDateOfBirthRegister.Size = new Size(187, 38);
            lblDateOfBirthRegister.TabIndex = 11;
            lblDateOfBirthRegister.Text = "Date of birth";
            // 
            // tbEmailRegister
            // 
            tbEmailRegister.Location = new Point(516, 176);
            tbEmailRegister.Name = "tbEmailRegister";
            tbEmailRegister.Size = new Size(220, 27);
            tbEmailRegister.TabIndex = 9;
            tbEmailRegister.KeyPress += tbEmailRegister_KeyPress;
            // 
            // tbLastNameResigter
            // 
            tbLastNameResigter.Location = new Point(516, 75);
            tbLastNameResigter.Name = "tbLastNameResigter";
            tbLastNameResigter.Size = new Size(220, 27);
            tbLastNameResigter.TabIndex = 8;
            // 
            // lblLastNameRegister
            // 
            lblLastNameRegister.AutoSize = true;
            lblLastNameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastNameRegister.ForeColor = SystemColors.Window;
            lblLastNameRegister.Location = new Point(551, 23);
            lblLastNameRegister.Name = "lblLastNameRegister";
            lblLastNameRegister.Size = new Size(150, 38);
            lblLastNameRegister.TabIndex = 6;
            lblLastNameRegister.Text = "Last name";
            // 
            // lblEmailRegister
            // 
            lblEmailRegister.AutoSize = true;
            lblEmailRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailRegister.ForeColor = SystemColors.Window;
            lblEmailRegister.Location = new Point(585, 122);
            lblEmailRegister.Name = "lblEmailRegister";
            lblEmailRegister.Size = new Size(89, 38);
            lblEmailRegister.TabIndex = 7;
            lblEmailRegister.Text = "Email";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 126, 249);
            btnRegister.Font = new Font("Nirmala UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.Window;
            btnRegister.Location = new Point(269, 329);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(331, 77);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // tbUsernameRegister
            // 
            tbUsernameRegister.Location = new Point(133, 176);
            tbUsernameRegister.Name = "tbUsernameRegister";
            tbUsernameRegister.Size = new Size(220, 27);
            tbUsernameRegister.TabIndex = 4;
            // 
            // tbFirstNameRegister
            // 
            tbFirstNameRegister.Location = new Point(133, 75);
            tbFirstNameRegister.Name = "tbFirstNameRegister";
            tbFirstNameRegister.Size = new Size(220, 27);
            tbFirstNameRegister.TabIndex = 3;
            // 
            // lblFirstNameRegister
            // 
            lblFirstNameRegister.AutoSize = true;
            lblFirstNameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstNameRegister.ForeColor = SystemColors.Window;
            lblFirstNameRegister.Location = new Point(160, 23);
            lblFirstNameRegister.Name = "lblFirstNameRegister";
            lblFirstNameRegister.Size = new Size(155, 38);
            lblFirstNameRegister.TabIndex = 1;
            lblFirstNameRegister.Text = "First name";
            // 
            // lblUsernameRegister
            // 
            lblUsernameRegister.AutoSize = true;
            lblUsernameRegister.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameRegister.ForeColor = SystemColors.Window;
            lblUsernameRegister.Location = new Point(167, 122);
            lblUsernameRegister.Name = "lblUsernameRegister";
            lblUsernameRegister.Size = new Size(148, 38);
            lblUsernameRegister.TabIndex = 2;
            lblUsernameRegister.Text = "Username";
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
        private TextBox tbPasswordRegister;
        private Label lblPasswordRegister;
        private Label lblDateOfBirthRegister;
        private DateTimePicker pickDateOfBirthRegister;
    }
}