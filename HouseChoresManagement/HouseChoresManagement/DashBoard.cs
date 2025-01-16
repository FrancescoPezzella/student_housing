using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        //private AnnouncementsManager annsManager = AnnouncementsManager.Instance;
        private DateTime date = DateTime.Now.Date;
        private string formattedDate;
        private List<int> personalResponsibilityIds = new();

        public Dashboard()
        {
            InitializeComponent();
            formattedDate = GetDateWithSuffix(date);
            UpdateChoresUI();
            lblCurrentlyLoggedUser.Text = GlobalUser.CurrentUser.Username;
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

        private void Calendar_Click(object sender, EventArgs e)
        {
            OpenForm(new CalendarForm(this));
        }

        private void Rules_Click(object sender, EventArgs e)
        {
            OpenForm(new RulesPage(this));
        }

        private void AboutUs_Click(object sender, EventArgs e)
        {
            OpenForm(new AboutUs(this));
        }

        private void Complaint_Click(object sender, EventArgs e)
        {
            OpenForm(new ComplaintForm(this));
        }

        private void OpenForm(Form form)
        {
            this.Hide();
            form.Show();
        }

        public void UpdateChoresUI()
        {
            listViewAnnouncements.Items.Clear();
            listViewPeoplesChores.Items.Clear();
            checkedListBox1.Items.Clear();

            // people's chores
            listViewPeoplesChores.Visible = true;
            allDoneLabel.Visible = false;

            List<Announcement> responsibilities = new();
            List<string> ownersOfResponsibilities = new();
            (responsibilities, ownersOfResponsibilities) = AnnouncementService.GetResponsibilities(GlobalUser.CurrentUser.UserId, formattedDate);

            for (int i = 0; i < responsibilities.Count; i++)
            {
                ListViewItem row = new ListViewItem($"{ownersOfResponsibilities[i]}");
                row.SubItems.Add($"{responsibilities[i].Description}");


                listViewPeoplesChores.Items.Add(row);
            }

            if (listViewPeoplesChores.Items.Count == 0)
            {
                listViewPeoplesChores.Visible = false;
            }

            // personal chores
            //List<AnnouncementTypes> personalResponsibilities = new List<AnnouncementTypes> { AnnouncementTypes.Responsibility, AnnouncementTypes.Groceries };

            List<Announcement> personalResponsibilities = AnnouncementService.GetPersonalResponsibilities(GlobalUser.CurrentUser.UserId, formattedDate);

            foreach (Announcement announcement in personalResponsibilities)
            {
                checkedListBox1.Items.Add($"{announcement.Description}");
                personalResponsibilityIds.Add(announcement.AnnouncementId);
            }
            if (checkedListBox1.Items.Count == 0)
            {
                allDoneLabel.Visible = true;
            }

            // other announcements
            List<string> ownersOfAnnouncements = AnnouncementService.GetAnnouncements();
            //List<Announcement> sortedAnnouncements = AnnouncementService.announcements.OrderByDescending(announcement => announcement.Type == 4).ToList();


            for (int i = 0; i < AnnouncementService.announcements.Count; i++)
            {
                if (AnnouncementService.announcements[i].Type != 0 && AnnouncementService.announcements[i].Type != 3)
                {
                    if (Enum.TryParse(AnnouncementService.announcements[i].Type.ToString(), out AnnouncementTypes type))
                    {
                        ListViewItem row = new ListViewItem($"{type}");
                        row.SubItems.Add($"{AnnouncementService.announcements[i].Description}");
                        row.SubItems.Add($"{ownersOfAnnouncements[i]}");
                        row.SubItems.Add($"{AnnouncementService.announcements[i].Date}");

                        listViewAnnouncements.Items.Add(row);
                    }
                }
            }
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {

            int totalItems = checkedListBox1.Items.Count;
            int checkedCount = checkedListBox1.CheckedItems.Count + (e.NewValue == CheckState.Checked ? 1 : -1);

            if (checkedCount == totalItems)
            {

                checkedListBox1.Visible = false;

                for (int i = 0; i <= checkedListBox1.CheckedItems.Count; i++)
                {
                    AnnouncementService.CompleteResponsibility(personalResponsibilityIds[i]);
                }

                allDoneLabel.Visible = true;
            }
        }

        private void listViewAnnouncements_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

