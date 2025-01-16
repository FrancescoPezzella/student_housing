namespace HouseChoresManagement
{
    partial class CurrentAnnouncements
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
            listViewCurrentAnn = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            groupBox1 = new GroupBox();
            lblNoAnns = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // listViewCurrentAnn
            // 
            listViewCurrentAnn.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listViewCurrentAnn.Dock = DockStyle.Fill;
            listViewCurrentAnn.ForeColor = Color.Black;
            listViewCurrentAnn.FullRowSelect = true;
            listViewCurrentAnn.GridLines = true;
            listViewCurrentAnn.Location = new Point(2, 26);
            listViewCurrentAnn.Margin = new Padding(2, 1, 2, 1);
            listViewCurrentAnn.Name = "listViewCurrentAnn";
            listViewCurrentAnn.Size = new Size(866, 484);
            listViewCurrentAnn.TabIndex = 0;
            listViewCurrentAnn.UseCompatibleStateImageBehavior = false;
            listViewCurrentAnn.View = View.Details;
            listViewCurrentAnn.DoubleClick += listViewCurrentAnn_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Type";
            columnHeader1.Width = 350;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Description";
            columnHeader2.Width = 1500;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Id";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblNoAnns);
            groupBox1.Controls.Add(listViewCurrentAnn);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.Location = new Point(7, 35);
            groupBox1.Margin = new Padding(2, 1, 2, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 1, 2, 1);
            groupBox1.Size = new Size(870, 511);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Announcements for the day";
            // 
            // lblNoAnns
            // 
            lblNoAnns.AutoSize = true;
            lblNoAnns.Font = new Font("Segoe UI", 13F);
            lblNoAnns.Location = new Point(191, 235);
            lblNoAnns.Margin = new Padding(2, 0, 2, 0);
            lblNoAnns.Name = "lblNoAnns";
            lblNoAnns.Size = new Size(447, 30);
            lblNoAnns.TabIndex = 1;
            lblNoAnns.Text = "No announcements are assigned for this day.";
            // 
            // CurrentAnnouncements
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(879, 553);
            Controls.Add(groupBox1);
            Name = "CurrentAnnouncements";
            Text = "CurrentAnnouncements";
            FormClosing += CurrentAnnouncements_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListView listViewCurrentAnn;
        private GroupBox groupBox1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Label lblNoAnns;
        private ColumnHeader columnHeader3;
    }
}