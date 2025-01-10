namespace HouseChoresManagement
{
    public partial class RulesPage : Form
    {
        private RulesManager rulesManager = new RulesManager();
        private Dashboard dashboardMagic;

        public RulesPage(Dashboard dashboard)
        {
            InitializeComponent();
            DisplayRules();
            dashboardMagic = dashboard;
        }

        private void DisplayRules()
        {
            lbRule1.Text = "";
            foreach (KeyValuePair<int, string> pair in rulesManager.GetStoredRules())
            {
                lbRule1.Text += $"{pair.Key}: {pair.Value}\n";
            }
        }

        private void btAddRules_Click(object sender, EventArgs e)
        {
            RulesModifyPage rulesModifyPage = new RulesModifyPage(rulesManager);
            if (rulesModifyPage.ShowDialog() == DialogResult.OK)
            {
                DisplayRules();
            }
        }

        private void btReturnToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
            dashboardMagic.Show();
        }
    }
}
