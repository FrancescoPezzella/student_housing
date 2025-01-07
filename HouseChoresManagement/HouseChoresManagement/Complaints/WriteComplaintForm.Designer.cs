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
            btnSubmit.BackColor = Color.FromArgb(46, 51, 73);
            btnSubmit.Font = new Font("Segoe UI", 6F);
            btnSubmit.ForeColor = SystemColors.ButtonFace;
            btnSubmit.Location = new Point(476, 414);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(53, 24);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label1
            // 
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(30, 35);
            label1.Name = "label1";
            label1.Size = new Size(198, 43);
            label1.TabIndex = 4;
            label1.Text = "Your name (leave this blank to remain anonymous):";
            // 
            // label2
            // 
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(33, 92);
            label2.Name = "label2";
            label2.Size = new Size(195, 45);
            label2.TabIndex = 5;
            label2.Text = "The person/issue you are making a complaint about:";
            // 
            // txbComplainerName
            // 
            txbComplainerName.BackColor = SystemColors.GradientActiveCaption;
            txbComplainerName.Location = new Point(230, 46);
            txbComplainerName.Name = "txbComplainerName";
            txbComplainerName.Size = new Size(234, 27);
            txbComplainerName.TabIndex = 6;
            // 
            // txbAccusedName
            // 
            txbAccusedName.BackColor = SystemColors.GradientActiveCaption;
            txbAccusedName.Location = new Point(230, 101);
            txbAccusedName.Name = "txbAccusedName";
            txbAccusedName.Size = new Size(234, 27);
            txbAccusedName.TabIndex = 7;
            // 
            // rtxbDescription
            // 
            rtxbDescription.BackColor = SystemColors.GradientActiveCaption;
            rtxbDescription.Location = new Point(49, 217);
            rtxbDescription.Name = "rtxbDescription";
            rtxbDescription.Size = new Size(434, 169);
            rtxbDescription.TabIndex = 8;
            rtxbDescription.Text = "";
            // 
            // label3
            // 
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(49, 181);
            label3.Name = "label3";
            label3.Size = new Size(434, 33);
            label3.TabIndex = 9;
            label3.Text = "Please write your issue here and click submit when you are done:";
            // 
            // WriteComplaintForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(541, 450);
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