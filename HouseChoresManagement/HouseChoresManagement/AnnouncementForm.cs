using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class AnnouncementForm : Form
    {
        private DateTime selectedDate;
        private string formattedDate;
        //private AnnouncementsManager announcementsManager = AnnouncementsManager.Instance;

        public AnnouncementForm(DateTime date)
        {
            //this.FormClosing += CalendarForm_FormClosing;
            this.selectedDate = date;
            formattedDate = GetDateWithSuffix(date);

            InitializeComponent();
        }

        //private void CalendarForm_FormClosing(object sender, FormClosingEventArgs e)
        //{
        //    e.Cancel = true;
        //    CalendarForm calendar = new CalendarForm();
        //
        //    this.Hide();
        //    //this.ShowInTaskbar = false;
        //
        //    calendar.ShowDialog();
        //}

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


        private void btCreateAnnouncement_Click(object sender, EventArgs e)
        {

            string selectedItem = cbbAnnouncementTypes.SelectedItem.ToString();
            if (selectedItem == "Choose Type")
            {
                MessageBox.Show($"Please select a valid announcement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (rtbDescription.Text == "")
            {
                MessageBox.Show($"Please provide a short description.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Announcement created successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Announcement annnouncement = new Announcement(cbbAnnouncementTypes.SelectedIndex, rtbDescription.Text, formattedDate, GlobalUser.CurrentUser.UserId);

                AnnouncementService.SaveAnnouncement(annnouncement);

                Dashboard dashboard = new Dashboard();
                this.Hide();
                this.ShowInTaskbar = false;
                dashboard.ShowDialog();
            }
        }

        private void cbbAnnouncementTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedItem = cbbAnnouncementTypes.SelectedItem.ToString();

            if (selectedItem == "Event")
            {
                DialogResult result = MessageBox.Show(
                    $"Make sure the event does not conflict with the house rules.",
                    "Friendly note",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation
                );
            }

            else if (selectedItem == "Groceries")
            {
                DialogResult result = MessageBox.Show(
                    $"You must specify in the description what you will buy",
                    "Friendly note",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
            }

            else if (selectedItem == "Responsibility")
            {
                DialogResult result = MessageBox.Show(
                    $"Self-assigned chores will appear on the dasboard",
                    "Friendly note",
                    MessageBoxButtons.OK
                );
            }

            else if (selectedItem == "Emergency")
            {
                DialogResult result = MessageBox.Show(
                    $"You selected 'Emergency'. It will go to the top of 'Announcements' on the Dashboard. Proceed?",
                    "Friendly note",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    cbbAnnouncementTypes.SelectedItem = "";
                }
            }
        }

        private void AnnouncementForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }
    }
}       
       