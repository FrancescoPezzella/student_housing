using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HouseChoresManagement
{
    [Serializable]
    public static class DBContext
    {
        public static List<User> users = new();
        public static FileStream fileStream = null;
        public static string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");


        public static string SaveUser(User user)
        {
            try
            {
                List<User> existingUsers = GetUsers();

                if (existingUsers != null)
                {
                    users = existingUsers;
                }

                foreach (User existingUser in users)
                {
                    if (existingUser.Username == user.Username && existingUser.Email == user.Email)
                    {
                        return "User with this username and/or email already exists";
                    }
                }

                users.Add(user);
               
                using FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                using StreamWriter writer = new StreamWriter(fileStream);
                string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { IncludeFields = true, WriteIndented = true });
                writer.Write(json);

                return "Account created successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving user: {ex.Message}");
                return "";
            }
        }

        public static List<User> GetUsers()
        {
            try
            {
                using FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                using StreamReader reader = new StreamReader(fileStream);

                string json = reader.ReadToEnd();

                List<User> existingUsers = JsonSerializer.Deserialize<List<User>>(json , new JsonSerializerOptions { IncludeFields = true });

                return existingUsers ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting users: {ex.Message}");
                return new();
            }
        }

        public static (User, string) UserLogIn(string usernameOrEmail, string password)
        {
            try
            {
                using FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                using StreamReader reader = new StreamReader(fileStream);

                string json = reader.ReadToEnd();

                List<User> existingUsers = JsonSerializer.Deserialize<List<User>>(json, new JsonSerializerOptions { IncludeFields = true });

                foreach (User existingUser in existingUsers)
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting users: {ex.Message}");
                return new();
            }
        }
    }
}

