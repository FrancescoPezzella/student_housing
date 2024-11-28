using System.Diagnostics;

namespace HouseChoresManagement
{
    public partial class CalendarForm : Form
    {
        private TableLayoutPanel calendar;
        private Dictionary<DateTime, List<string>> appointments;

        public CalendarForm()
        {
            InitializeComponent();
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            appointments = new Dictionary<DateTime, List<string>>();
            SetupCalendar();

        }
        //Calendar setup
        int current_year = DateTime.Now.Year;
        int current_month = DateTime.Now.Month;
        int prev_month_index = -1;
        int next_month_index = 1;
        int prev_year_index = -1;
        int next_year_index = 1;
        private void SetupCalendar()
        {
            calendar = new TableLayoutPanel
            {
                ColumnCount = 7,
                RowCount = 6,
                Dock = DockStyle.None,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Outset,
                BackColor = Color.FromArgb(37, 42, 64),
                Location = new Point(0, 50),
                Height = 350,
                Width = 775
            };
            this.Controls.Add(calendar);
            PopulateCalendar(current_year, current_month);
        }
        //List with days of the week
        List<string> daysOfWeek = new List<string>()
        {
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thursday",
            "Friday",
            "Saturday",
            "Sunday"
        };
        //Calendar creation
        private void PopulateCalendar(int year, int month)
        {
            calendar.Controls.Clear();
            //Calculate days
            DateTime firstDay = new DateTime(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;

            //Header groupbox
            GroupBox header = new GroupBox()
            {
                Dock = DockStyle.Top,
                Height = 49,
                BackColor = Color.LightGray
            };

            //Header Label
            Label headerLabel = new Label()
            {
                Text = $"{new DateTime(year, month, 1).ToString("MMMM yyyy")}",
                Font = new Font("Times New Roman", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Location = new System.Drawing.Point(260, 10),
                ForeColor = Color.Black
            };

            //Previous Month button
            Button leftArrowButton = new Button
            {
                Text = "←",
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(10, 10)
            };

            leftArrowButton.Click += (sender, e) =>
            {
                if (prev_month_index > -12)
                {
                    PopulateCalendar(current_year, current_month + prev_month_index);
                    prev_month_index--;
                }
                else
                {
                    PopulateCalendar(current_year + prev_year_index, current_month + prev_month_index);
                    prev_year_index--;
                    prev_month_index--;
                }
            };

            //Next Month button
            Button rightArrowButton = new Button
            {
                Text = "→",
                Font = new Font("Times New Roman", 14, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(700, 10)
            };

            rightArrowButton.Click += (sender, e) =>
            {
                if (next_month_index < 12)
                {
                    PopulateCalendar(current_year, current_month + next_month_index);
                    next_month_index++;
                }
                else
                {
                    PopulateCalendar(current_year + next_year_index, current_month + next_month_index);
                    next_year_index++;
                    next_month_index++;
                }
            };

            header.Controls.Add(leftArrowButton);
            header.Controls.Add(rightArrowButton);
            header.Controls.Add(headerLabel);
            this.Controls.Add(header);

            //Temporary Debugging
            Debug.WriteLine(firstDay);
            Debug.WriteLine(daysInMonth);
            Debug.WriteLine(startDayOfWeek);

            //Add days Monday-Sunday
            for (int i = 0; i < 7; i++)
            {
                Label day = new Label()
                {
                    Text = daysOfWeek[i],
                    Font = new Font("Times New Roman", 10, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    Width = 100,
                    Height = 30,
                    ForeColor = Color.White
                };
                calendar.Controls.Add(day);
            }

            // Add empty labels for offset before the first day of the month    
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

            // Add labels for each day in the month
            for (int day = 1; day <= daysInMonth; day++)
            {
                Label dayLabel = new Label
                {
                    Text = day.ToString(),
                    Font = new Font("Arial", 10, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    ForeColor = Color.White,
                    Width = 100,
                    Height = 50
                };
                calendar.Controls.Add(dayLabel);
            }
            /*
            for (int day = 1; day <= daysInMonth; day++)
            {
                Label dayLabel = new Label();
                dayLabel.Text = day.ToString(); // Set the label text to the day number
                calendar.Controls.Add(dayLabel);
                
                DateTime currentDate = new DateTime(year, month, day);
                Button dayButton = new Button
                {
                    Text = day.ToString(),
                    Dock = DockStyle.Fill,
                    BackColor = appointments.ContainsKey(currentDate) ? System.Drawing.Color.LightBlue : System.Drawing.Color.White
                };
                
                //dayButton.Click += (s, e) => OpenAppointmentPanel(currentDate);
                //calendar.Controls.Add(dayButton);

            }
        */
        }
        /*
        private void OpenAppointmentPanel(DateTime date)
        {
            AppointmentPanel panel = new AppointmentPanel(date, appointments);
            panel.ShowDialog();
            PopulateCalendar(date.Year, date.Month);
        }
        */
        private void CalendarForm_Load(object sender, EventArgs e)
        {

        }

    }
}
