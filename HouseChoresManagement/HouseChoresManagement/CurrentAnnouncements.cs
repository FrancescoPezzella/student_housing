using HouseChoresManagement.DBContext;
﻿using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HouseChoresManagement
{
    public partial class CurrentAnnouncements : Form
    {
        private DateTime date;
        string formattedDate;
        // private AnnouncementsManager announcementsManager = AnnouncementsManager.Instance;

        public CurrentAnnouncements(DateTime date)
        {
            InitializeComponent();
            this.date = date;
            formattedDate = GetDateWithSuffix(date);

            groupBox1.Text = $"All announcements for {date.ToString("yyyy-MM-dd")}";
            listViewCurrentAnn.Visible = false;
            lblNoAnns.Visible = true;

            LoadAnnouncement();
        }

        private void LoadAnnouncement()
        {
            AnnouncementService.GetAnnouncements();

            if (AnnouncementService.announcements.Count != 0)
            {
                listViewCurrentAnn.Visible = true;
                lblNoAnns.Visible = false;
                listViewCurrentAnn.Items.Clear();

                foreach (Announcement announcement in AnnouncementService.announcements)
                {
                    if (announcement.Date == formattedDate)
                    {
                        ListViewItem row = new ListViewItem($"{(AnnouncementTypes)announcement.Type}");
                        row.SubItems.Add($"{announcement.Description}");
                        row.SubItems.Add($"{announcement.AnnouncementId}");

                        listViewCurrentAnn.Items.Add(row);
                    }
                }
            }
        }

        private string GetDateWithSuffix(DateTime date)
        {
            int day = date.Day;
            string suffix;
            if (day % 100 >= 11 && day % 100 <= 13)
            {
                suffix = "th";
            }
            else
            {
                switch (day % 10)
                {
                    case 1: suffix = "st"; break;
                    case 2: suffix = "nd"; break;
                    case 3: suffix = "rd"; break;
                    default:
                        suffix = "th"; break;
                }
            }

            return $"{date:MMMM d}{suffix}, {date:yyyy}";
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

                    if (int.TryParse(selectedItem.SubItems[2].Text, out int announcementToDeleteId))
                    {
                        AnnouncementService.DeleteAnnouncement(announcementToDeleteId);
                        MessageBox.Show("Announcement deleted successfully.");
                        LoadAnnouncement();
                    }
                }
            }

        }

        private void CurrentAnnouncements_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }
        /*
        private void CurrentAnnouncementForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            this.ShowInTaskbar = false;
            e.Cancel = true;
            CalendarForm calendar = new CalendarForm();
            calendar.ShowDialog();
        }
        private void CurrentAnnouncements_Load(object sender, EventArgs e)
        {

        }*/
    }
}
