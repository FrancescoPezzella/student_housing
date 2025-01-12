using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HouseChoresManagement
{
    public partial class CurrentAnnouncements : Form
    {
        private DateTime date;
        private AnnouncementsManager announcementsManager = AnnouncementsManager.Instance;

        public CurrentAnnouncements(DateTime date)
        {
            InitializeComponent();
            this.date = date;

            groupBox1.Text = $"All announcements for {date.ToString("yyyy-MM-dd")}";
            listViewCurrentAnn.Visible = false;
            lblNoAnns.Visible = true;

            LoadAnnouncement();
        }

        private void LoadAnnouncement()
        {
            List<Announcement> currentAnns = announcementsManager.GetAnnouncements(date, GlobalUser.CurrentUser);
            if (currentAnns.Count != 0)
            {
                listViewCurrentAnn.Visible = true;
                lblNoAnns.Visible = false;
                listViewCurrentAnn.Items.Clear();

                foreach (Announcement ann in currentAnns)
                {
                    ListViewItem row = new ListViewItem($"{ann.AnnouncementType}");
                    row.SubItems.Add($"{ann.AnnouncementDescription}");

                    listViewCurrentAnn.Items.Add(row);
                }
            }
        }

        private void listViewCurrentAnn_DoubleClick(object sender, EventArgs e)
        {
            if (listViewCurrentAnn.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listViewCurrentAnn.SelectedItems[0];

                DialogResult result = MessageBox.Show(
                    $"Do you want to delete this announcement?\n\n {selectedItem.SubItems[0].Text} - {selectedItem.SubItems[1].Text}",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    listViewCurrentAnn.Items.Remove(selectedItem);
                    string deletedDescription = selectedItem.SubItems[1].Text;

                    Announcement deletedAnn = announcementsManager.GetAnnouncements().FirstOrDefault(a => a.AnnouncementDescription == deletedDescription);
                    announcementsManager.RemoveAnnouncement(deletedAnn);

                    LoadAnnouncement();
                    MessageBox.Show("Announcement deleted successfully.");
                }
            }
        }
    }
}
