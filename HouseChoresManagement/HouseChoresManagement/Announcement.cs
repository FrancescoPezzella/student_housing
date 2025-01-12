using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement
{
    public class Announcement
    {
        public int AnnouncementId { get; set; }
        public int Type {  get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public int UserId { get; set; }

        public Announcement() { }

        public Announcement(int type, string description, DateTime date, int userId)
        {
            this.AnnouncementId = 0;
            this.Type = type;
            this.Description = description;
            this.Date = date;
            this.UserId = userId;
        }

        public Announcement(int announcementId, int type, string description, DateTime date, int userId)
        {
            this.AnnouncementId = announcementId;
            this.Type = type;
            this.Description = description;
            this.Date = date;
            this.UserId = userId;
        }
    }
}
