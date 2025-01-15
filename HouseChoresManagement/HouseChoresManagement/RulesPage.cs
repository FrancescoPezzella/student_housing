using System.Windows.Forms;

namespace HouseChoresManagement
{
    public partial class RulesPage : Form
    {
        private RulesManager rulesManager = new RulesManager();
        private Dashboard dashboardMagic;
        private int ruleId = 0;

        public RulesPage(Dashboard dashboard)
        {
            InitializeComponent();
            UpdateRules();
            dashboardMagic = dashboard;

            rtbNewRule.Visible = false;
            lblNewRule.Visible = false;
            btnConfirmRule.Visible = false;
        }

        private void UpdateRules()
        {
            listBox1.Items.Clear();

            foreach (string rule in rulesManager.GetRulesFromCSV())
            {
                ruleId++;
                listBox1.Items.Add($"Rule {ruleId} : {rule}");
            }
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 0)
            {
                string selectedItem = listBox1.SelectedItem.ToString();

                DialogResult result = MessageBox.Show(
                    $"Do you want to delete this rule?\n\n {selectedItem}",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    int selectedIndex = listBox1.SelectedIndex;
                    rulesManager.DeleteRule(selectedIndex);

                    ruleId = 0;
                    UpdateRules();
                    MessageBox.Show("Item deleted successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnAddRule_Click(object sender, EventArgs e)
        {
            btnNewRule.Visible = false;
            rtbNewRule.Visible = true;
            lblNewRule.Visible = true;
            btnConfirmRule.Visible = true;
        }

        private void btnConfirmRule_Click(object sender, EventArgs e)
        {
            if (rtbNewRule.Text != "") 
            {
                string rule = rtbNewRule.Text;

                rulesManager.AddRule(rule);
                ruleId = 0;
                UpdateRules();

                rtbNewRule.Clear();
                btnNewRule.Visible = true;
                rtbNewRule.Visible = false;
                lblNewRule.Visible = false;
                btnConfirmRule.Visible = false;
            }
            else
            {
                MessageBox.Show("Enter the rule first.");
            }
            
        }

        private void RulesPage_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
            /*this.Close();
            dashboardMagic.Show();*/
        }
    }
}
