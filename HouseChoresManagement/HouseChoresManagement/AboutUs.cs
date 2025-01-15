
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
            var originalImage = this.BackgroundImage;

            this.BackgroundImage = null;

            btComplain.Visible = false;
            lbTitle.Visible = false;
            lbText.Visible = false;
            btReturnToDashboard.Visible = false;

            Label deathLabel = new Label();
            deathLabel.Text = "Death is imminent";
            deathLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            deathLabel.ForeColor = Color.White;
            deathLabel.AutoSize = true;
            deathLabel.TextAlign = ContentAlignment.MiddleCenter;
            deathLabel.BackColor = Color.Transparent;

            this.Controls.Add(deathLabel);

            deathLabel.Location = new Point(
            (this.ClientSize.Width - deathLabel.Width) / 2,
            (this.ClientSize.Height - deathLabel.Height) / 2);

            MessageBox.Show("YOU MAY NOT COMPLAIN ABOUT US!");

            this.Controls.Remove(deathLabel);
            btComplain.Visible = true;
            lbTitle.Visible = true;
            lbText.Visible = true;
            btReturnToDashboard.Visible = true;

            this.BackgroundImage = originalImage;
        }

        private void AboutUs_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }
    }
}
