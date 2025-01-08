using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HouseChoresManagement
{
    public static class DBContext
    {
        public static List<User> users { get; set; } = new();

        private static SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi549842_housing;User Id=dbi549842_housing;Password=;TrustServerCertificate=True;");

        public static string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");


        public static string SaveUser(User user)
        {
            GetUsers();

            if (users.Contains(user)) 
            { 
                return "User with this username and/or email already exists";
            }

            users.Add(user);

            string sql = "INSERT INTO [User] (FirstName, LastName, Username, Email, Password, DateOfBirth) VALUES (@firstName, @lastName, @username, @email, @password, @dateOfBirth)";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@firstName", user.FirstName);
            cmd.Parameters.AddWithValue("@lastName", user.LastName);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@dateOfBirth", user.DateOfBirth);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return "Account created successfully";
        }

                
        

        public static void GetUsers()
        {
            users.Clear();

            string sql = "SELECT FirstName, LastName, Username, Email, Password, DateOfBirth FROM [User]";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (DateTime.TryParse(reader["DateOfBirth"].ToString(), out DateTime dateOfBirth))
                {
                    users.Add(new User(reader["FirstName"].ToString(), reader["LastName"].ToString(), reader["Username"].ToString(), reader["Email"].ToString(), reader["Password"].ToString(), dateOfBirth));
                }
            }

            conn.Close();
        }

        public static (User, string) UserLogIn(string usernameOrEmail, string password)
        {

            GetUsers();

            foreach (User existingUser in users)
            {
                if ((usernameOrEmail == existingUser.Username || usernameOrEmail == existingUser.Email) && BCrypt.Net.BCrypt.Verify(password, existingUser.Password))
                {
                    return (existingUser, "");
                }
                else if ((usernameOrEmail == existingUser.Username || usernameOrEmail == existingUser.Email) && !BCrypt.Net.BCrypt.Verify(password, existingUser.Password))
                {
                    return (new(), "Incorrect password");
                }
            }

            return (new(), "Account with this username/email doesn't exist");
        }
    }
}

