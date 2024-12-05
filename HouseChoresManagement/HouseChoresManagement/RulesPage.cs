namespace HouseChoresManagement
{
    public partial class RulesPage : Form
    {
        private RulesManager rulesManager = new RulesManager();

        public RulesPage()
        {
            InitializeComponent();
            DisplayRules();
        }


        private void DisplayRules()
        {
            lbRule1.Text = "";
            foreach (KeyValuePair<int, string> pair in rulesManager.GetStoredRules())
            {
                lbRule1.Text += $"{pair.Key}: {pair.Value}\n";
            }
        }


        private void btReturnToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard dashBoard = new Dashboard();
            dashBoard.Show();
        }


        private void btAddRules_Click(object sender, EventArgs e)
        {
            RulesModifyPage rulesModifyPage = new RulesModifyPage(rulesManager);
            if (rulesModifyPage.ShowDialog() == DialogResult.OK)
            {
                DisplayRules();
            }

        }
    }
}
