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
        private Dictionary<DateTime, List<string>> appointments;

        public CalendarForm()
        {
            InitializeComponent();
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            //appointments = new Dictionary<DateTime, List<string>>();
            current_year = DateTime.Now.Year;
            current_month = DateTime.Now.Month;
            InitializeUI();
            PopulateCalendar(current_year, current_month);
        }
        private void InitializeUI()
        {
            header = new GroupBox()
            {
                Dock = DockStyle.Top,
                Height = 49,
                BackColor = Color.LightGray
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
                Font = new Font("Times New Roman", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Location = new Point(260, 10),
                ForeColor = Color.Black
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
                Height = 350,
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
        private void PopulateCalendar(int year, int month)
        {
            calendar.SuspendLayout();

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
                    ForeColor = Color.White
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
                Label dayLabel = new Label
                {
                    Text = day_index.ToString(),
                    Font = new Font("Arial", 10, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    ForeColor = Color.White,
                    Width = 100,
                    Height = 50
                };
                if (year == DateTime.Now.Year && month == DateTime.Now.Month && day_index == DateTime.Now.Day)
                {
                    dayLabel.BackColor = Color.Green;
                }
                calendar.Controls.Add(dayLabel);
            }
            calendar.ResumeLayout();
        }
        private void CalendarForm_Load(object sender, EventArgs e)
        {

        }
    }
}
