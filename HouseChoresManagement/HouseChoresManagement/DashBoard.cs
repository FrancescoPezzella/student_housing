namespace HouseChoresManagement
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        private void Calendar_Click(object sender, EventArgs e)
        {
            //this.Hide();
            CalendarForm calendarPage = new CalendarForm();
            calendarPage.ShowDialog();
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
        private void btnComplaint_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            CalendarForm calendarPage = new CalendarForm();
            this.Hide();
            calendarPage.ShowDialog();

        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

=======
            //this.Hide();
            ComplaintForm complaintForm = new ComplaintForm();
            complaintForm.ShowDialog();
>>>>>>> francesco
        }
    }
}

