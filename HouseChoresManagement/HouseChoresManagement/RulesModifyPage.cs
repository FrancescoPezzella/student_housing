using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HouseChoresManagement
{
    public partial class RulesModifyPage : Form
    {

        private RulesManager rulesManager;

        public RulesModifyPage(RulesManager rulesManager)
        {
            InitializeComponent();

            this.rulesManager = rulesManager;
            tbWriteRule.Visible = false;
            nudRuleNum.Visible = false;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string text = tbWriteRule.Text;
            int num = (int)nudRuleNum.Value;

            if (rbAdd.Checked)
            {
                rulesManager.AddRule(text);
            }
            else if (rbEdit.Checked)
            {
                rulesManager.EditRule(num, text);
            }
            else if (rbDelete.Checked)
            {
                rulesManager.DeleteRule(num);
            }

            MessageBox.Show("Changes saved!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void rbAdd_CheckedChanged(object sender, EventArgs e)
        {
            tbWriteRule.Visible = true;
            nudRuleNum.Visible = false;
        }

        private void rbEdit_CheckedChanged(object sender, EventArgs e)
        {
            tbWriteRule.Visible = true;
            nudRuleNum.Visible = true;
        }

        private void rbDelete_CheckedChanged(object sender, EventArgs e)
        {
            tbWriteRule.Visible = false;
            nudRuleNum.Visible = true;
        }
    }
}


