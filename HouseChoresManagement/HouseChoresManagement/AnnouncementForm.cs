namespace HouseChoresManagement
{
    public partial class AnnouncementForm : Form
    {
        private DateTime selectedDate;
        private DateTime receivedDate;
        GroupBox NewAnnouncementBox = new GroupBox();
        ComboBox cbbAnnouncements = new ComboBox();
        Button confirmButton = new Button();
        RichTextBox textBox = new RichTextBox();
        public AnnouncementForm(DateTime date)
        {
            this.Width = 775;
            this.BackColor = Color.FromArgb(46, 51, 73);
            receivedDate = date;
            InitializeComponent();

            NewAnnouncementBox.Size = new System.Drawing.Size(500, 300);
            NewAnnouncementBox.Location = new System.Drawing.Point(10, 20);
            NewAnnouncementBox.Text = $"New announcement - {receivedDate.ToString("dd MMMM")}";
            NewAnnouncementBox.Font = new System.Drawing.Font("Times New Roman", 12);
            NewAnnouncementBox.ForeColor = System.Drawing.Color.White;
            this.Controls.Add(NewAnnouncementBox);
        }

        private void AnnouncementForm_Load(object sender, EventArgs e)
        {
            cbbAnnouncements.Width = 180;
            cbbAnnouncements.Font = new System.Drawing.Font("Times New Roman", 10);
            cbbAnnouncements.Location = new System.Drawing.Point(120, 30);
            List<string> announcements = new List<string> { "Choose Type" };
            announcements.AddRange(Enum.GetNames(typeof(AnnouncementTypes)));
            cbbAnnouncements.DataSource = announcements;

            Label annLabel = new Label();
            annLabel.Text = "Select Type:";
            annLabel.Location = new System.Drawing.Point(10, 30);
            annLabel.Font = new System.Drawing.Font("Times New Roman", 10);
            annLabel.ForeColor = System.Drawing.Color.White;
            annLabel.AutoSize = true;

            Label description = new Label();
            description.Text = "Provide description:";
            description.Location = new System.Drawing.Point(10, 70);
            description.Font = new System.Drawing.Font("Times New Roman", 10);
            description.ForeColor = System.Drawing.Color.White;
            description.AutoSize = true;

            confirmButton.Text = "Confirm announcement:";
            confirmButton.Size = new System.Drawing.Size(200, 30);
            confirmButton.Location = new System.Drawing.Point(10, 180);
            confirmButton.Font = new System.Drawing.Font("Times New Roman", 10);
            confirmButton.ForeColor = System.Drawing.Color.White;
            confirmButton.Click += CheckButton_Click;

            textBox.Location = new System.Drawing.Point(10, 100);
            textBox.Height = 60;
            textBox.Width = 180;
            textBox.Font = new System.Drawing.Font("Times New Roman", 10);
            textBox.ForeColor = System.Drawing.Color.Black;

            NewAnnouncementBox.Controls.Add(confirmButton);
            NewAnnouncementBox.Controls.Add(description);
            NewAnnouncementBox.Controls.Add(textBox);
            NewAnnouncementBox.Controls.Add(annLabel);
            NewAnnouncementBox.Controls.Add(cbbAnnouncements);
        }
        private void CheckButton_Click(object sender, EventArgs e)
        {
            string selectedItem = cbbAnnouncements.SelectedItem?.ToString();
            if (selectedItem == "Event")
            {
                DialogResult result = MessageBox.Show(
                $"You must also create a poll for the event. Proceed?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
                if (result == DialogResult.No)
                {
                    cbbAnnouncements.Text = "Choose Type";
                    textBox.Text = "";
                }
                else
                {
                    MessageBox.Show($"A poll will be created with the description you provided.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (selectedItem == "Groceries")
            {
                DialogResult result = MessageBox.Show(
                $"You must also specify what you will buy. Proceed?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
                if (result == DialogResult.No)
                {
                    cbbAnnouncements.Text = "Choose Type";
                    textBox.Text = "";
                }
                else
                {

                }
            }
            else if (selectedItem == "Emergency")
            {
                DialogResult result = MessageBox.Show(
                $"You selected 'Emergency'. It will go to the top of 'Announcements'. Proceed?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            }
        }

    }
}
