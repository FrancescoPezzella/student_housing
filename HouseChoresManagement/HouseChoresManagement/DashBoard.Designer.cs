namespace HouseChoresManagement
{
    partial class Dashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            navbar = new Panel();
            pnlButtons = new Panel();
            aboutUs = new Button();
            panel1 = new Panel();
            logo = new PictureBox();
            Calendar = new Button();
            Rules = new Button();
            dashboardButton = new Button();
            pnlPeoplesChores = new Panel();
            pnlPeopleChoresTitle = new Panel();
            lblPeoplesChores = new Label();
            pnpPersonalChores = new Panel();
            pnlPersonalChoresTitle = new Panel();
            lblPersonalChores = new Label();
            panel4 = new Panel();
            pnlAnnouncements = new Panel();
            pnlAnnouncementsTitle = new Panel();
            lblAnnouncements = new Label();
            navbar.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            pnlPeoplesChores.SuspendLayout();
            pnlPeopleChoresTitle.SuspendLayout();
            pnpPersonalChores.SuspendLayout();
            pnlPersonalChoresTitle.SuspendLayout();
            pnlAnnouncements.SuspendLayout();
            pnlAnnouncementsTitle.SuspendLayout();
            SuspendLayout();
            // 
            // navbar
            // 
            navbar.BackColor = Color.FromArgb(24, 30, 54);
            navbar.Controls.Add(pnlButtons);
            navbar.Controls.Add(aboutUs);
            navbar.Controls.Add(panel1);
            navbar.Controls.Add(Calendar);
            navbar.Controls.Add(Rules);
            navbar.Controls.Add(dashboardButton);
            navbar.Dock = DockStyle.Left;
            navbar.Location = new Point(0, 0);
            navbar.Margin = new Padding(5);
            navbar.Name = "navbar";
            navbar.Size = new Size(302, 923);
            navbar.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.FromArgb(0, 126, 249);
            pnlButtons.Location = new Point(0, 402);
            pnlButtons.Margin = new Padding(5);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(5, 224);
            pnlButtons.TabIndex = 6;
            // 
            // aboutUs
            // 
            aboutUs.FlatAppearance.BorderSize = 0;
            aboutUs.FlatStyle = FlatStyle.Flat;
            aboutUs.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            aboutUs.ForeColor = Color.FromArgb(0, 126, 249);
            aboutUs.Location = new Point(-5, 570);
            aboutUs.Margin = new Padding(5);
            aboutUs.Name = "aboutUs";
            aboutUs.Size = new Size(302, 46);
            aboutUs.TabIndex = 5;
            aboutUs.Text = "About us";
            aboutUs.UseVisualStyleBackColor = true;
            aboutUs.Click += aboutUs_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(logo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(302, 230);
            panel1.TabIndex = 0;
            // 
            // logo
            // 
            logo.Dock = DockStyle.Fill;
            logo.Image = Properties.Resources.logoHousemate;
            logo.Location = new Point(0, 0);
            logo.Margin = new Padding(5);
            logo.Name = "logo";
            logo.Size = new Size(302, 230);
            logo.SizeMode = PictureBoxSizeMode.StretchImage;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // Calendar
            // 
            Calendar.FlatAppearance.BorderSize = 0;
            Calendar.FlatStyle = FlatStyle.Flat;
            Calendar.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Calendar.ForeColor = Color.FromArgb(0, 126, 249);
            Calendar.Location = new Point(-5, 458);
            Calendar.Margin = new Padding(5);
            Calendar.Name = "Calendar";
            Calendar.Size = new Size(302, 46);
            Calendar.TabIndex = 2;
            Calendar.Text = "Calendar";
            Calendar.UseVisualStyleBackColor = true;
            Calendar.Click += Calendar_Click;
            // 
            // Rules
            // 
            Rules.FlatAppearance.BorderSize = 0;
            Rules.FlatStyle = FlatStyle.Flat;
            Rules.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Rules.ForeColor = Color.FromArgb(0, 126, 249);
            Rules.Location = new Point(-5, 514);
            Rules.Margin = new Padding(5);
            Rules.Name = "Rules";
            Rules.Size = new Size(302, 46);
            Rules.TabIndex = 4;
            Rules.Text = "Rules";
            Rules.UseVisualStyleBackColor = true;
            Rules.Click += Rules_Click;
            // 
            // dashboardButton
            // 
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dashboardButton.ForeColor = Color.FromArgb(0, 126, 249);
            dashboardButton.Location = new Point(-5, 402);
            dashboardButton.Margin = new Padding(5);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(302, 46);
            dashboardButton.TabIndex = 1;
            dashboardButton.Text = "Dashboard";
            dashboardButton.UseVisualStyleBackColor = true;
            dashboardButton.Click += dashboardButton_Click;
            // 
            // pnlPeoplesChores
            // 
            pnlPeoplesChores.BackColor = Color.FromArgb(37, 42, 64);
            pnlPeoplesChores.Controls.Add(pnlPeopleChoresTitle);
            pnlPeoplesChores.Location = new Point(312, 19);
            pnlPeoplesChores.Margin = new Padding(5);
            pnlPeoplesChores.Name = "pnlPeoplesChores";
            pnlPeoplesChores.Size = new Size(592, 405);
            pnlPeoplesChores.TabIndex = 1;
            // 
            // pnlPeopleChoresTitle
            // 
            pnlPeopleChoresTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlPeopleChoresTitle.Controls.Add(lblPeoplesChores);
            pnlPeopleChoresTitle.Dock = DockStyle.Top;
            pnlPeopleChoresTitle.Location = new Point(0, 0);
            pnlPeopleChoresTitle.Margin = new Padding(5);
            pnlPeopleChoresTitle.Name = "pnlPeopleChoresTitle";
            pnlPeopleChoresTitle.Size = new Size(592, 56);
            pnlPeopleChoresTitle.TabIndex = 0;
            // 
            // lblPeoplesChores
            // 
            lblPeoplesChores.AutoSize = true;
            lblPeoplesChores.Dock = DockStyle.Left;
            lblPeoplesChores.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeoplesChores.ForeColor = SystemColors.Window;
            lblPeoplesChores.Location = new Point(0, 0);
            lblPeoplesChores.Margin = new Padding(5, 0, 5, 0);
            lblPeoplesChores.Name = "lblPeoplesChores";
            lblPeoplesChores.Size = new Size(265, 50);
            lblPeoplesChores.TabIndex = 0;
            lblPeoplesChores.Text = "People chores";
            // 
            // pnpPersonalChores
            // 
            pnpPersonalChores.BackColor = Color.FromArgb(37, 42, 64);
            pnpPersonalChores.Controls.Add(pnlPersonalChoresTitle);
            pnpPersonalChores.Controls.Add(panel4);
            pnpPersonalChores.Location = new Point(942, 19);
            pnpPersonalChores.Margin = new Padding(5);
            pnpPersonalChores.Name = "pnpPersonalChores";
            pnpPersonalChores.Size = new Size(583, 405);
            pnpPersonalChores.TabIndex = 2;
            // 
            // pnlPersonalChoresTitle
            // 
            pnlPersonalChoresTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlPersonalChoresTitle.Controls.Add(lblPersonalChores);
            pnlPersonalChoresTitle.Dock = DockStyle.Top;
            pnlPersonalChoresTitle.Location = new Point(0, 0);
            pnlPersonalChoresTitle.Margin = new Padding(5);
            pnlPersonalChoresTitle.Name = "pnlPersonalChoresTitle";
            pnlPersonalChoresTitle.Size = new Size(583, 56);
            pnlPersonalChoresTitle.TabIndex = 3;
            // 
            // lblPersonalChores
            // 
            lblPersonalChores.AutoSize = true;
            lblPersonalChores.Dock = DockStyle.Left;
            lblPersonalChores.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonalChores.ForeColor = SystemColors.Window;
            lblPersonalChores.Location = new Point(0, 0);
            lblPersonalChores.Margin = new Padding(5, 0, 5, 0);
            lblPersonalChores.Name = "lblPersonalChores";
            lblPersonalChores.Size = new Size(300, 50);
            lblPersonalChores.TabIndex = 0;
            lblPersonalChores.Text = "Personal Chores";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(37, 42, 64);
            panel4.Location = new Point(630, 0);
            panel4.Margin = new Padding(5);
            panel4.Name = "panel4";
            panel4.Size = new Size(621, 397);
            panel4.TabIndex = 2;
            // 
            // pnlAnnouncements
            // 
            pnlAnnouncements.BackColor = Color.FromArgb(37, 42, 64);
            pnlAnnouncements.Controls.Add(pnlAnnouncementsTitle);
            pnlAnnouncements.Location = new Point(312, 458);
            pnlAnnouncements.Margin = new Padding(5);
            pnlAnnouncements.Name = "pnlAnnouncements";
            pnlAnnouncements.Size = new Size(1214, 446);
            pnlAnnouncements.TabIndex = 3;
            // 
            // pnlAnnouncementsTitle
            // 
            pnlAnnouncementsTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlAnnouncementsTitle.Controls.Add(lblAnnouncements);
            pnlAnnouncementsTitle.Dock = DockStyle.Top;
            pnlAnnouncementsTitle.Location = new Point(0, 0);
            pnlAnnouncementsTitle.Margin = new Padding(5);
            pnlAnnouncementsTitle.Name = "pnlAnnouncementsTitle";
            pnlAnnouncementsTitle.Size = new Size(1214, 66);
            pnlAnnouncementsTitle.TabIndex = 0;
            // 
            // lblAnnouncements
            // 
            lblAnnouncements.AutoSize = true;
            lblAnnouncements.Dock = DockStyle.Left;
            lblAnnouncements.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnnouncements.ForeColor = SystemColors.Window;
            lblAnnouncements.Location = new Point(0, 0);
            lblAnnouncements.Margin = new Padding(5, 0, 5, 0);
            lblAnnouncements.Name = "lblAnnouncements";
            lblAnnouncements.Size = new Size(303, 50);
            lblAnnouncements.TabIndex = 0;
            lblAnnouncements.Text = "Announcements";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1545, 923);
            Controls.Add(pnlAnnouncements);
            Controls.Add(pnpPersonalChores);
            Controls.Add(pnlPeoplesChores);
            Controls.Add(navbar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load;
            navbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            pnlPeoplesChores.ResumeLayout(false);
            pnlPeopleChoresTitle.ResumeLayout(false);
            pnlPeopleChoresTitle.PerformLayout();
            pnpPersonalChores.ResumeLayout(false);
            pnlPersonalChoresTitle.ResumeLayout(false);
            pnlPersonalChoresTitle.PerformLayout();
            pnlAnnouncements.ResumeLayout(false);
            pnlAnnouncementsTitle.ResumeLayout(false);
            pnlAnnouncementsTitle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel navbar;
        private Panel panel1;
        private PictureBox logo;
        private Button dashboardButton;
        private Button aboutUs;
        private Button Rules;
        private Button Calendar;
        private Panel pnlButtons;
        private Panel pnlPeoplesChores;
        private Panel panel2;
        private Panel pnpPersonalChores;
        private Panel panel4;
        private Panel pnlAnnouncements;
        private Panel pnlPeopleChoresTitle;
        private Panel pnlPersonalChoresTitle;
        private Panel pnlAnnouncementsTitle;
        private Label lblPeoplesChores;
        private Label lblPersonalChores;
        private Label lblAnnouncements;
    }
}
