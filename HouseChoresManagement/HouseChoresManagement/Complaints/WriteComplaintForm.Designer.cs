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
            btnSubmit = new Button();
            label1 = new Label();
            label2 = new Label();
            txbComplainerName = new TextBox();
            txbAccusedName = new TextBox();
            rtxbDescription = new RichTextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(192, 255, 192);
            btnSubmit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSubmit.ForeColor = SystemColors.ControlText;
            btnSubmit.Location = new Point(367, 411);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(107, 28);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(192, 255, 192);
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(230, 106);
            label1.Name = "label1";
            label1.Size = new Size(380, 25);
            label1.TabIndex = 4;
            label1.Text = "Enter name (leave this blank to remain anonymous)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(192, 255, 192);
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(252, 164);
            label2.Name = "label2";
            label2.Size = new Size(337, 25);
            label2.TabIndex = 5;
            label2.Text = "The person/issue you are making a complaint about:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txbComplainerName
            // 
            txbComplainerName.BackColor = SystemColors.ButtonFace;
            txbComplainerName.Location = new Point(276, 134);
            txbComplainerName.Name = "txbComplainerName";
            txbComplainerName.Size = new Size(288, 27);
            txbComplainerName.TabIndex = 6;
            // 
            // txbAccusedName
            // 
            txbAccusedName.BackColor = SystemColors.ButtonFace;
            txbAccusedName.Location = new Point(276, 192);
            txbAccusedName.Name = "txbAccusedName";
            txbAccusedName.Size = new Size(288, 27);
            txbAccusedName.TabIndex = 7;
            // 
            // rtxbDescription
            // 
            rtxbDescription.BackColor = SystemColors.ButtonFace;
            rtxbDescription.Location = new Point(216, 250);
            rtxbDescription.Name = "rtxbDescription";
            rtxbDescription.Size = new Size(409, 155);
            rtxbDescription.TabIndex = 8;
            rtxbDescription.Text = "";
            // 
            // label3
            // 
            label3.BackColor = Color.FromArgb(192, 255, 192);
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(274, 222);
            label3.Name = "label3";
            label3.Size = new Size(293, 25);
            label3.TabIndex = 9;
            label3.Text = "Please write a description of your issue";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WriteComplaintForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            BackgroundImage = Properties.Resources.green_frame;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(840, 556);
            Controls.Add(label3);
            Controls.Add(rtxbDescription);
            Controls.Add(txbAccusedName);
            Controls.Add(txbComplainerName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSubmit);
            Name = "WriteComplaintForm";
            Text = "WriteComplaintForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSubmit;
        private Label label1;
        private Label label2;
        private TextBox txbComplainerName;
        private TextBox txbAccusedName;
        private RichTextBox rtxbDescription;
        private Label label3;
    }
}