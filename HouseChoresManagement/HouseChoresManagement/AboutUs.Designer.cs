namespace HouseChoresManagement
{
    partial class AboutUs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutUs));
            lbText = new Label();
            lbTitle = new Label();
            btReturnToDashboard = new Button();
            btComplain = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbText
            // 
            lbText.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbText.ForeColor = SystemColors.ButtonFace;
            lbText.Location = new Point(6, 101);
            lbText.Name = "lbText";
            lbText.Size = new Size(801, 347);
            lbText.TabIndex = 3;
            lbText.Text = resources.GetString("lbText.Text");
            lbText.TextAlign = ContentAlignment.TopCenter;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI Semibold", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = SystemColors.ButtonFace;
            lbTitle.Location = new Point(149, 23);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(528, 62);
            lbTitle.TabIndex = 2;
            lbTitle.Text = "So a little bit about us...";
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.FlatStyle = FlatStyle.Flat;
            btReturnToDashboard.Font = new Font("Nirmala UI", 16F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = Color.FromArgb(0, 126, 249);
            btReturnToDashboard.Location = new Point(366, 518);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(186, 50);
            btReturnToDashboard.TabIndex = 7;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = true;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // btComplain
            // 
            btComplain.FlatAppearance.BorderSize = 0;
            btComplain.FlatStyle = FlatStyle.Flat;
            btComplain.Font = new Font("Nirmala UI", 7F, FontStyle.Bold);
            btComplain.ForeColor = Color.Red;
            btComplain.Location = new Point(0, 2);
            btComplain.Name = "btComplain";
            btComplain.Size = new Size(131, 50);
            btComplain.TabIndex = 8;
            btComplain.Text = "Make a complaint about us :(";
            btComplain.UseVisualStyleBackColor = true;
            btComplain.Click += btComplain_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lbTitle);
            groupBox1.Controls.Add(lbText);
            groupBox1.Location = new Point(40, 58);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(813, 454);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // AboutUs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 26, 46);
            ClientSize = new Size(905, 571);
            Controls.Add(groupBox1);
            Controls.Add(btComplain);
            Controls.Add(btReturnToDashboard);
            Name = "AboutUs";
            Text = "AboutUs";
            FormClosing += AboutUs_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lbText;
        private Label lbTitle;
        private Button btReturnToDashboard;
        private Button btComplain;
        private GroupBox groupBox1;
    }
}