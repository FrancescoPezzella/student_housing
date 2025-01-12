using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class AnnouncementForm : Form
    {
        private DateTime selectedDate;
        private string formattedDate;
        GroupBox NewAnnouncementBox = new GroupBox();
        ComboBox cbbAnnouncements = new ComboBox();
        Button confirmButton = new Button();
        Label annLabel = new Label();
        RichTextBox textBox = new RichTextBox();
        public AnnouncementForm(DateTime date)
        {
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.FormClosing += CalendarForm_FormClosing;
            formattedDate = GetDateWithSuffix(date);
            InitializeComponent();

            NewAnnouncementBox.Size = new Size(500, 300);
            NewAnnouncementBox.Location = new Point(10, 20);
            NewAnnouncementBox.Text = $"New announcement - {formattedDate}";
            NewAnnouncementBox.Font = new Font("Times New Roman", 12);
            NewAnnouncementBox.ForeColor = Color.FromArgb(255, 255, 255);
            this.Controls.Add(NewAnnouncementBox);
        }
        private void CalendarForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            CalendarForm calendar = new CalendarForm();
            this.Hide();
            this.ShowInTaskbar = false;
            calendar.ShowDialog();
        }
        private string GetDateWithSuffix(DateTime date)
        {
            int day = date.Day;
            string suffix;
            if (day % 100 >= 11 && day % 100 <= 13)
            {
                suffix = "th";
            }
            else
            {
                switch (day % 10)
                {
                    case 1: suffix = "st"; break;
                    case 2: suffix = "nd"; break;
                    case 3: suffix = "rd"; break;
                    default: suffix = "th"; break;
                }
            }
            return $"{date:MMMM d}{suffix}, {date:yyyy}";
        }

        private void AnnouncementForm_Load(object sender, EventArgs e)
        {
            cbbAnnouncements.Width = 200;
            cbbAnnouncements.Font = new Font("Times New Roman", 10);
            cbbAnnouncements.Location = new Point(120, 30);
            cbbAnnouncements.SelectedIndexChanged += cbbAnnouncements_SelectedIndexChanged;
            List<string> announcements = new List<string> { "Choose Type" };
            announcements.AddRange(Enum.GetNames(typeof(AnnouncementTypes)));
            cbbAnnouncements.DataSource = announcements;

            annLabel.Text = "Select Type:";
            annLabel.Location = new Point(10, 30);
            annLabel.Font = new Font("Times New Roman", 10);
            annLabel.ForeColor = Color.FromArgb(255, 255, 255);
            annLabel.AutoSize = true;

            Label description = new Label();
            description.Text = "Provide description:";
            description.Location = new System.Drawing.Point(10, 70);
            description.Font = new Font("Times New Roman", 10);
            description.ForeColor = Color.FromArgb(255, 255, 255);
            description.AutoSize = true;

            confirmButton.Text = "Confirm announcement";
            confirmButton.Size = new Size(200, 30);
            confirmButton.Location = new Point(10, 180);
            confirmButton.Font = new Font("Times New Roman", 10);
            confirmButton.ForeColor = Color.FromArgb(255, 255, 255);
            confirmButton.Click += confirmButton_Click;

            textBox.Location = new Point(10, 100);
            textBox.Height = 60;
            textBox.Width = 180;
            textBox.Font = new Font("Times New Roman", 10);
            textBox.ForeColor = Color.FromArgb(0, 0, 0);

            NewAnnouncementBox.Controls.Add(confirmButton);
            NewAnnouncementBox.Controls.Add(description);
            NewAnnouncementBox.Controls.Add(textBox);
            NewAnnouncementBox.Controls.Add(annLabel);
            NewAnnouncementBox.Controls.Add(cbbAnnouncements);
        }
        private void confirmButton_Click(object sender, EventArgs e)
        {
            string selectedItem = cbbAnnouncements.SelectedItem.ToString();
            if (selectedItem == "Choose Type")
            {
                MessageBox.Show($"Please select a valid announcement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox.Text == "")
            {
                MessageBox.Show($"Please provide a short description.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Announcement created successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Announcement annnouncement = new Announcement(cbbAnnouncements.SelectedIndex - 1, textBox.Text, formattedDate, GlobalUser.CurrentUser.UserId);

                AnnouncementService.SaveAnnouncement(annnouncement);

                Dashboard dashboard = new Dashboard();
                this.Hide();
                this.ShowInTaskbar = false;
                dashboard.ShowDialog();
            }
        }
        private void cbbAnnouncements_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            string selectedItem = comboBox.SelectedItem.ToString();
            if (selectedItem == "Event")
            {
                DialogResult result = MessageBox.Show(
                    $"You must also create a poll for the event. Proceed?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (result == DialogResult.No)
                {
                    cbbAnnouncements.Text = "Choose Type";
                    textBox.Text = "";
                }
                else
                {
                    MessageBox.Show($"A poll will be created with the description you provided.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (selectedItem == "Groceries")
            {
                DialogResult result = MessageBox.Show(
                    $"You must specify in the description what you will buy. Proceed?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (result == DialogResult.No)
                {
                    cbbAnnouncements.Text = "Choose Type";
                    textBox.Text = "";
                }
            }
            else if (selectedItem == "Emergency")
            {
                DialogResult result = MessageBox.Show(
                    $"You selected 'Emergency'. It will go to the top of 'Announcements' on the Dashboard. Proceed?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (result == DialogResult.No)
                {
                    cbbAnnouncements.Text = "Choose Type";
                    textBox.Text = "";
                }
            }
        }

    }
}
