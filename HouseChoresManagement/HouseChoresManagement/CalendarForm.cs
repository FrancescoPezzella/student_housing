namespace HouseChoresManagement
{
    public partial class CalendarForm : Form
    {
        private TableLayoutPanel calendar;
        private GroupBox header;
        private Button leftArrowButton;
        private Button rightArrowButton;
        private Label headerLabel;
        int current_year;
        int current_month;
        int current_day;
        private Dictionary<DateTime, List<string>> appointments;
        private Dashboard dashboardMagic;

        public CalendarForm(Dashboard dashboard)
        {
            InitializeComponent();
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            appointments = new Dictionary<DateTime, List<string>>();
            current_year = DateTime.Now.Year;
            current_month = DateTime.Now.Month;
            current_day = DateTime.Now.Day;
            this.FormClosing += CalendarForm_FormClosing;
            InitializeUI();
            PopulateCalendar(current_year, current_month);
            dashboardMagic = dashboard;
        }

        private void InitializeUI()
        {
            header = new GroupBox()
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(160, 160, 160)
            };
            this.Controls.Add(header);
            leftArrowButton = new Button
            {
                Text = "←",
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(10, 10)
            };
            leftArrowButton.Click += NavigatePrevious;

            rightArrowButton = new Button
            {
                Text = "→",
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(700, 10)
            };
            rightArrowButton.Click += NavigateNext;


            headerLabel = new Label
            {
                Font = new Font("Times New Roman", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Location = new Point(260, 10),
                ForeColor = Color.FromArgb(0, 0, 0)
            };


            header.Controls.Add(leftArrowButton);
            header.Controls.Add(rightArrowButton);
            header.Controls.Add(headerLabel);

            calendar = new TableLayoutPanel
            {
                ColumnCount = 7,
                RowCount = 6,
                Dock = DockStyle.None,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Outset,
                BackColor = Color.FromArgb(37, 42, 64),
                Location = new Point(0, 50),
                Height = this.ClientSize.Height,
                Width = this.ClientSize.Width
            };
            this.Controls.Add(calendar);
        }

        private void NavigatePrevious(object sender, EventArgs e)
        {
            if (current_month == 1)
            {
                current_month = 12;
                current_year--;
            }
            else
            {
                current_month--;
            }
            PopulateCalendar(current_year, current_month);
        }

        private void NavigateNext(object sender, EventArgs e)
        {
            if (current_month == 12)
            {
                current_month = 1;
                current_year++;
            }
            else
            {
                current_month++;
            }

            PopulateCalendar(current_year, current_month);
        }

        private void CalendarForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            this.ShowInTaskbar = false;
            e.Cancel = true;

            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }

        private void PopulateCalendar(int year, int month)
        {
            calendar.SuspendLayout();
            calendar.Hide();

            headerLabel.Text = $"{new DateTime(year, month, 1):MMMM yyyy}";
            calendar.Controls.Clear();

            List<string> daysOfWeek = new List<string>()
            {
                "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            };

            DateTime firstDay = new DateTime(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0)
                startDayOfWeek = 7;

            for (int i = 0; i < 7; i++)
            {
                Label weekDayLabel = new Label()
                {
                    Text = daysOfWeek[i],
                    Font = new Font("Times New Roman", 10, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    Width = 100,
                    Height = 30,
                    ForeColor = Color.FromArgb(255, 255, 255)
                };
                calendar.Controls.Add(weekDayLabel);
            }
            for (int i = 0; i < startDayOfWeek - 1; i++)
            {
                Label emptyLabel = new Label
                {
                    Text = "",
                    Width = 100,
                    Height = 50
                };
                calendar.Controls.Add(emptyLabel);
            }
            for (int day_index = 1; day_index <= daysInMonth; day_index++)
            {
                Button dayButton = new Button
                {
                    Text = day_index.ToString(),
                    Font = new Font("Arial", 10, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(255, 255, 255),
                    Width = 100,
                    Height = 50,
                    Tag = new DateTime(year, month, day_index)
                };
                if (year == DateTime.Now.Year && month == DateTime.Now.Month && day_index == DateTime.Now.Day)
                {
                    dayButton.BackColor = Color.FromArgb(0, 153, 0);
                }
                dayButton.Click += DayButton_Click;
                calendar.Controls.Add(dayButton);
            }
            calendar.ResumeLayout();
            calendar.Show();
        }

        private void DayButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton.Tag is DateTime selectedDate)
            {
                if (selectedDate.Date >= DateTime.Now.Date)
                {
                    DialogResult result = MessageBox.Show(
                        $"Do you want to make an announcement for this day? Click 'No' to view announcements for this day.",
                        "Make announcement",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question
                    );
                    
                    if (result == DialogResult.Yes)
                    {
                        AnnouncementForm announcementForm = new AnnouncementForm(selectedDate);
                        this.Hide();
                        announcementForm.ShowDialog();
                    }

                    else if (result == DialogResult.No)
                    {
                        CurrentAnnouncements announcementForm = new CurrentAnnouncements(selectedDate);
                        this.Hide();
                        announcementForm.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("You cannot create an announcement for a past date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        private void CalendarForm_Load(object sender, EventArgs e)
        {
            // Code to initialize the form on load
        }


    }
}
