namespace HouseChoresManagement
{
    public partial class Rules : Form
    {
        public Rules()
        {
            InitializeComponent();
        }

        private void btReturnToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();

            Dashboard dashBoard = new Dashboard();
            dashBoard.Show();
        }

        private void btAddRules_Click(object sender, EventArgs e)
        {
            this.Close();

            RulesModify rulesModify = new RulesModify();
            rulesModify.Show();
        }
    }
}
