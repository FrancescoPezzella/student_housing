using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HouseChoresManagement
{
    [Serializable]
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string DateOfBirth { get; set; }

        public User(string firstName, string lastName, string username, string email, string password, string dateOfBirth)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Username = username;
            this.Email = email;
            this.Password = password;
            this.DateOfBirth = dateOfBirth;
        }

        public User(int userId, string firstName, string lastName, string username, string email, string password, string dateOfBirth)
        {
            this.UserId = userId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Username = username;
            this.Email = email;
            this.Password = password;
            this.DateOfBirth = dateOfBirth;
        }

        public User() { }
    }
}
