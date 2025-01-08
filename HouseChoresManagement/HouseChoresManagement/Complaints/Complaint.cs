using System.Runtime.Serialization;

namespace HouseChoresManagement.Complaints
{
    [DataContract]
    public class Complaint
    {
        [DataMember]
        public string ComplainerName { get; private set; }
        [DataMember]
        public string AccusedName { get; private set; }
        [DataMember]
        public string Description { get; private set; }

        public Complaint(string complainerName, string accusedName, string description)
        {
            ComplainerName = complainerName;
            AccusedName = accusedName;
            Description = description;
        }
        public Complaint(string accusedName, string description)
        {
            ComplainerName = "Anonymous";
            AccusedName = accusedName;
            Description = description;
        }
        /*
        public string GetInfo()
        {
            return $"Complaint by {ComplainerName} against {AccusedName}. The issue: {Description}";
        }
        */
    }
}
