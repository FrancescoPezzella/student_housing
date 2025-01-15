namespace HouseChoresManagement
{
    partial class ComplaintForm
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
            btnNo = new Button();
            label1 = new Label();
            btnYes = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            listComplaints = new ListView();
            coComplainer = new ColumnHeader();
            coComplainee = new ColumnHeader();
            coIssue = new ColumnHeader();
            btnCheckComplaints = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // btnNo
            // 
            btnNo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNo.BackColor = Color.FromArgb(192, 192, 255);
            btnNo.Font = new Font("Segoe UI", 20F);
            btnNo.Location = new Point(394, 178);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(306, 148);
            btnNo.TabIndex = 0;
            btnNo.Text = "No";
            btnNo.UseVisualStyleBackColor = false;
            btnNo.Click += btnNo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(94, 43);
            label1.Name = "label1";
            label1.Size = new Size(661, 38);
            label1.TabIndex = 1;
            label1.Text = "Would you like to make an anonymous complaint?";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnYes
            // 
            btnYes.BackColor = Color.FromArgb(46, 51, 73);
            btnYes.FlatStyle = FlatStyle.Flat;
            btnYes.Font = new Font("Segoe UI", 6F);
            btnYes.Location = new Point(266, 214);
            btnYes.Name = "btnYes";
            btnYes.Size = new Size(61, 33);
            btnYes.TabIndex = 2;
            btnYes.Text = "Yes";
            btnYes.UseVisualStyleBackColor = false;
            btnYes.Click += btnYes_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(2, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(857, 510);
            tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(46, 51, 73);
            tabPage1.BackgroundImage = Properties.Resources._5570834;
            tabPage1.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(btnNo);
            tabPage1.Controls.Add(btnYes);
            tabPage1.ForeColor = Color.Black;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(849, 477);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Make a Complaint";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(46, 51, 73);
            tabPage2.BackgroundImage = Properties.Resources._5570834;
            tabPage2.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage2.Controls.Add(listComplaints);
            tabPage2.Controls.Add(btnCheckComplaints);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(849, 477);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Check Complaints";
            // 
            // listComplaints
            // 
            listComplaints.Columns.AddRange(new ColumnHeader[] { coComplainer, coComplainee, coIssue });
            listComplaints.Location = new Point(104, 62);
            listComplaints.Name = "listComplaints";
            listComplaints.Size = new Size(665, 321);
            listComplaints.TabIndex = 6;
            listComplaints.UseCompatibleStateImageBehavior = false;
            listComplaints.View = View.Details;
            // 
            // coComplainer
            // 
            coComplainer.Text = "Complainer";
            coComplainer.Width = 150;
            // 
            // coComplainee
            // 
            coComplainee.Text = "Complainee";
            coComplainee.Width = 150;
            // 
            // coIssue
            // 
            coIssue.Text = "Issue";
            coIssue.Width = 360;
            // 
            // btnCheckComplaints
            // 
            btnCheckComplaints.BackColor = Color.FromArgb(255, 255, 192);
            btnCheckComplaints.Location = new Point(227, 427);
            btnCheckComplaints.Name = "btnCheckComplaints";
            btnCheckComplaints.Size = new Size(406, 43);
            btnCheckComplaints.TabIndex = 4;
            btnCheckComplaints.Text = "Check all complaints";
            btnCheckComplaints.UseVisualStyleBackColor = false;
            btnCheckComplaints.Click += btnCheckComplaints_Click;
            // 
            // ComplaintForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            BackgroundImage = Properties.Resources._5570834;
            ClientSize = new Size(860, 514);
            Controls.Add(tabControl1);
            Name = "ComplaintForm";
            Text = "ComplaintForm";
            FormClosing += ComplaintForm_FormClosing;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnNo;
        private Label label1;
        private Button btnYes;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnCheckComplaints;
        private ListView listComplaints;
        private ColumnHeader coComplainer;
        private ColumnHeader coComplainee;
        private ColumnHeader coIssue;
    }
}