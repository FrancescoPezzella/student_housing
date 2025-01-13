using System;
using System.Windows.Forms;
using HouseChoresManagement.Complaints;
using HouseChoresManagement.DBContext;

namespace HouseChoresManagement
{
    public partial class WriteComplaintForm : Form
    {
        private SerializationComplaint serializationComplaint;

        public WriteComplaintForm()
        {
            InitializeComponent();
            serializationComplaint = new SerializationComplaint();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string complainerName = txbComplainerName.Text;
            int complainerId = GlobalUser.CurrentUser.UserId;
            string accusedName = txbAccusedName.Text;

            if (string.IsNullOrEmpty(accusedName))
            {
                MessageBox.Show("Please write an issue/person against whom you wish to make a complain against.");
                return;
            }
            string description = rtxbDescription.Text;
            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Please write a description of the issue.");
                return;
            }

            Complaint newComplaint;

            if (string.IsNullOrEmpty(complainerName))
            {   
                // Anonymous complaint
                newComplaint = new Complaint(accusedName, description); 
            }
            else
            {   
                // Named complaint
                newComplaint = new Complaint(accusedName, description, complainerId); 
            }

            //serializationComplaint.AddComplaint(newComplaint);
            ComplaintService.SaveComplaint(newComplaint);
        }
    }
}
