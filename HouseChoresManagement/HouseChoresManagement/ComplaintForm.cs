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

        private void btnYes_Click(object sender, EventArgs e)
        {
            WriteComplaintForm writeComplaintForn = new WriteComplaintForm();
            writeComplaintForn.Show();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard dashBoard = new Dashboard();
            dashBoard.Show();
        }

        private void btnCheckComplaints_Click(object sender, EventArgs e)
        {
            //This is for displaying all Complaints

            lbxAllComplaints.Items.Clear();
            serializationComplaint.LoadData();
            Complaint[] complaints = serializationComplaint.GetAvailableComplaints();

            foreach (var complaint in complaints)
            {
                lbxAllComplaints.Items.Add(complaint.GetInfo()); 
            }

            if (complaints.Length == 0)
            {
                lbxAllComplaints.Items.Add("No complaints available.");
            }
        }
    }
}
