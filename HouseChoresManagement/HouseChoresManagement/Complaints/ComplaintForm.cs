using System;
using HouseChoresManagement.Complaints;
using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class ComplaintForm : Form
    {
        private SerializationComplaint serializationComplaint;
        private Dashboard dashboardMagic;

        public ComplaintForm(Dashboard dashboard)
        {
            InitializeComponent();
            //serializationComplaint = new SerializationComplaint();
            dashboardMagic = dashboard;
        }

        int clickCount = 0;

        private void btnYes_Click(object sender, EventArgs e)
        {
            //clickCount++;

            /*if (clickCount == 1) { btnYes.Location = new Point(805, 446); }
            else if (clickCount == 2) { btnYes.Location = new Point(97, 367); }
            else if (clickCount == 3) { btnYes.Location = new Point(16, 16); }
            else if (clickCount == 4) { btnYes.Location = new Point(423, 219); }
            else
            {*/
            WriteComplaintForm writeComplaintForn = new WriteComplaintForm();
            writeComplaintForn.Show();
            //}
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
            dashboardMagic.Show();
        }

        private void btnCheckComplaints_Click(object sender, EventArgs e)
        {
            //This is for displaying all Complaints

            try
            {

                listComplaints.Visible = true;
                listComplaints.Items.Clear();
                //serializationComplaint.LoadData();
                ComplaintService.GetComplaints();
                //Complaint[] complaints = serializationComplaint.GetAvailableComplaints();

                foreach (Complaint complaint in ComplaintService.complaints)
                {
                    ListViewItem row = new ListViewItem($"{complaint.ComplainerName}");
                    row.SubItems.Add($"{complaint.AccusedName}");
                    row.SubItems.Add($"{complaint.Description}");

                    listComplaints.Items.Add(row);
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Unsuccessful attempt of adding Complaints to List."); }
        }

        private void ComplaintForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }
    }
}
