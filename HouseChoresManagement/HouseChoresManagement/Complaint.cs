using System.Runtime.Serialization;

namespace HouseChoresManagement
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
        
        public Complaint (string complainerName, string accusedName, string description)
        {
            this.ComplainerName = complainerName;
            this.AccusedName = accusedName;
            this.Description = description;
        }
        public Complaint(string accusedName, string description)
        {
            this.ComplainerName = "Anonymous";
            this.AccusedName = accusedName;
            this.Description = description;
        }

        public string GetInfo()
        {
            return $"Complaint by {ComplainerName} against {AccusedName}. The issue: {Description}";
        }
    }
}
