using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class RegisterForm : Form
    {

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (tbFirstNameRegister.Text != null && tbLastNameResigter.Text != null && tbUsernameRegister.Text != null && tbEmailRegister.Text != null && tbPasswordRegister.Text != null && pickDateOfBirthRegister.Text != null)
            {
                if (!tbEmailRegister.Text.Contains("@"))
                {
                    MessageBox.Show("Please input a valid email");
                    return;
                }

                User user = new User(tbFirstNameRegister.Text, tbLastNameResigter.Text, tbUsernameRegister.Text, tbEmailRegister.Text, BCrypt.Net.BCrypt.HashPassword(tbPasswordRegister.Text), (DateTime)pickDateOfBirthRegister.Value);

                string messageToDisplay = UserService.SaveUser(user);

                MessageBox.Show(messageToDisplay);

                if (messageToDisplay.Contains("successfull"))
                {
                    LogInForm logInForm = new LogInForm();
                    logInForm.ShowDialog();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Please fill in all your data");
            }
        }

        private void tbEmailRegister_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '@' && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != '-' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }

        }
    }
}
