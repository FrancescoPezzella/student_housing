using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class CurrentAnnouncements : Form
    {
        private Label header;
        private GroupBox announcementBox;
        private Button goBackButton;
        private Label dateLabel;
        string formattedDate;
        public CurrentAnnouncements(DateTime date)
        {
            InitializeComponent();
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            formattedDate = GetDateWithSuffix(date);
            this.FormClosing += CurrentAnnouncementForm_FormClosing;

            InitializeUI();
        }
        private string GetDateWithSuffix(DateTime date)
        {
            int day = date.Day;
            string suffix;
            if (day % 100 >= 11 && day % 100 <= 13)
            {
                suffix = "th";
            }
            else
            {
                switch (day % 10)
                {
                    case 1: suffix = "st"; break;
                    case 2: suffix = "nd"; break;
                    case 3: suffix = "rd"; break;
                    default: suffix = "th"; break;
                }
            }
            return $"{date:MMMM d}{suffix}, {date:yyyy}";
        }
        private void InitializeUI()
        {
            header = new Label()
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.LightGray
            };
            this.Controls.Add(header);

            dateLabel = new Label()
            {
                Height = 25,
                AutoSize = true,
                ForeColor = Color.Black,
                Font = new Font("Times New Roman", 16, FontStyle.Bold),
                Text = $"{formattedDate}"
            };
            header.Controls.Add(dateLabel);

            announcementBox = new GroupBox()
            {
                Height = 400,
                Width = 650,
                Location = new Point(50, header.Bottom),
                Text = "No announcements",
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 255, 255)

            };
            this.Controls.Add(announcementBox);

            header.Controls.Add(goBackButton);

        }
        private void CurrentAnnouncementForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            this.ShowInTaskbar = false;
            e.Cancel = true;
            CalendarForm calendar = new CalendarForm();
            calendar.ShowDialog();
        }
        private void CurrentAnnouncements_Load(object sender, EventArgs e)
        {
            AnnouncementService.GetAnnouncements();


            if (AnnouncementService.announcements.Count != 0)
            {
                announcementBox.Text = "Announcements for this day";

                foreach (Announcement announcement in AnnouncementService.announcements)
                {
                    if (announcement.Date == formattedDate)
                    {
                        //Add a list box or something else and populate it with the annoucements
                       /*just change the announcementBox to the new listBox -> announcementBox.Text += $"{(AnnouncementTypes)announcement.Type}: {announcement.Description} {announcement.Date}\n\n";*/
                    }
                }
            }
        }
    }
}
