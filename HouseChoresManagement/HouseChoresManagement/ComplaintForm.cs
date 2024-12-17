using System;

namespace HouseChoresManagement
{
    public partial class ComplaintForm : Form
    {
        private SerializationComplaint serializationComplaint;

        public ComplaintForm()
        {
            InitializeComponent();
            serializationComplaint = new SerializationComplaint();
        }

        int clickCount = 0;

        private void btnYes_Click(object sender, EventArgs e)
        {
            clickCount++;

            if (clickCount == 1) { btnYes.Location = new Point(805, 446); }
            else if (clickCount == 2) { btnYes.Location = new Point(97, 367); }
            else if (clickCount == 3) { btnYes.Location = new Point(16, 16); }
            else if (clickCount == 4) { btnYes.Location = new Point(423, 219); }
            else
            {
                WriteComplaintForm writeComplaintForn = new WriteComplaintForm();
                writeComplaintForn.Show();
            }
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();

            //Prevents multiple instances of a Dashboard from being opened

            Dashboard dashBoard = Application.OpenForms.OfType<Dashboard>().FirstOrDefault();
            if (dashBoard == null)
            {
                dashBoard = new Dashboard();
                dashBoard.Show();
            }
            else
            {
                dashBoard.BringToFront();
            }
        }

        private void btnCheckComplaints_Click(object sender, EventArgs e)
        {
            //This is for displaying all Complaints

            allComplaints.Items.Clear();
            serializationComplaint.LoadData();
            Complaint[] complaints = serializationComplaint.GetAvailableComplaints();

            foreach (var complaint in complaints)
            {
                allComplaints.Items.Add(complaint.GetInfo());
            }

            if (complaints.Length == 0)
            {
                allComplaints.Items.Add("No complaints available.");
            }
        }
    }
}
