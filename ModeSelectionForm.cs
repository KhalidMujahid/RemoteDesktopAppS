using System;
using System.Drawing;
using System.Windows.Forms;

namespace RemoteDesktopApp
{
    public partial class ModeSelectionForm : Form
    {
        public AppMode SelectedMode { get; private set; }

        private Button btnServer;
        private Button btnClient;
        private Label lblTitle;
        private Panel panel1;

        public ModeSelectionForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Remote Desktop - Select Mode";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            panel1 = new Panel();
            panel1.Dock = DockStyle.Fill;
            panel1.BackColor = Color.FromArgb(240, 240, 240);
            panel1.Padding = new Padding(20);

            lblTitle = new Label();
            lblTitle.Text = "Select Application Mode";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 78, 146);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(50, 20);

            btnServer = new Button();
            btnServer.Text = " Server (Share Screen)";
            btnServer.Size = new Size(250, 50);
            btnServer.Location = new Point(40, 70);
            btnServer.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btnServer.BackColor = Color.FromArgb(0, 123, 255);
            btnServer.ForeColor = Color.White;
            btnServer.FlatStyle = FlatStyle.Flat;
            btnServer.FlatAppearance.BorderSize = 0;
            btnServer.Cursor = Cursors.Hand;
            btnServer.Click += (s, e) =>
            {
                SelectedMode = AppMode.Server;
                DialogResult = DialogResult.OK;
                this.Hide();
                new ServerForm().Show();
            };

            btnClient = new Button();
            btnClient.Text = "Client (View Screen)";
            btnClient.Size = new Size(250, 50);
            btnClient.Location = new Point(40, 130);
            btnClient.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            btnClient.BackColor = Color.FromArgb(40, 167, 69);
            btnClient.ForeColor = Color.White;
            btnClient.FlatStyle = FlatStyle.Flat;
            btnClient.FlatAppearance.BorderSize = 0;
            btnClient.Cursor = Cursors.Hand;
            btnClient.Click += (s, e) =>
            {
                SelectedMode = AppMode.Client;
                DialogResult = DialogResult.OK;
                this.Hide();
                new ClientForm().Show();
            };

            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(btnServer);
            panel1.Controls.Add(btnClient);
            this.Controls.Add(panel1);
        }
    }
}