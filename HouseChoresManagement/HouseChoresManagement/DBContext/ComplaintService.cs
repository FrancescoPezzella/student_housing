using HouseChoresManagement.Complaints;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement.DBContext
{
    public static class ComplaintService
    {
        public static List<Complaint> complaints { get; set; } = new();

        private static SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi549842_housing;User Id=dbi549842_housing;Password=;TrustServerCertificate=True;");

        public static void SaveComplaint(Complaint complaint)
        {
            GetComplaints();

            complaints.Add(complaint);

            string sql = "INSERT INTO Complaint (Complaint, AccusedName, UserId) VALUES (@complaint, @accusedName, NULLIF(@userId, 0))";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@complaint", complaint.Description);
            cmd.Parameters.AddWithValue("@accusedName", complaint.ComplainerName);
            cmd.Parameters.AddWithValue("@userId", complaint.UserId);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();
        }

        public static void GetComplaints()
        {
            complaints.Clear();

            string sql = "SELECT ComplaintId, Complaint, AccusedName, ISNULL(Username, 'Anonymous') AS Username, ISNULL(Complaint.UserId, 0) AS UserId FROM Complaint LEFT JOIN [User] ON Complaint.UserId = [User].UserId;";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (int.TryParse(reader["ComplaintId"].ToString(), out int complaintId) && int.TryParse(reader["Type"].ToString(), out int type) && int.TryParse(reader["UserId"].ToString(), out int userId))
                {
                    complaints.Add(new Complaint(complaintId, reader["Username"].ToString(), reader["AccusedName"].ToString(), reader["Complaint"].ToString(), userId));
                }
            }

            conn.Close();
        }

    }
}
