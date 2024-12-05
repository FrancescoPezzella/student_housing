namespace HouseChoresManagement
{
    partial class LogInForm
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
            lblLogIn = new Label();
            lblUsernameLogIn = new Label();
            lblPasswordLogIn = new Label();
            tbUsernameLogIn = new TextBox();
            tbPasswordLogIn = new TextBox();
            gbLogIn = new GroupBox();
            btnLogIn = new Button();
            btnGoToRegister = new Button();
            gbLogIn.SuspendLayout();
            SuspendLayout();
            // 
            // lblLogIn
            // 
            lblLogIn.AutoSize = true;
            lblLogIn.Font = new Font("Nirmala UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogIn.ForeColor = SystemColors.Window;
            lblLogIn.Location = new Point(343, 0);
            lblLogIn.Name = "lblLogIn";
            lblLogIn.Size = new Size(212, 81);
            lblLogIn.TabIndex = 0;
            lblLogIn.Text = "Log In";
            // 
            // lblUsernameLogIn
            // 
            lblUsernameLogIn.AutoSize = true;
            lblUsernameLogIn.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameLogIn.ForeColor = SystemColors.Window;
            lblUsernameLogIn.Location = new Point(135, 67);
            lblUsernameLogIn.Name = "lblUsernameLogIn";
            lblUsernameLogIn.Size = new Size(156, 38);
            lblUsernameLogIn.TabIndex = 1;
            lblUsernameLogIn.Text = "Username:";
            // 
            // lblPasswordLogIn
            // 
            lblPasswordLogIn.AutoSize = true;
            lblPasswordLogIn.Font = new Font("Nirmala UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordLogIn.ForeColor = SystemColors.Window;
            lblPasswordLogIn.Location = new Point(135, 168);
            lblPasswordLogIn.Name = "lblPasswordLogIn";
            lblPasswordLogIn.Size = new Size(147, 38);
            lblPasswordLogIn.TabIndex = 2;
            lblPasswordLogIn.Text = "Password:";
            // 
            // tbUsernameLogIn
            // 
            tbUsernameLogIn.Location = new Point(293, 71);
            tbUsernameLogIn.Multiline = true;
            tbUsernameLogIn.Name = "tbUsernameLogIn";
            tbUsernameLogIn.Size = new Size(220, 34);
            tbUsernameLogIn.TabIndex = 3;
            // 
            // tbPasswordLogIn
            // 
            tbPasswordLogIn.Location = new Point(293, 172);
            tbPasswordLogIn.Multiline = true;
            tbPasswordLogIn.Name = "tbPasswordLogIn";
            tbPasswordLogIn.Size = new Size(220, 34);
            tbPasswordLogIn.TabIndex = 4;
            // 
            // gbLogIn
            // 
            gbLogIn.Controls.Add(btnGoToRegister);
            gbLogIn.Controls.Add(btnLogIn);
            gbLogIn.Controls.Add(tbPasswordLogIn);
            gbLogIn.Controls.Add(tbUsernameLogIn);
            gbLogIn.Controls.Add(lblUsernameLogIn);
            gbLogIn.Controls.Add(lblPasswordLogIn);
            gbLogIn.Location = new Point(121, 84);
            gbLogIn.Name = "gbLogIn";
            gbLogIn.Size = new Size(668, 425);
            gbLogIn.TabIndex = 5;
            gbLogIn.TabStop = false;
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.FromArgb(0, 126, 249);
            btnLogIn.Font = new Font("Nirmala UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogIn.ForeColor = SystemColors.Window;
            btnLogIn.Location = new Point(168, 278);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(331, 77);
            btnLogIn.TabIndex = 5;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // btnGoToRegister
            // 
            btnGoToRegister.BackColor = Color.FromArgb(46, 51, 73);
            btnGoToRegister.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGoToRegister.ForeColor = Color.FromArgb(0, 126, 249);
            btnGoToRegister.Location = new Point(168, 361);
            btnGoToRegister.Name = "btnGoToRegister";
            btnGoToRegister.Size = new Size(331, 39);
            btnGoToRegister.TabIndex = 6;
            btnGoToRegister.Text = "Don't have an account?";
            btnGoToRegister.UseVisualStyleBackColor = false;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(933, 530);
            Controls.Add(gbLogIn);
            Controls.Add(lblLogIn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LogInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LogInForm";
            gbLogIn.ResumeLayout(false);
            gbLogIn.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogIn;
        private Label lblUsernameLogIn;
        private Label lblPasswordLogIn;
        private TextBox tbUsernameLogIn;
        private TextBox tbPasswordLogIn;
        private GroupBox gbLogIn;
        private Button btnLogIn;
        private Button btnGoToRegister;
    }
}