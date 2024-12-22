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
            lbText.Font = new Font("Tempus Sans ITC", 14F);
            lbText.ForeColor = SystemColors.ButtonFace;
            lbText.Location = new Point(69, 143);
            lbText.Name = "lbText";
            lbText.Size = new Size(776, 259);
            lbText.TabIndex = 3;
            lbText.Text = resources.GetString("lbText.Text");
            lbText.TextAlign = ContentAlignment.TopCenter;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Tempus Sans ITC", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = SystemColors.ButtonFace;
            lbTitle.Location = new Point(344, 48);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(226, 61);
            lbTitle.TabIndex = 2;
            lbTitle.Text = "Hey yallll!";
            // 
            // btReturnToDashboard
            // 
            btReturnToDashboard.FlatAppearance.BorderSize = 0;
            btReturnToDashboard.FlatStyle = FlatStyle.Flat;
            btReturnToDashboard.Font = new Font("Nirmala UI", 16F, FontStyle.Bold);
            btReturnToDashboard.ForeColor = Color.FromArgb(0, 126, 249);
            btReturnToDashboard.Location = new Point(344, 595);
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
            btComplain.Font = new Font("Nirmala UI", 8F, FontStyle.Bold);
            btComplain.ForeColor = Color.Red;
            btComplain.Location = new Point(761, 595);
            btComplain.Name = "btComplain";
            btComplain.Size = new Size(141, 50);
            btComplain.TabIndex = 8;
            btComplain.Text = "Make a complaint about us :(";
            btComplain.UseVisualStyleBackColor = true;
            btComplain.Click += btComplain_Click;
            // 
            // AboutUs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(914, 657);
            Controls.Add(btComplain);
            Controls.Add(btReturnToDashboard);
            Controls.Add(lbText);
            Controls.Add(lbTitle);
            Name = "AboutUs";
            Text = "AboutUs";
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