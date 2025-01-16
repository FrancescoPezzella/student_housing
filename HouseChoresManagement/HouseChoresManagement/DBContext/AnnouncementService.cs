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

        public static void SaveAnnouncement(Announcement announcement)
        {
            GetAnnouncements();

            announcements.Add(announcement);

            string sql = "INSERT INTO Announcement ([Type], [Description], [Date], UserId) VALUES (@type, @description, @date, @userId)";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@type", announcement.Type);
            cmd.Parameters.AddWithValue("@description", announcement.Description);
            cmd.Parameters.AddWithValue("@date", announcement.Date);
            cmd.Parameters.AddWithValue("@userId", announcement.UserId);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public static List<string> GetAnnouncements()
        {
            announcements.Clear();
            List<string> announcementOwners = new();

            string sql = "SELECT AnnouncementId, [Type], [Description], [Date], Announcement.UserId, Username FROM Announcement INNER JOIN [User] ON Announcement.UserId = [User].UserId ORDER BY CASE WHEN [Type] = 4 THEN 0 ELSE 1 END, [Type] ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (int.TryParse(reader["AnnouncementId"].ToString(), out int announcementId) && int.TryParse(reader["Type"].ToString(), out int type) && int.TryParse(reader["UserId"].ToString(), out int userId))
                {
                    announcements.Add(new Announcement(announcementId, type, reader["Description"].ToString(), reader["Date"].ToString(), userId));
                    announcementOwners.Add(reader["Username"].ToString());
                }
            }

            conn.Close();

            return announcementOwners;
        }

        public static void DeleteAnnouncement(int announcementId)
        {
            string sql = "DELETE FROM Announcement WHERE AnnouncementId = @announcementId;";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@announcementId", announcementId);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public static List<Announcement> GetPersonalResponsibilities(int UserId, string date)
        {
            List<Announcement> personalResponsibilities = new();

            string sql = "SELECT AnnouncementId, [Type], [Description], [Date], UserId FROM Announcement WHERE UserId = @userId AND [Date] = @date AND ([Type] = 0 OR [Type] = 3) AND IsCompleted = 0";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@userId", UserId);
            cmd.Parameters.AddWithValue("@date", date);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (int.TryParse(reader["AnnouncementId"].ToString(), out int announcementId) && int.TryParse(reader["Type"].ToString(), out int type) && int.TryParse(reader["UserId"].ToString(), out int userId))
                {
                    personalResponsibilities.Add(new Announcement(announcementId, type, reader["Description"].ToString(), reader["Date"].ToString(), userId));
                }
            }
            conn.Close();

            return personalResponsibilities;
        }

        public static (List<Announcement>, List<string>) GetResponsibilities(int UserId, string date)
        {
            List<Announcement> responsibilities = new();
            List<string> ownersOfResponsibilities = new();

            string sql = "SELECT AnnouncementId, [Type], [Description], [Date], Announcement.UserId, Username FROM Announcement INNER JOIN [User] ON Announcement.UserId = [User].UserId WHERE Announcement.UserId != @userId AND [Date] = @date AND ([Type] = 0 OR [Type] = 3) AND IsCompleted = 0";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@userId", UserId);
            cmd.Parameters.AddWithValue("@date", date);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (int.TryParse(reader["AnnouncementId"].ToString(), out int announcementId) && int.TryParse(reader["Type"].ToString(), out int type) && int.TryParse(reader["UserId"].ToString(), out int userId))
                {
                    responsibilities.Add(new Announcement(announcementId, type, reader["Description"].ToString(), reader["Date"].ToString(), userId));
                    ownersOfResponsibilities.Add(reader["Username"].ToString());
                }
            }
            conn.Close();

            return (responsibilities, ownersOfResponsibilities);
        }

        public static void CompleteResponsibility(int announcementId)
        {
            string sql = "UPDATE Announcement SET IsCompleted = 1 WHERE AnnouncementId = @announcementId;";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@announcementId", announcementId);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
