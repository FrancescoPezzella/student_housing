using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HouseChoresManagement
{
    public class AnnouncementsManager
    {
        /*private static AnnouncementsManager _instance;
        private List<Announcement> allAnnouncements = new List<Announcement>();
        private List<User> allUsers = new List<User>();
        public List<Announcement> CompletedPersonalChores { get; set; } = new List<Announcement>();

        private AnnouncementsManager()
        {
            InitUsersAndAnnouncements();
        }

        public static AnnouncementsManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AnnouncementsManager();
                }
                return _instance;
            }
        }

        public void AddAnnouncement(Announcement announcement)
        {
            allAnnouncements.Add(announcement);
        }

        public void RemoveAnnouncement(Announcement announcement)
        {
            allAnnouncements.Remove(announcement);
        }

        public List<Announcement> GetAnnouncements()
        {
            return allAnnouncements;
        }
        public List<Announcement> GetAnnouncements(DateTime date, User user)
        {
            return allAnnouncements.Where(ann => ann.AnnouncementDate == date && ann.AssignedUser == user).ToList();
        }

        public List<Announcement> GetAnns(DateTime date, AnnouncementTypes type)
        {
            return allAnnouncements.Where(ann => ann.AnnouncementType == type && ann.AnnouncementDate == date).ToList();
        }

        public List<Announcement> GetAnns(DateTime date, List<AnnouncementTypes> types)
        {
            return allAnnouncements.Where(ann => types.Contains(ann.AnnouncementType) && ann.AnnouncementDate == date)
                                   .OrderBy(ann => types.IndexOf(ann.AnnouncementType))
                                   .ToList();
        }

        private void InitUsersAndAnnouncements()
        {
            // initializing users
            List<string> names = new List<string> { "MikeDough", "JennyLou", "LolaBambina", "FreddyTheBear", "MomoGrisly" };
            foreach (string fullName in names)
            {
                User newUser = new User(fullName);
                if (!allUsers.Contains(newUser))
                {
                    allUsers.Add(newUser);
                }
            }

            // initializing announcements randomely assigned to different users
            Dictionary<AnnouncementTypes, List<string>> typeAndDescription = new Dictionary<AnnouncementTypes, List<string>>
            {
                {
                    AnnouncementTypes.Announcement, new List<string>
                    {
                        "Reminder: Keep your room tidy and respect shared spaces.",
                        "Don’t forget the trash collection day is every Thursday morning!",
                        "The laundry machines will be unavailable for maintenance on Tuesday from 9 AM to 12 PM.",
                        "Please remember to clean up after using the kitchen."
                    }
                },

                {
                    AnnouncementTypes.Emergency, new List<string>
                    {
                        "Water leak detected in the kitchen – please avoid the area until it’s fixed.",
                        "Fire alarm test will take place tomorrow at 10 AM, please be prepared.",
                        "The front door is jammed, use the side entrance for now.",
                        "The stove is malfunctioning, please report it to the building management."
                    }
                },

                {
                    AnnouncementTypes.Event, new List<string>
                    {
                        "Join us for a game night in the common room this Friday at 8 PM!",
                        "House BBQ on Saturday, bring your favorite drinks!",
                        "Movie marathon in the common area, popcorn will be provided!",
                        "Talent show next week – sign up if you want to participate!"
                    }
                },

                {
                    AnnouncementTypes.Responsibility, new List<string>
                    {
                        "Please ensure to take turns doing the dishes for this week’s cleaning duty.",
                        "Remember to lock the door when leaving the house, we want to keep everyone safe.",
                        "If you’re last to leave the house, turn off all lights and appliances to save energy.",
                        "Each person should contribute to the weekly cleaning schedule, please check the rota."
                    }
                }
            };


            foreach (KeyValuePair<AnnouncementTypes, List<string>> pair in typeAndDescription)
            {
                foreach (var announcement in pair.Value)
                {
                    Random random = new Random();
                    int randomUserIndex = random.Next(allUsers.Count);

                    User randomUser = allUsers[randomUserIndex];
                    Announcement newAnnouncement = new Announcement(pair.Key, announcement, DateTime.Now.Date, randomUser);

                    if (!GetAnnouncements().Contains(newAnnouncement))
                    {
                        AddAnnouncement(newAnnouncement);
                    }
                }
            }
        }*/
    }
}

