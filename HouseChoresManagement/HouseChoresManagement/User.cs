using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement
{
    public class User
    {
        string firstName;
        string lastName;
        string username;
        string email;
        string password;
        string dateOfBirth;

        public User(string firstName, string lastName, string username, string email, string password, string dateOfBirth)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.username = username;
            this.email = email;
            this.password = password;
            this.dateOfBirth = dateOfBirth;
        }
    }
}
