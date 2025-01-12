using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement
{
    public class Announcement
    {
        public AnnouncementTypes AnnouncementType { get; set; }
        public string AnnouncementDescription { get; set; }
        public DateTime AnnouncementDate { get; set; }
        public User AssignedUser { get; set; }

        public Announcement(AnnouncementTypes announcementType, string announcementDescription, DateTime date, User user)
        {
            AnnouncementType = announcementType;
            AnnouncementDescription = announcementDescription;
            AnnouncementDate = date;
            AssignedUser = user;
        }

        public string GetInfo()
        {
            return AnnouncementDescription;
        }
    }
}
