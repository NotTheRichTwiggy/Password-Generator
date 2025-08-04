namespace YourNamespace
{
    partial class AboutForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label labelAppName;
        private System.Windows.Forms.Label labelVersion;
        private System.Windows.Forms.Label labelCreatedBy;
        private System.Windows.Forms.Label labelContact;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            pictureBoxLogo = new PictureBox();
            labelAppName = new Label();
            labelVersion = new Label();
            labelCreatedBy = new Label();
            labelContact = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.Transparent;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(6, 39);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(134, 98);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // labelAppName
            // 
            labelAppName.AutoSize = true;
            labelAppName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelAppName.ForeColor = Color.White;
            labelAppName.Location = new Point(134, 46);
            labelAppName.Name = "labelAppName";
            labelAppName.Size = new Size(194, 28);
            labelAppName.TabIndex = 1;
            labelAppName.Text = "Password Generator";
            // 
            // labelVersion
            // 
            labelVersion.AutoSize = true;
            labelVersion.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            labelVersion.ForeColor = Color.Gainsboro;
            labelVersion.Location = new Point(158, 74);
            labelVersion.Name = "labelVersion";
            labelVersion.Size = new Size(124, 28);
            labelVersion.TabIndex = 2;
            labelVersion.Text = "Version 0.2.0";
            // 
            // labelCreatedBy
            // 
            labelCreatedBy.AutoSize = true;
            labelCreatedBy.Font = new Font("Segoe UI", 10F);
            labelCreatedBy.ForeColor = Color.Gainsboro;
            labelCreatedBy.Location = new Point(35, 140);
            labelCreatedBy.Name = "labelCreatedBy";
            labelCreatedBy.Size = new Size(217, 23);
            labelCreatedBy.TabIndex = 3;
            labelCreatedBy.Text = "Created by: Andrew Forrest";
            labelCreatedBy.Click += labelCreatedBy_Click;
            // 
            // labelContact
            // 
            labelContact.AutoSize = true;
            labelContact.Font = new Font("Segoe UI", 10F);
            labelContact.ForeColor = Color.Gainsboro;
            labelContact.Location = new Point(35, 168);
            labelContact.Name = "labelContact";
            labelContact.Size = new Size(229, 23);
            labelContact.TabIndex = 4;
            labelContact.Text = "Contact: dr45ew@gmail.com";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(50, 55, 75);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(225, 210);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(85, 34);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // AboutForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(35, 40, 55);
            ClientSize = new Size(340, 260);
            Controls.Add(pictureBoxLogo);
            Controls.Add(labelAppName);
            Controls.Add(labelVersion);
            Controls.Add(labelCreatedBy);
            Controls.Add(labelContact);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "About SynaptIQ";
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
