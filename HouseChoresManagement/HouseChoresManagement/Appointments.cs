namespace HouseChoresManagement
{
    public partial class Appointments : Form
    {
        private DateTime selectedDate;
        private Dictionary<DateTime, List<string>> appointments;
        public Appointments(DateTime date, Dictionary<DateTime, List<string>> appointments)
        {
            InitializeComponent();
            this.selectedDate = date;
            this.appointments = appointments;
            //SetupUI();
        }
        /*
        private void SetupUI()
        {
            Label dateLabel = new Label
            {
                Text = $"Appointments for {selectedDate.ToShortDateString()}",
                Dock = DockStyle.Top,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(dateLabel);

            ListBox appointmentList = new ListBox
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(appointmentList);

            if (appointments.ContainsKey(selectedDate))
            {
                appointmentList.Items.AddRange(appointments[selectedDate].ToArray());
            }

            Button addButton = new Button
            {
                Text = "Add Appointment",
                Dock = DockStyle.Bottom
            };
            addButton.Click += (s, e) =>
            {
                string newAppointment = Prompt.ShowDialog("Enter Appointment Details:", "New Appointment");
                if (!string.IsNullOrEmpty(newAppointment))
                {
                    if (!appointments.ContainsKey(selectedDate))
                    {
                        appointments[selectedDate] = new List<string>();
                    }
                    appointments[selectedDate].Add(newAppointment);
                    appointmentList.Items.Add(newAppointment);
                }
            };
            Controls.Add(addButton);

        }
        */
        private void Appointments_Load(object sender, EventArgs e)
        {

        }
    }
}
