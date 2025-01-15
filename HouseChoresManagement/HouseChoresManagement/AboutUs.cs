
namespace HouseChoresManagement
{
    public partial class AboutUs : Form
    {
        private Dashboard dashboardMagic;

        public AboutUs(Dashboard dashboard)
        {
            InitializeComponent();
            dashboardMagic = dashboard;
        }

        private void btReturnToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
            dashboardMagic.Show();
        }

        private void btComplain_Click(object sender, EventArgs e)
        {
            var originalColor = this.BackColor;

            this.BackColor = Color.FromArgb(255, 0, 0);

            MessageBox.Show("YOU MAY NOT COMPLAIN ABOUT US!");

            this.BackColor = Color.FromArgb(46, 51, 73);
        }

        private void AboutUs_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }
    }
}
