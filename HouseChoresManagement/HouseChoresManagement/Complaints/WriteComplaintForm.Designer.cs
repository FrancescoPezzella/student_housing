namespace HouseChoresManagement
{
    partial class WriteComplaintForm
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
            txbComplainerName = new TextBox();
            txbAccusedName = new TextBox();
            rtxbDescription = new RichTextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // txbComplainerName
            // 
            txbComplainerName.BackColor = Color.FromArgb(192, 255, 255);
            txbComplainerName.Location = new Point(291, 107);
            txbComplainerName.Name = "txbComplainerName";
            txbComplainerName.Size = new Size(279, 27);
            txbComplainerName.TabIndex = 6;
            // 
            // txbAccusedName
            // 
            txbAccusedName.BackColor = Color.FromArgb(192, 255, 255);
            txbAccusedName.Location = new Point(291, 176);
            txbAccusedName.Name = "txbAccusedName";
            txbAccusedName.Size = new Size(279, 27);
            txbAccusedName.TabIndex = 7;
            // 
            // rtxbDescription
            // 
            rtxbDescription.BackColor = Color.FromArgb(192, 255, 255);
            rtxbDescription.Location = new Point(213, 253);
            rtxbDescription.Name = "rtxbDescription";
            rtxbDescription.Size = new Size(434, 169);
            rtxbDescription.TabIndex = 8;
            rtxbDescription.Text = "";
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(46, 51, 73);
            label4.FlatStyle = FlatStyle.Popup;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(284, 215);
            label4.Name = "label4";
            label4.Size = new Size(293, 25);
            label4.TabIndex = 16;
            label4.Text = "Please write a description of your issue";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.BackColor = Color.FromArgb(46, 51, 73);
            label5.FlatStyle = FlatStyle.Popup;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(262, 142);
            label5.Name = "label5";
            label5.Size = new Size(337, 25);
            label5.TabIndex = 12;
            label5.Text = "The person/issue you are making a complaint about:";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = Color.FromArgb(46, 51, 73);
            label6.FlatStyle = FlatStyle.Popup;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(240, 73);
            label6.Name = "label6";
            label6.Size = new Size(380, 25);
            label6.TabIndex = 11;
            label6.Text = "Enter name (leave this blank to remain anonymous)";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(46, 51, 73);
            btnSubmit.FlatStyle = FlatStyle.Popup;
            btnSubmit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(227, 444);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(406, 43);
            btnSubmit.TabIndex = 17;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // WriteComplaintForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            BackgroundImage = Properties.Resources._5570834;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(860, 514);
            Controls.Add(btnSubmit);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(rtxbDescription);
            Controls.Add(txbAccusedName);
            Controls.Add(txbComplainerName);
            Name = "WriteComplaintForm";
            Text = "Write Complaints";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txbComplainerName;
        private TextBox txbAccusedName;
        private RichTextBox rtxbDescription;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnSubmit;
    }
}