namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        private void Rules_Click(object sender, EventArgs e)
        {
            RulesPage rulesPage = new RulesPage();
            this.Hide();
            rulesPage.ShowDialog();
        }
        private void aboutUs_Click(object sender, EventArgs e)
        {
            AboutUs aboutUsPage = new AboutUs();
            this.Hide();
            aboutUsPage.ShowDialog();
        }
        private void Calendar_Click(object sender, EventArgs e)
        {
            CalendarForm calendarPage = new CalendarForm();
            this.Hide();
            calendarPage.ShowDialog();

        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}

