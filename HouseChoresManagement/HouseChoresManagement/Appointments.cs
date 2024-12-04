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
        }

        private void Appointments_Load(object sender, EventArgs e)
        {

        }
    }
}
