using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class AnnouncementForm : Form
    {
        private DateTime selectedDate;
        private string formattedDate;
        private AnnouncementsManager announcementsManager = AnnouncementsManager.Instance;

        public AnnouncementForm(DateTime date)
        {
            //this.FormClosing += CalendarForm_FormClosing;
            this.selectedDate = date;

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
                
                if (Enum.TryParse(cbbAnnouncementTypes.SelectedItem.ToString(), out AnnouncementTypes type))
                {
                    string description = rtbDescription.Text;

                    Announcement announcement = new Announcement(type, description, selectedDate, GlobalUser.CurrentUser);
                    announcementsManager.AddAnnouncement(announcement);

                    MessageBox.Show($"Announcement created successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Dashboard dashboard = new Dashboard();

                    dashboard.UpdateChoresUI();
                    this.Hide();

                    this.ShowInTaskbar = false;
                    dashboard.ShowDialog();
                }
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
    }
}       
       