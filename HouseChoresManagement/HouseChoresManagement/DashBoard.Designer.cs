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
            lblCurrentlyLoggedUser = new Label();
            btnComplaint = new Button();
            pnlButtons = new Panel();
            aboutUs = new Button();
            panel1 = new Panel();
            logo = new PictureBox();
            Calendar = new Button();
            Rules = new Button();
            dashboardButton = new Button();
            pnlPeoplesChores = new Panel();
            listViewPeoplesChores = new ListView();
            personColumnListView = new ColumnHeader();
            choresColumnListView = new ColumnHeader();
            pnlPeopleChoresTitle = new Panel();
            lblPeoplesChores = new Label();
            pnpPersonalChores = new Panel();
            allDoneLabel = new Label();
            checkedListBox1 = new CheckedListBox();
            pnlPersonalChoresTitle = new Panel();
            lblPersonalChores = new Label();
            panel4 = new Panel();
            pnlAnnouncements = new Panel();
            listViewAnnouncements = new ListView();
            statusAnnouncementListView = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            announcementListView = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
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
            navbar.Controls.Add(lblCurrentlyLoggedUser);
            navbar.Controls.Add(btnComplaint);
            navbar.Controls.Add(pnlButtons);
            navbar.Controls.Add(aboutUs);
            navbar.Controls.Add(panel1);
            navbar.Controls.Add(Calendar);
            navbar.Controls.Add(Rules);
            navbar.Controls.Add(dashboardButton);
            navbar.Dock = DockStyle.Left;
            navbar.Location = new Point(0, 0);
            navbar.Margin = new Padding(4, 2, 4, 2);
            navbar.Name = "navbar";
            navbar.Size = new Size(186, 573);
            navbar.TabIndex = 0;
            // 
            // lblCurrentlyLoggedUser
            // 
            lblCurrentlyLoggedUser.AutoSize = true;
            lblCurrentlyLoggedUser.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentlyLoggedUser.ForeColor = SystemColors.Window;
            lblCurrentlyLoggedUser.Location = new Point(32, 171);
            lblCurrentlyLoggedUser.Margin = new Padding(4, 0, 4, 0);
            lblCurrentlyLoggedUser.Name = "lblCurrentlyLoggedUser";
            lblCurrentlyLoggedUser.Size = new Size(125, 28);
            lblCurrentlyLoggedUser.TabIndex = 8;
            lblCurrentlyLoggedUser.Text = "CurrentUser";
            // 
            // btnComplaint
            // 
            btnComplaint.FlatAppearance.BorderSize = 0;
            btnComplaint.FlatStyle = FlatStyle.Flat;
            btnComplaint.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComplaint.ForeColor = Color.FromArgb(0, 126, 249);
            btnComplaint.Location = new Point(6, 447);
            btnComplaint.Margin = new Padding(4, 2, 4, 2);
            btnComplaint.Name = "btnComplaint";
            btnComplaint.Size = new Size(180, 39);
            btnComplaint.TabIndex = 7;
            btnComplaint.Text = "Make a Complaint";
            btnComplaint.UseVisualStyleBackColor = true;
            btnComplaint.Click += Complaint_Click;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.FromArgb(0, 126, 249);
            pnlButtons.Location = new Point(-7, 251);
            pnlButtons.Margin = new Padding(4, 2, 4, 2);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(10, 247);
            pnlButtons.TabIndex = 6;
            // 
            // aboutUs
            // 
            aboutUs.FlatAppearance.BorderSize = 0;
            aboutUs.FlatStyle = FlatStyle.Flat;
            aboutUs.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            aboutUs.ForeColor = Color.FromArgb(0, 126, 249);
            aboutUs.Location = new Point(0, 400);
            aboutUs.Margin = new Padding(4, 2, 4, 2);
            aboutUs.Name = "aboutUs";
            aboutUs.Size = new Size(183, 41);
            aboutUs.TabIndex = 5;
            aboutUs.Text = "About us";
            aboutUs.UseVisualStyleBackColor = true;
            aboutUs.Click += AboutUs_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(logo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 2, 4, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(186, 144);
            panel1.TabIndex = 0;
            // 
            // logo
            // 
            logo.Dock = DockStyle.Fill;
            logo.Image = Properties.Resources.logoHousemate;
            logo.Location = new Point(0, 0);
            logo.Margin = new Padding(4, 2, 4, 2);
            logo.Name = "logo";
            logo.Size = new Size(186, 144);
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
            Calendar.Location = new Point(4, 300);
            Calendar.Margin = new Padding(4, 2, 4, 2);
            Calendar.Name = "Calendar";
            Calendar.Size = new Size(180, 47);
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
            Rules.Location = new Point(4, 352);
            Rules.Margin = new Padding(4, 2, 4, 2);
            Rules.Name = "Rules";
            Rules.Size = new Size(180, 42);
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
            dashboardButton.Location = new Point(6, 248);
            dashboardButton.Margin = new Padding(4, 2, 4, 2);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(180, 47);
            dashboardButton.TabIndex = 1;
            dashboardButton.Text = "Dashboard";
            dashboardButton.UseVisualStyleBackColor = true;
            // 
            // pnlPeoplesChores
            // 
            pnlPeoplesChores.BackColor = Color.FromArgb(37, 42, 64);
            pnlPeoplesChores.Controls.Add(listViewPeoplesChores);
            pnlPeoplesChores.Controls.Add(pnlPeopleChoresTitle);
            pnlPeoplesChores.Location = new Point(192, 12);
            pnlPeoplesChores.Margin = new Padding(4, 2, 4, 2);
            pnlPeoplesChores.Name = "pnlPeoplesChores";
            pnlPeoplesChores.Size = new Size(748, 253);
            pnlPeoplesChores.TabIndex = 1;
            // 
            // listViewPeoplesChores
            // 
            listViewPeoplesChores.BackColor = Color.FromArgb(46, 51, 73);
            listViewPeoplesChores.Columns.AddRange(new ColumnHeader[] { personColumnListView, choresColumnListView });
            listViewPeoplesChores.Dock = DockStyle.Fill;
            listViewPeoplesChores.ForeColor = Color.White;
            listViewPeoplesChores.FullRowSelect = true;
            listViewPeoplesChores.GridLines = true;
            listViewPeoplesChores.Location = new Point(0, 35);
            listViewPeoplesChores.Margin = new Padding(2, 1, 2, 1);
            listViewPeoplesChores.Name = "listViewPeoplesChores";
            listViewPeoplesChores.Size = new Size(748, 218);
            listViewPeoplesChores.TabIndex = 1;
            listViewPeoplesChores.UseCompatibleStateImageBehavior = false;
            listViewPeoplesChores.View = View.Details;
            // 
            // personColumnListView
            // 
            personColumnListView.Text = "Person";
            personColumnListView.Width = 200;
            // 
            // choresColumnListView
            // 
            choresColumnListView.Text = "Chores for the day";
            choresColumnListView.Width = 1100;
            // 
            // pnlPeopleChoresTitle
            // 
            pnlPeopleChoresTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlPeopleChoresTitle.Controls.Add(lblPeoplesChores);
            pnlPeopleChoresTitle.Dock = DockStyle.Top;
            pnlPeopleChoresTitle.Location = new Point(0, 0);
            pnlPeopleChoresTitle.Margin = new Padding(4, 2, 4, 2);
            pnlPeopleChoresTitle.Name = "pnlPeopleChoresTitle";
            pnlPeopleChoresTitle.Size = new Size(748, 35);
            pnlPeopleChoresTitle.TabIndex = 0;
            // 
            // lblPeoplesChores
            // 
            lblPeoplesChores.AutoSize = true;
            lblPeoplesChores.Dock = DockStyle.Left;
            lblPeoplesChores.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeoplesChores.ForeColor = SystemColors.Window;
            lblPeoplesChores.Location = new Point(0, 0);
            lblPeoplesChores.Margin = new Padding(4, 0, 4, 0);
            lblPeoplesChores.Name = "lblPeoplesChores";
            lblPeoplesChores.Size = new Size(162, 31);
            lblPeoplesChores.TabIndex = 0;
            lblPeoplesChores.Text = "People chores";
            // 
            // pnpPersonalChores
            // 
            pnpPersonalChores.BackColor = Color.FromArgb(37, 42, 64);
            pnpPersonalChores.Controls.Add(allDoneLabel);
            pnpPersonalChores.Controls.Add(checkedListBox1);
            pnpPersonalChores.Controls.Add(pnlPersonalChoresTitle);
            pnpPersonalChores.Controls.Add(panel4);
            pnpPersonalChores.Location = new Point(946, 12);
            pnpPersonalChores.Margin = new Padding(4, 2, 4, 2);
            pnpPersonalChores.Name = "pnpPersonalChores";
            pnpPersonalChores.Size = new Size(420, 253);
            pnpPersonalChores.TabIndex = 2;
            // 
            // allDoneLabel
            // 
            allDoneLabel.AutoSize = true;
            allDoneLabel.Font = new Font("Segoe UI", 11F);
            allDoneLabel.ForeColor = Color.White;
            allDoneLabel.Location = new Point(100, 131);
            allDoneLabel.Margin = new Padding(2, 0, 2, 0);
            allDoneLabel.Name = "allDoneLabel";
            allDoneLabel.Size = new Size(168, 25);
            allDoneLabel.TabIndex = 5;
            allDoneLabel.Text = "All done for today!";
            // 
            // checkedListBox1
            // 
            checkedListBox1.BackColor = Color.FromArgb(46, 51, 73);
            checkedListBox1.ForeColor = Color.White;
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(2, 40);
            checkedListBox1.Margin = new Padding(2, 1, 2, 1);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(419, 202);
            checkedListBox1.TabIndex = 4;
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
            // 
            // pnlPersonalChoresTitle
            // 
            pnlPersonalChoresTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlPersonalChoresTitle.Controls.Add(lblPersonalChores);
            pnlPersonalChoresTitle.Dock = DockStyle.Top;
            pnlPersonalChoresTitle.Location = new Point(0, 0);
            pnlPersonalChoresTitle.Margin = new Padding(4, 2, 4, 2);
            pnlPersonalChoresTitle.Name = "pnlPersonalChoresTitle";
            pnlPersonalChoresTitle.Size = new Size(420, 35);
            pnlPersonalChoresTitle.TabIndex = 3;
            // 
            // lblPersonalChores
            // 
            lblPersonalChores.AutoSize = true;
            lblPersonalChores.Dock = DockStyle.Left;
            lblPersonalChores.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonalChores.ForeColor = SystemColors.Window;
            lblPersonalChores.Location = new Point(0, 0);
            lblPersonalChores.Margin = new Padding(4, 0, 4, 0);
            lblPersonalChores.Name = "lblPersonalChores";
            lblPersonalChores.Size = new Size(184, 31);
            lblPersonalChores.TabIndex = 0;
            lblPersonalChores.Text = "Personal Chores";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(37, 42, 64);
            panel4.Location = new Point(388, 0);
            panel4.Margin = new Padding(4, 2, 4, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(382, 248);
            panel4.TabIndex = 2;
            // 
            // pnlAnnouncements
            // 
            pnlAnnouncements.BackColor = Color.FromArgb(37, 42, 64);
            pnlAnnouncements.Controls.Add(listViewAnnouncements);
            pnlAnnouncements.Controls.Add(pnlAnnouncementsTitle);
            pnlAnnouncements.Location = new Point(192, 299);
            pnlAnnouncements.Margin = new Padding(4, 2, 4, 2);
            pnlAnnouncements.Name = "pnlAnnouncements";
            pnlAnnouncements.Size = new Size(1174, 274);
            pnlAnnouncements.TabIndex = 3;
            // 
            // listViewAnnouncements
            // 
            listViewAnnouncements.BackColor = Color.FromArgb(46, 51, 73);
            listViewAnnouncements.Columns.AddRange(new ColumnHeader[] { statusAnnouncementListView, columnHeader1, announcementListView, columnHeader2 });
            listViewAnnouncements.Dock = DockStyle.Fill;
            listViewAnnouncements.ForeColor = Color.White;
            listViewAnnouncements.FullRowSelect = true;
            listViewAnnouncements.GridLines = true;
            listViewAnnouncements.Location = new Point(0, 34);
            listViewAnnouncements.Margin = new Padding(2, 1, 2, 1);
            listViewAnnouncements.Name = "listViewAnnouncements";
            listViewAnnouncements.Size = new Size(1174, 240);
            listViewAnnouncements.TabIndex = 1;
            listViewAnnouncements.UseCompatibleStateImageBehavior = false;
            listViewAnnouncements.View = View.Details;
            listViewAnnouncements.SelectedIndexChanged += listViewAnnouncements_SelectedIndexChanged;
            // 
            // statusAnnouncementListView
            // 
            statusAnnouncementListView.Text = "Status";
            statusAnnouncementListView.Width = 150;
            // 
            // columnHeader1
            // 
            columnHeader1.DisplayIndex = 2;
            columnHeader1.Text = "Announcement";
            columnHeader1.Width = 700;
            // 
            // announcementListView
            // 
            announcementListView.DisplayIndex = 1;
            announcementListView.Text = "Person";
            announcementListView.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Date";
            columnHeader2.Width = 170;
            // 
            // pnlAnnouncementsTitle
            // 
            pnlAnnouncementsTitle.BorderStyle = BorderStyle.FixedSingle;
            pnlAnnouncementsTitle.Controls.Add(lblAnnouncements);
            pnlAnnouncementsTitle.Dock = DockStyle.Top;
            pnlAnnouncementsTitle.Location = new Point(0, 0);
            pnlAnnouncementsTitle.Margin = new Padding(4, 2, 4, 2);
            pnlAnnouncementsTitle.Name = "pnlAnnouncementsTitle";
            pnlAnnouncementsTitle.Size = new Size(1174, 34);
            pnlAnnouncementsTitle.TabIndex = 0;
            // 
            // lblAnnouncements
            // 
            lblAnnouncements.AutoSize = true;
            lblAnnouncements.Dock = DockStyle.Left;
            lblAnnouncements.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnnouncements.ForeColor = SystemColors.Window;
            lblAnnouncements.Location = new Point(0, 0);
            lblAnnouncements.Margin = new Padding(4, 0, 4, 0);
            lblAnnouncements.Name = "lblAnnouncements";
            lblAnnouncements.Size = new Size(189, 31);
            lblAnnouncements.TabIndex = 0;
            lblAnnouncements.Text = "Announcements";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1382, 573);
            Controls.Add(pnlAnnouncements);
            Controls.Add(pnpPersonalChores);
            Controls.Add(pnlPeoplesChores);
            Controls.Add(navbar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 2, 4, 2);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            navbar.ResumeLayout(false);
            navbar.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            pnlPeoplesChores.ResumeLayout(false);
            pnlPeopleChoresTitle.ResumeLayout(false);
            pnlPeopleChoresTitle.PerformLayout();
            pnpPersonalChores.ResumeLayout(false);
            pnpPersonalChores.PerformLayout();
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
        private Button btnComplaint;
        private Label lblCurrentlyLoggedUser;
        private CheckedListBox checkedListBox1;
        private ListView listViewPeoplesChores;
        private ListView listViewAnnouncements;
        private ColumnHeader personColumnListView;
        private ColumnHeader statusAnnouncementListView;
        private ColumnHeader choresColumnListView;
        private ColumnHeader announcementListView;
        private Label allDoneLabel;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
    }
}
