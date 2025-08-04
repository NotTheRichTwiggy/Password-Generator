using System;
using System.Text;
using System.Windows.Forms;
using YourNamespace;

namespace PasswordGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Ensure ComboBox is set to 8 if not already
            if (cmbLength.Items.Count > 1)
                cmbLength.SelectedIndex = 1; // Index 1 corresponds to value 8
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            using (var about = new AboutForm())
            {
                about.ShowDialog();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string charSet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_-+=<>?";

            int length = 8; // default
            if (cmbLength.SelectedItem != null)
            {
                int.TryParse(cmbLength.SelectedItem.ToString(), out length);
            }

            txtPassword.Text = GeneratePassword(charSet, length);
        }

        private string GeneratePassword(string charSet, int length)
        {
            var rnd = new Random();
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                int idx = rnd.Next(charSet.Length);
                sb.Append(charSet[idx]);
            }
            return sb.ToString();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                Clipboard.SetText(txtPassword.Text);
                MessageBox.Show("Password copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
