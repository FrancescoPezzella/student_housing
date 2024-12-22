namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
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
    }
}

