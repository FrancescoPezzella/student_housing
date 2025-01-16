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
            SuspendLayout();
            // 
            // lbText
            // 
            lbText.BackColor = Color.FromArgb(46, 51, 73);
            lbText.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbText.ForeColor = Color.White;
            lbText.Location = new Point(66, 163);
            lbText.Name = "lbText";
            lbText.Size = new Size(801, 322);
            lbText.TabIndex = 3;
            lbText.Text = resources.GetString("lbText.Text");
            lbText.TextAlign = ContentAlignment.TopCenter;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.FromArgb(46, 51, 73);
            lbTitle.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
            lbTitle.ForeColor = Color.White;
            lbTitle.Location = new Point(365, 74);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(203, 57);
            lbTitle.TabIndex = 2;
            lbTitle.Text = "About Us";
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.BackColor = Color.FromArgb(46, 51, 73);
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.FlatStyle = FlatStyle.Popup;
            btReturnToDashboard.Font = new Font("Nirmala UI", 16F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = Color.White;
            btReturnToDashboard.Location = new Point(366, 527);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(186, 50);
            btReturnToDashboard.TabIndex = 7;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = false;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // btComplain
            // 
            btComplain.BackColor = Color.FromArgb(46, 51, 73);
            btComplain.FlatAppearance.BorderSize = 0;
            btComplain.FlatStyle = FlatStyle.Popup;
            btComplain.Font = new Font("Nirmala UI", 7F, FontStyle.Bold);
            btComplain.ForeColor = Color.White;
            btComplain.Location = new Point(12, 12);
            btComplain.Name = "btComplain";
            btComplain.Size = new Size(131, 50);
            btComplain.TabIndex = 8;
            btComplain.Text = "Make a complaint about us :(";
            btComplain.UseVisualStyleBackColor = false;
            btComplain.Click += btComplain_Click;
            // 
            // AboutUs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 26, 46);
            BackgroundImage = Properties.Resources._5570834;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 589);
            Controls.Add(lbText);
            Controls.Add(lbTitle);
            Controls.Add(btComplain);
            Controls.Add(btReturnToDashboard);
            Name = "AboutUs";
            Text = "AboutUs";
            FormClosing += AboutUs_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbText;
        private Label lbTitle;
        private Button btReturnToDashboard;
        private Button btComplain;
    }
}