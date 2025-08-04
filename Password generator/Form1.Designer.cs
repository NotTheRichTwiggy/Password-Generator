using Microsoft.Win32;

namespace PasswordGenerator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.ComboBox cmbLength;   // Add this line
        private System.Windows.Forms.Label lblLength;      // Add this line
        private System.Windows.Forms.Button btnInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            btnGenerate = new Button();
            txtPassword = new TextBox();
            btnCopy = new Button();
            lblPassword = new Label();
            cmbLength = new ComboBox();
            lblLength = new Label();
            btnInfo = new Button();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(30, 31);
            btnGenerate.Margin = new Padding(3, 4, 3, 4);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(120, 40);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(30, 112);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.ReadOnly = true;
            txtPassword.Size = new Size(348, 27);
            txtPassword.TabIndex = 1;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(170, 31);
            btnCopy.Margin = new Padding(3, 4, 3, 4);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(90, 40);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(27, 88);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // cmbLength
            // 
            cmbLength.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLength.FormattingEnabled = true;
            cmbLength.Items.AddRange(new object[] { 7, 8, 10, 12, 15, 20, 32 });
            cmbLength.Location = new Point(334, 39);
            cmbLength.Name = "cmbLength";
            cmbLength.Size = new Size(68, 28);
            cmbLength.TabIndex = 4;
            // 
            // lblLength
            // 
            lblLength.AutoSize = true;
            lblLength.Location = new Point(270, 43);
            lblLength.Name = "lblLength";
            lblLength.Size = new Size(57, 20);
            lblLength.TabIndex = 5;
            lblLength.Text = "Length:";
            // 
            // btnInfo
            // 
            btnInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnInfo.BackColor = Color.Transparent;
            btnInfo.Cursor = Cursors.Hand;
            btnInfo.FlatAppearance.BorderSize = 0;
            btnInfo.FlatStyle = FlatStyle.Flat;
            btnInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnInfo.Location = new Point(416, 1);
            btnInfo.Margin = new Padding(2);
            btnInfo.Name = "btnInfo";
            btnInfo.Size = new Size(55, 52);
            btnInfo.TabIndex = 6;
            btnInfo.TabStop = false;
            btnInfo.Text = "ℹ️";
            btnInfo.UseVisualStyleBackColor = false;
            btnInfo.Click += btnInfo_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGenerate;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(473, 175);
            Controls.Add(lblLength);
            Controls.Add(cmbLength);
            Controls.Add(lblPassword);
            Controls.Add(btnCopy);
            Controls.Add(txtPassword);
            Controls.Add(btnGenerate);
            Controls.Add(btnInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Generator";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
