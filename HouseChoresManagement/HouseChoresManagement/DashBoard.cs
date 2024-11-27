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
            this.Close();

            Rules rulesPage = new Rules();
            rulesPage.Show();
        }

        private void aboutUs_Click(object sender, EventArgs e)
        {
            AboutUs aboutUsPage = new AboutUs();
            aboutUsPage.Show();
        }
    }
}

