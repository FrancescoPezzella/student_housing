namespace HouseChoresManagement
{
    partial class AnnouncementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btCreateAnnouncement = new Button();
            label2 = new Label();
            label1 = new Label();
            rtbDescription = new RichTextBox();
            cbbAnnouncementTypes = new ComboBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btCreateAnnouncement);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(rtbDescription);
            groupBox1.Controls.Add(cbbAnnouncementTypes);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(39, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(891, 569);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create an Annoucement";
            // 
            // btCreateAnnouncement
            // 
            btCreateAnnouncement.ForeColor = Color.Black;
            btCreateAnnouncement.Location = new Point(299, 476);
            btCreateAnnouncement.Name = "btCreateAnnouncement";
            btCreateAnnouncement.Size = new Size(550, 46);
            btCreateAnnouncement.TabIndex = 4;
            btCreateAnnouncement.Text = "Confirm creation";
            btCreateAnnouncement.UseVisualStyleBackColor = true;
            btCreateAnnouncement.Click += btCreateAnnouncement_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(29, 210);
            label2.Name = "label2";
            label2.Size = new Size(249, 41);
            label2.TabIndex = 3;
            label2.Text = "Enter description:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(29, 82);
            label1.Name = "label1";
            label1.Size = new Size(193, 41);
            label1.TabIndex = 2;
            label1.Text = "Choose type:";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(299, 210);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(550, 194);
            rtbDescription.TabIndex = 1;
            rtbDescription.Text = "";
            // 
            // cbbAnnouncementTypes
            // 
            cbbAnnouncementTypes.FormattingEnabled = true;
            cbbAnnouncementTypes.Items.AddRange(new object[] { "Responsibility", "Event", "Announcement", "Groceries", "Emergency" });
            cbbAnnouncementTypes.Location = new Point(299, 75);
            cbbAnnouncementTypes.Name = "cbbAnnouncementTypes";
            cbbAnnouncementTypes.Size = new Size(550, 48);
            cbbAnnouncementTypes.TabIndex = 0;
            cbbAnnouncementTypes.SelectedIndexChanged += cbbAnnouncementTypes_SelectedIndexChanged;
            // 
            // AnnouncementForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(968, 640);
            Controls.Add(groupBox1);
            ForeColor = Color.CornflowerBlue;
            Margin = new Padding(5);
            Name = "AnnouncementForm";
            Text = "Announcement Form";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cbbAnnouncementTypes;
        private Label label2;
        private Label label1;
        private RichTextBox rtbDescription;
        private Button btCreateAnnouncement;
    }
}