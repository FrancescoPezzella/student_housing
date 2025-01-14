
namespace HouseChoresManagement
{
    public partial class AboutUs : Form
    {

        public AboutUs()
        {
            InitializeComponent();
        }

        private void btReturnToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard dashBoard = new Dashboard();
            dashBoard.Show();
        }

        private void btComplain_Click(object sender, EventArgs e)
        {
            var originalColor = this.BackColor;

            this.BackColor = Color.FromArgb(255, 0, 0); 
    
            MessageBox.Show("YOU MAY NOT COMPLAIN ABOUT US!");

            this.BackColor = Color.FromArgb(46, 51, 73);
        }
    }
}
