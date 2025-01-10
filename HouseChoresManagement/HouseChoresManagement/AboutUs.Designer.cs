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
            btComplain = new Button();
            lbText = new Label();
            lbTitle = new Label();
            btReturnToDashboard = new Button();
            SuspendLayout();
            // 
            // btComplain
            // 
            btComplain.BackColor = Color.FromArgb(192, 255, 192);
            btComplain.FlatAppearance.BorderSize = 0;
            btComplain.Font = new Font("Nirmala UI", 7F, FontStyle.Bold);
            btComplain.ForeColor = SystemColors.ControlText;
            btComplain.Location = new Point(0, 2);
            btComplain.Name = "btComplain";
            btComplain.Size = new Size(131, 39);
            btComplain.TabIndex = 8;
            btComplain.Text = "Make a complaint about us :(";
            btComplain.UseVisualStyleBackColor = false;
            btComplain.Click += btComplain_Click;
            // 
            // lbText
            // 
            lbText.BackColor = Color.FromArgb(192, 255, 192);
            lbText.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbText.ForeColor = SystemColors.ControlText;
            lbText.Location = new Point(95, 148);
            lbText.Name = "lbText";
            lbText.Size = new Size(743, 293);
            lbText.TabIndex = 3;
            lbText.Text = resources.GetString("lbText.Text");
            lbText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.FromArgb(192, 255, 192);
            lbTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lbTitle.ForeColor = SystemColors.ControlText;
            lbTitle.Location = new Point(302, 84);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(329, 54);
            lbTitle.TabIndex = 2;
            lbTitle.Text = "A Little About Us";
            lbTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.BackColor = Color.FromArgb(192, 255, 192);
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = SystemColors.ControlText;
            btReturnToDashboard.Location = new Point(332, 444);
            btReturnToDashboard.Name = "btReturnToDashboard";
            btReturnToDashboard.Size = new Size(269, 39);
            btReturnToDashboard.TabIndex = 7;
            btReturnToDashboard.Text = "Return";
            btReturnToDashboard.UseVisualStyleBackColor = false;
            btReturnToDashboard.Click += btReturnToDashboard_Click;
            // 
            // AboutUs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            BackgroundImage = Properties.Resources.green_frame;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 530);
            Controls.Add(lbText);
            Controls.Add(lbTitle);
            Controls.Add(btComplain);
            Controls.Add(btReturnToDashboard);
            Name = "AboutUs";
            Text = "AboutUs";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btComplain;
        private Label lbText;
        private Label lbTitle;
        private Button btReturnToDashboard;
    }
}