using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;

namespace YourNamespace
{
    public partial class AboutForm : Form
    {
        // Add rounded corners (Win10+)
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public AboutForm()
        {
            InitializeComponent();
            ApplyModernStyle();
            LoadLogo();
        }

        private void ApplyModernStyle()
        {
            // Remove standard border
            this.FormBorderStyle = FormBorderStyle.None;
            // Rounded corners
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 30, 30));
            // Drop shadow
            this.BackColor = Color.FromArgb(35, 40, 55);
            this.Padding = new Padding(20);

            // Drag window by clicking anywhere on the form
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };
        }

        private void LoadLogo()
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                // Adjust the resource path as per your project structure
                string resourcePath = "YourNamespace.Images.SynaptIQ_Logo.png";
                using (Stream stream = asm.GetManifestResourceStream(resourcePath))
                {
                    if (stream != null)
                    {
                        pictureBoxLogo.Image = Image.FromStream(stream);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Logo could not be loaded: " + ex.Message);
            }
        }

        // For dragging the form without border
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelCreatedBy_Click(object sender, EventArgs e)
        {

        }
    }
}
