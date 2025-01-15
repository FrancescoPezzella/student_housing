using HouseChoresManagement.DBContext;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        //private AnnouncementsManager annsManager = AnnouncementsManager.Instance;
        private DateTime date = DateTime.Now.Date;
        private string formattedDate;//check if this has a value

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
            this.Hide();
            CalendarForm calendarPage = new CalendarForm();
            calendarPage.ShowDialog();
        }

        private void Rules_Click(object sender, EventArgs e)
        {
            this.Hide();
            RulesPage rulesPage = new RulesPage();
            rulesPage.ShowDialog();
        }

        private void aboutUs_Click(object sender, EventArgs e)
        {
            this.Hide();
            AboutUs aboutUsPage = new AboutUs();
            aboutUsPage.ShowDialog();
        }

        private void btnComplaint_Click(object sender, EventArgs e)
        {
            this.Hide();
            ComplaintForm complaintForm = new ComplaintForm();
            complaintForm.ShowDialog();
        }

        public void UpdateChoresUI()
        {
            listViewAnnouncements.Items.Clear();
            listViewPeoplesChores.Items.Clear();
            checkedListBox1.Items.Clear();

            // people's chores
            listViewPeoplesChores.Visible = true;
            label1.Visible = false;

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
                label1.Visible = true;
            }

            // personal chores
            //List<AnnouncementTypes> personalResponsibilities = new List<AnnouncementTypes> { AnnouncementTypes.Responsibility, AnnouncementTypes.Groceries };
           
            List<Announcement> personalResponsibilities = AnnouncementService.GetPersonalResponsibilities(GlobalUser.CurrentUser.UserId, formattedDate);
            
            foreach (Announcement announcement in personalResponsibilities)
            {
                checkedListBox1.Items.Add($"{announcement.Description} {announcement.AnnouncementId}");
            }

            // other announcements
            AnnouncementService.GetAnnouncements();
            List<Announcement> sortedAnnouncements = AnnouncementService.announcements.OrderByDescending(announcement => announcement.Type == 4).ToList();


            foreach (Announcement announcement in sortedAnnouncements)
            {
                if (announcement.Type != 0 && announcement.Type != 3)
                {
                    if (Enum.TryParse(announcement.Type.ToString(), out AnnouncementTypes type))
                    {
                        ListViewItem row = new ListViewItem($"{type}");
                        row.SubItems.Add($"{announcement.Description}");
                        row.SubItems.Add($"{announcement.Date}");

                        listViewAnnouncements.Items.Add(row);
                    }
                }
            }
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            List<int> completedResponibilitiesIds = new();

            int totalItems = checkedListBox1.Items.Count;
            int checkedCount = checkedListBox1.CheckedItems.Count + (e.NewValue == CheckState.Checked ? 1 : -1);

            if (checkedCount == totalItems)
            {
                label1.Visible = true;
                checkedListBox1.Visible = false;

                foreach (object item in checkedListBox1.Items)
                {
                    string announcementId = item.ToString()[(item.ToString().LastIndexOf(' ') + 1)..];
                    if (int.TryParse(announcementId, out int id))
                    {
                        completedResponibilitiesIds.Add(id);
                        AnnouncementService.CompleteResponsibility(id);
                    }
                }
            }
        }
    }
}       
        
        