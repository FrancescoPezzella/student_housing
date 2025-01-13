namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        //private AnnouncementsManager annsManager = AnnouncementsManager.Instance;

        public Dashboard()
        {
            InitializeComponent();
            UpdateChoresUI();

            lblCurrentlyLoggedUser.Text = GlobalUser.CurrentUser.Username;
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

            /*foreach (Announcement ann in annsManager.GetAnns(DateTime.Now.Date, AnnouncementTypes.Responsibility))
            {
                if (ann.AssignedUser != GlobalUser.CurrentUser)
                {
                    ListViewItem row = new ListViewItem($"{ann.AssignedUser.Username}");
                    row.SubItems.Add($"{ann.AnnouncementDescription}");

                    listViewPeoplesChores.Items.Add(row);
                }
            }
            if (listViewPeoplesChores.Items.Count == 0)
            { 
                listViewPeoplesChores.Visible = false;
                label1.Visible = true;
            }

            // personal chores
            List<AnnouncementTypes> personalResponsibilities = new List<AnnouncementTypes> { AnnouncementTypes.Responsibility, AnnouncementTypes.Groceries };
            
            foreach (Announcement ann in annsManager.GetAnns(DateTime.Now.Date, personalResponsibilities))
            {
                if (ann.AssignedUser == GlobalUser.CurrentUser && !annsManager.CompletedPersonalChores.Contains(ann))
                {
                    checkedListBox1.Items.Add(ann.AnnouncementDescription);
                }
            }

            // other announcements
            List<AnnouncementTypes> otherAnns = new List<AnnouncementTypes> { AnnouncementTypes.Emergency, AnnouncementTypes.Announcement, AnnouncementTypes.Event };
            
            foreach (Announcement ann in annsManager.GetAnns(DateTime.Now.Date, otherAnns))
            {
                ListViewItem row = new ListViewItem($"{ann.GetType().ToString()}");
                row.SubItems.Add($"{ann.AnnouncementDescription}");

                listViewAnnouncements.Items.Add(row);
            }*/
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            /*if (e.NewValue == CheckState.Checked)
            {
                if (checkedListBox1.CheckedItems.Count + 1 == checkedListBox1.Items.Count)
                {
                    List<AnnouncementTypes> personalResponsibilities = new List<AnnouncementTypes> { AnnouncementTypes.Responsibility, AnnouncementTypes.Groceries };
                    foreach (Announcement ann in annsManager.GetAnns(DateTime.Now.Date, personalResponsibilities))
                    {
                        if (ann.AssignedUser == GlobalUser.CurrentUser && ann.AnnouncementDate == DateTime.Now.Date)
                        {
                            annsManager.CompletedPersonalChores.Add(ann);
                        }
                    }

                    label1.Visible = true;
                    checkedListBox1.Visible = false;
                }
            }*/
        }
    }
}       
        
        