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
            OpenForm(new RulesPage(this));
        }
        private void aboutUs_Click(object sender, EventArgs e)
        {
            OpenForm(new AboutUs(this));
        }
        private void btnComplaint_Click(object sender, EventArgs e)
        {
            OpenForm(new ComplaintForm(this));
        }

        private void OpenForm(Form form)
        {
            this.Hide();
            form.Show();
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {

        }
    }
}

