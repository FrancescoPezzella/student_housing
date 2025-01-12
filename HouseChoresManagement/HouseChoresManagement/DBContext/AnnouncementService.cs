using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement.DBContext
{
    public static class AnnouncementService
    {
        public static List<Announcement> announcements { get; set; } = new();

        private static SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi549842_housing;User Id=dbi549842_housing;Password=;TrustServerCertificate=True;");

        public static string SaveAnnouncement(Announcement announcement)
        {
            GetAnnouncements();

            if (announcements.Contains(announcement))
            {
                return "This announcement already exists";
            }

            announcements.Add(announcement);

            string sql = "INSERT INTO Announcement ([Type], [Description], [Date], UserId) VALUES (@type, @description, @date, @userId)";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@type", announcement.Type);
            cmd.Parameters.AddWithValue("@description", announcement.Description);
            cmd.Parameters.AddWithValue("@date", announcement.Date);
            cmd.Parameters.AddWithValue("@userId", announcement.UserId);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return "Account created successfully";
        }

        public static void GetAnnouncements()
        {
            announcements.Clear();

            string sql = "SELECT AnnouncementId, [Type], [Description], [Date], UserId FROM Announcement";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (int.TryParse(reader["AnnouncementId"].ToString(), out int announcementId) && int.TryParse(reader["Type"].ToString(), out int type) && DateTime.TryParse(reader["Date"].ToString(), out DateTime date) && int.TryParse(reader["UserId"].ToString(), out int userId))
                {
                    announcements.Add(new Announcement(announcementId, type, reader["Description"].ToString(), date, userId));
                }
            }

            conn.Close();
        }
    }
}
