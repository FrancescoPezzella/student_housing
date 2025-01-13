using HouseChoresManagement.DBContext;
using System.Runtime.Serialization;

namespace HouseChoresManagement.Complaints
{
    [DataContract]
    public class Complaint
    {
        public int ComplaintId { get; set; }
        public string ComplainerName { get; private set; }
        public string AccusedName { get; private set; }
        public string Description { get; private set; }
        public int UserId { get; set; }

        public Complaint(int complaintId ,string complainerName, string accusedName, string description,int userId)
        {
            ComplaintId = complaintId;
            ComplainerName = complainerName;
            AccusedName = accusedName;
            Description = description;
            UserId = userId;
        }

        public Complaint(string complainerName, string accusedName, string description, int userId)
        {
            ComplainerName = complainerName;
            AccusedName = accusedName;
            Description = description;
            UserId = userId;
        }
        public Complaint(string accusedName, string description)
        {
            ComplainerName = "Anonymous";
            AccusedName = accusedName;
            Description = description;
            UserId = 0;
        }

        public string GetInfo()
        {
            return $"Complaint by {ComplainerName} against {AccusedName}. The issue: {Description}";
        }
    }
}
