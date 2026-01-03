using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RemoteDesktopApp
{
    public partial class ServerForm : Form
    {
        private TcpListener? server;
        private List<ConnectedClient> connectedClients = new List<ConnectedClient>();
        private bool isRunning = false;
        private readonly int port = 8080;

        private Button? btnStart;
        private Button? btnStop;
        private TextBox? txtLog;
        private Label? lblStatus;
        private Label? lblIpAddress;
        private Panel? panel1;
        private Label? lblTitle;
        private CheckBox? chkAllowControl;
        private ListBox? lstClients;
        private Button? btnRefreshClients;
        private Button? btnSelectClient;
        private Button? btnControlClient;
        private Button? btnDisconnectClient;
        private Label? lblSelectedClient;
        private Panel? panelClientControl;
        private ConnectedClient? selectedClient = null;

        private Button? btnClientLeftClick;
        private Button? btnClientRightClick;
        private Button? btnClientSendKeys;
        private TextBox? txtClientKeys;
        private Button? btnClientScreenshot;
        private PictureBox? picClientScreen;

        public class ConnectedClient
        {
            public string ClientId { get; set; }
            public TcpClient? TcpClient { get; set; }
            public NetworkStream? Stream { get; set; }
            public IPAddress IPAddress { get; set; }
            public DateTime ConnectedTime { get; set; }
            public Thread? ReceiveThread { get; set; }
            public bool IsControlled { get; set; }
            public string ComputerName { get; set; }
            public string OSVersion { get; set; }
            public bool IsOnline { get; set; }
        }

        public ServerForm()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Remote Desktop Server - Management Console";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += ServerForm_FormClosing;

            panel1 = new Panel();
            panel1.Dock = DockStyle.Fill;
            panel1.BackColor = Color.White;
            panel1.Padding = new Padding(20);

            lblTitle = new Label();
            lblTitle.Text = "Remote Desktop Server - Management Console";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 78, 146);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);

            string localIP = GetLocalIPAddress();
            lblIpAddress = new Label();
            lblIpAddress.Text = $"Server IP: {localIP} | Port: {port}";
            lblIpAddress.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblIpAddress.AutoSize = true;
            lblIpAddress.Location = new Point(20, 60);

            chkAllowControl = new CheckBox();
            chkAllowControl.Text = "Allow Remote Control";
            chkAllowControl.Font = new Font("Segoe UI", 10);
            chkAllowControl.AutoSize = true;
            chkAllowControl.Location = new Point(20, 90);
            chkAllowControl.Checked = true;

            lblStatus = new Label();
            lblStatus.Text = "Status: Stopped";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(200, 90);

            btnStart = new Button();
            btnStart.Text = "Start Server";
            btnStart.Size = new Size(120, 40);
            btnStart.Location = new Point(20, 120);
            btnStart.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnStart.BackColor = Color.FromArgb(40, 167, 69);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += BtnStart_Click;

            btnStop = new Button();
            btnStop.Text = "⏹ Stop Server";
            btnStop.Size = new Size(120, 40);
            btnStop.Location = new Point(150, 120);
            btnStop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnStop.BackColor = Color.FromArgb(220, 53, 69);
            btnStop.ForeColor = Color.White;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.Cursor = Cursors.Hand;
            btnStop.Enabled = false;
            btnStop.Click += BtnStop_Click;

            Label lblClients = new Label();
            lblClients.Text = "Connected Clients (Zombies):";
            lblClients.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblClients.AutoSize = true;
            lblClients.Location = new Point(20, 180);

            lstClients = new ListBox();
            lstClients.Location = new Point(20, 210);
            lstClients.Size = new Size(300, 250);
            lstClients.Font = new Font("Consolas", 9);
            lstClients.SelectionMode = SelectionMode.One;
            lstClients.SelectedIndexChanged += LstClients_SelectedIndexChanged;

            btnRefreshClients = new Button();
            btnRefreshClients.Text = "🔄 Refresh";
            btnRefreshClients.Size = new Size(90, 30);
            btnRefreshClients.Location = new Point(20, 470);
            btnRefreshClients.Font = new Font("Segoe UI", 9);
            btnRefreshClients.Click += BtnRefreshClients_Click;

            btnSelectClient = new Button();
            btnSelectClient.Text = "✅ Select";
            btnSelectClient.Size = new Size(90, 30);
            btnSelectClient.Location = new Point(120, 470);
            btnSelectClient.Font = new Font("Segoe UI", 9);
            btnSelectClient.Click += BtnSelectClient_Click;

            btnControlClient = new Button();
            btnControlClient.Text = "🎮 Control";
            btnControlClient.Size = new Size(90, 30);
            btnControlClient.Location = new Point(220, 470);
            btnControlClient.Font = new Font("Segoe UI", 9);
            btnControlClient.BackColor = Color.FromArgb(255, 193, 7);
            btnControlClient.ForeColor = Color.Black;
            btnControlClient.Click += BtnControlClient_Click;
            btnControlClient.Enabled = false;

            btnDisconnectClient = new Button();
            btnDisconnectClient.Text = "❌ Disconnect";
            btnDisconnectClient.Size = new Size(100, 30);
            btnDisconnectClient.Location = new Point(20, 510);
            btnDisconnectClient.Font = new Font("Segoe UI", 9);
            btnDisconnectClient.BackColor = Color.FromArgb(220, 53, 69);
            btnDisconnectClient.ForeColor = Color.White;
            btnDisconnectClient.Click += BtnDisconnectClient_Click;
            btnDisconnectClient.Enabled = false;

            lblSelectedClient = new Label();
            lblSelectedClient.Text = "Selected: None";
            lblSelectedClient.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSelectedClient.AutoSize = true;
            lblSelectedClient.Location = new Point(20, 550);
            lblSelectedClient.ForeColor = Color.FromArgb(0, 123, 255);

            panelClientControl = new Panel();
            panelClientControl.BorderStyle = BorderStyle.FixedSingle;
            panelClientControl.Location = new Point(350, 210);
            panelClientControl.Size = new Size(700, 350);
            panelClientControl.BackColor = Color.FromArgb(248, 249, 250);
            panelClientControl.Visible = false;

            Label lblControlTitle = new Label();
            lblControlTitle.Text = "Remote Control Panel";
            lblControlTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblControlTitle.AutoSize = true;
            lblControlTitle.Location = new Point(10, 10);

            picClientScreen = new PictureBox();
            picClientScreen.Location = new Point(10, 40);
            picClientScreen.Size = new Size(450, 250);
            picClientScreen.BorderStyle = BorderStyle.FixedSingle;
            picClientScreen.BackColor = Color.Black;
            picClientScreen.SizeMode = PictureBoxSizeMode.StretchImage;

            btnClientLeftClick = new Button();
            btnClientLeftClick.Text = "🖱️ Left Click";
            btnClientLeftClick.Size = new Size(100, 30);
            btnClientLeftClick.Location = new Point(470, 40);
            btnClientLeftClick.Font = new Font("Segoe UI", 9);
            btnClientLeftClick.Click += BtnClientLeftClick_Click;

            btnClientRightClick = new Button();
            btnClientRightClick.Text = "🖱️ Right Click";
            btnClientRightClick.Size = new Size(100, 30);
            btnClientRightClick.Location = new Point(470, 80);
            btnClientRightClick.Font = new Font("Segoe UI", 9);
            btnClientRightClick.Click += BtnClientRightClick_Click;

            btnClientSendKeys = new Button();
            btnClientSendKeys.Text = "⌨️ Send Keys";
            btnClientSendKeys.Size = new Size(100, 30);
            btnClientSendKeys.Location = new Point(470, 120);
            btnClientSendKeys.Font = new Font("Segoe UI", 9);
            btnClientSendKeys.Click += BtnClientSendKeys_Click;

            txtClientKeys = new TextBox();
            txtClientKeys.Location = new Point(470, 160);
            txtClientKeys.Size = new Size(200, 25);
            txtClientKeys.Font = new Font("Segoe UI", 9);
            txtClientKeys.PlaceholderText = "Enter keys to send...";

            btnClientScreenshot = new Button();
            btnClientScreenshot.Text = "📸 Take Screenshot";
            btnClientScreenshot.Size = new Size(150, 30);
            btnClientScreenshot.Location = new Point(470, 200);
            btnClientScreenshot.Font = new Font("Segoe UI", 9);
            btnClientScreenshot.BackColor = Color.FromArgb(23, 162, 184);
            btnClientScreenshot.ForeColor = Color.White;
            btnClientScreenshot.Click += BtnClientScreenshot_Click;

            Button btnClientCtrlC = new Button();
            btnClientCtrlC.Text = "Ctrl+C";
            btnClientCtrlC.Size = new Size(80, 30);
            btnClientCtrlC.Location = new Point(470, 240);
            btnClientCtrlC.Font = new Font("Segoe UI", 9);
            btnClientCtrlC.Click += (s, e) => SendCommandToClient("KEY_COMBINATION:CTRL+C");

            Button btnClientCtrlV = new Button();
            btnClientCtrlV.Text = "Ctrl+V";
            btnClientCtrlV.Size = new Size(80, 30);
            btnClientCtrlV.Location = new Point(560, 240);
            btnClientCtrlV.Font = new Font("Segoe UI", 9);
            btnClientCtrlV.Click += (s, e) => SendCommandToClient("KEY_COMBINATION:CTRL+V");

            Button btnClientAltTab = new Button();
            btnClientAltTab.Text = "Alt+Tab";
            btnClientAltTab.Size = new Size(80, 30);
            btnClientAltTab.Location = new Point(650, 240);
            btnClientAltTab.Font = new Font("Segoe UI", 9);
            btnClientAltTab.Click += (s, e) => SendCommandToClient("KEY_COMBINATION:ALT+TAB");

            Button btnClientWinD = new Button();
            btnClientWinD.Text = "Win+D";
            btnClientWinD.Size = new Size(80, 30);
            btnClientWinD.Location = new Point(470, 280);
            btnClientWinD.Font = new Font("Segoe UI", 9);
            btnClientWinD.Click += (s, e) => SendCommandToClient("KEY_COMBINATION:WIN+D");

            Button btnClientEnter = new Button();
            btnClientEnter.Text = "ENTER";
            btnClientEnter.Size = new Size(80, 30);
            btnClientEnter.Location = new Point(560, 280);
            btnClientEnter.Font = new Font("Segoe UI", 9);
            btnClientEnter.Click += (s, e) => SendCommandToClient("KEY:ENTER:PRESS");

            Button btnClientEscape = new Button();
            btnClientEscape.Text = "ESC";
            btnClientEscape.Size = new Size(80, 30);
            btnClientEscape.Location = new Point(650, 280);
            btnClientEscape.Font = new Font("Segoe UI", 9);
            btnClientEscape.Click += (s, e) => SendCommandToClient("KEY:ESC:PRESS");

            panelClientControl.Controls.Add(lblControlTitle);
            panelClientControl.Controls.Add(picClientScreen);
            panelClientControl.Controls.Add(btnClientLeftClick);
            panelClientControl.Controls.Add(btnClientRightClick);
            panelClientControl.Controls.Add(btnClientSendKeys);
            panelClientControl.Controls.Add(txtClientKeys);
            panelClientControl.Controls.Add(btnClientScreenshot);
            panelClientControl.Controls.Add(btnClientCtrlC);
            panelClientControl.Controls.Add(btnClientCtrlV);
            panelClientControl.Controls.Add(btnClientAltTab);
            panelClientControl.Controls.Add(btnClientWinD);
            panelClientControl.Controls.Add(btnClientEnter);
            panelClientControl.Controls.Add(btnClientEscape);

            txtLog = new TextBox();
            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.ReadOnly = true;
            txtLog.Location = new Point(20, 580);
            txtLog.Size = new Size(1030, 80);
            txtLog.Font = new Font("Consolas", 9);
            txtLog.BackColor = Color.FromArgb(248, 249, 250);
            txtLog.BorderStyle = BorderStyle.FixedSingle;

            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblIpAddress);
            panel1.Controls.Add(chkAllowControl);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(lblClients);
            panel1.Controls.Add(lstClients);
            panel1.Controls.Add(btnRefreshClients);
            panel1.Controls.Add(btnSelectClient);
            panel1.Controls.Add(btnControlClient);
            panel1.Controls.Add(btnDisconnectClient);
            panel1.Controls.Add(lblSelectedClient);
            panel1.Controls.Add(panelClientControl);
            panel1.Controls.Add(txtLog);

            this.Controls.Add(panel1);
        }

        #region Windows API for Input Simulation (for future use)
        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);
        #endregion

        private string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch (Exception)
            {
            }
            return "127.0.0.1";
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                isRunning = true;

                Thread listenThread = new Thread(ListenForConnections);
                listenThread.Start();

                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Server started on port {port}\r\n");
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Waiting for client connections...\r\n");
                
                if (lblStatus != null)
                {
                    lblStatus.Text = "Status: Running - Waiting for connections";
                    lblStatus.ForeColor = Color.Green;
                }
                
                if (btnStart != null) btnStart.Enabled = false;
                if (btnStop != null) btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting server: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListenForConnections()
        {
            while (isRunning && server != null)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    NetworkStream stream = client.GetStream();

                    var connectedClient = new ConnectedClient
                    {
                        ClientId = Guid.NewGuid().ToString(),
                        TcpClient = client,
                        Stream = stream,
                        IPAddress = ((IPEndPoint)client.Client.RemoteEndPoint!).Address,
                        ConnectedTime = DateTime.Now,
                        IsOnline = true,
                        ComputerName = "Unknown",
                        OSVersion = "Unknown"
                    };

                    lock (connectedClients)
                    {
                        connectedClients.Add(connectedClient);
                    }

                    connectedClient.ReceiveThread = new Thread(() => HandleClient(connectedClient));
                    connectedClient.ReceiveThread.Start();

                    this.Invoke(new Action(() =>
                    {
                        string clientInfo = $"{connectedClient.IPAddress} - {connectedClient.ConnectedTime:HH:mm:ss}";
                        lstClients?.Items.Add(clientInfo);
                        txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Client connected from {connectedClient.IPAddress}\r\n");
                        
                        if (lblStatus != null)
                        {
                            lblStatus.Text = $"Status: Connected to {connectedClients.Count} client(s)";
                        }
                    }));

                    SendToClient(connectedClient, "SERVER_WELCOME:You are now connected to server");
                }
                catch
                {
                    break;
                }
            }
        }

        private void HandleClient(ConnectedClient client)
        {
            try
            {
                while (client.IsOnline && client.TcpClient?.Connected == true && client.Stream != null)
                {
                    if (client.Stream.DataAvailable)
                    {
                        byte[] buffer = new byte[4096];
                        int bytesRead = client.Stream.Read(buffer, 0, buffer.Length);
                        
                        if (bytesRead > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            ProcessClientMessage(client, message.Trim());
                        }
                    }
                    Thread.Sleep(100);
                }
            }
            catch
            {
            }
            finally
            {
                lock (connectedClients)
                {
                    connectedClients.Remove(client);
                }

                this.Invoke(new Action(() =>
                {
                    int index = -1;
                    for (int i = 0; i < lstClients?.Items.Count; i++)
                    {
                        if (lstClients.Items[i].ToString()?.Contains(client.IPAddress.ToString()) == true)
                        {
                            index = i;
                            break;
                        }
                    }
                    
                    if (index != -1)
                    {
                        lstClients.Items.RemoveAt(index);
                    }

                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Client {client.IPAddress} disconnected\r\n");
                    
                    if (lblStatus != null)
                    {
                        lblStatus.Text = $"Status: Connected to {connectedClients.Count} client(s)";
                    }

                    if (selectedClient == client)
                    {
                        selectedClient = null;
                        lblSelectedClient!.Text = "Selected: None";
                        panelClientControl!.Visible = false;
                        btnControlClient!.Enabled = false;
                        btnDisconnectClient!.Enabled = false;
                    }
                }));
            }
        }

        private void ProcessClientMessage(ConnectedClient client, string message)
        {
            this.Invoke(new Action(() =>
            {
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] From {client.IPAddress}: {message}\r\n");
            }));

            if (message.StartsWith("CLIENT_INFO:"))
            {
                string[] parts = message.Split(':');
                if (parts.Length >= 3)
                {
                    client.ComputerName = parts[1];
                    client.OSVersion = parts[2];
                    
                    this.Invoke(new Action(() =>
                    {
                        UpdateClientListDisplay();
                    }));
                }
            }
            else if (message.StartsWith("SCREENSHOT:"))
            {
                string base64Image = message.Substring("SCREENSHOT:".Length);
                DisplayClientScreenshot(base64Image);
            }
        }

        private void SendToClient(ConnectedClient client, string message)
        {
            try
            {
                if (client.Stream != null && client.TcpClient?.Connected == true)
                {
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    client.Stream.Write(data, 0, data.Length);
                }
            }
            catch
            {
            }
        }

        private void UpdateClientListDisplay()
        {
            lstClients?.Items.Clear();
            foreach (var client in connectedClients)
            {
                string clientInfo = $"{client.IPAddress} - {client.ComputerName} ({client.OSVersion}) - {client.ConnectedTime:HH:mm:ss}";
                lstClients?.Items.Add(clientInfo);
            }
        }

        #region Client List Management
        private void LstClients_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstClients?.SelectedIndex >= 0 && lstClients.SelectedIndex < connectedClients.Count)
            {
                selectedClient = connectedClients[lstClients.SelectedIndex];
                lblSelectedClient!.Text = $"Selected: {selectedClient.IPAddress} ({selectedClient.ComputerName})";
                btnControlClient!.Enabled = true;
                btnDisconnectClient!.Enabled = true;
            }
            else
            {
                selectedClient = null;
                lblSelectedClient!.Text = "Selected: None";
                btnControlClient!.Enabled = false;
                btnDisconnectClient!.Enabled = false;
            }
        }

        private void BtnRefreshClients_Click(object? sender, EventArgs e)
        {
            UpdateClientListDisplay();
            txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Client list refreshed. Total: {connectedClients.Count}\r\n");
        }

        private void BtnSelectClient_Click(object? sender, EventArgs e)
        {
            if (lstClients?.SelectedIndex >= 0)
            {
                LstClients_SelectedIndexChanged(null, EventArgs.Empty);
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Selected client: {selectedClient?.IPAddress}\r\n");
            }
        }

        private void BtnControlClient_Click(object? sender, EventArgs e)
        {
            if (selectedClient != null)
            {
                panelClientControl!.Visible = true;
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Controlling client: {selectedClient.IPAddress}\r\n");
                
                SendToClient(selectedClient, "REQUEST_INFO:");
            }
        }

        private void BtnDisconnectClient_Click(object? sender, EventArgs e)
        {
            if (selectedClient != null)
            {
                try
                {
                    SendToClient(selectedClient, "SERVER_DISCONNECT:");
                    selectedClient.TcpClient?.Close();
                    
                    lock (connectedClients)
                    {
                        connectedClients.Remove(selectedClient);
                    }
                    
                    UpdateClientListDisplay();
                    
                    selectedClient = null;
                    lblSelectedClient!.Text = "Selected: None";
                    panelClientControl!.Visible = false;
                    btnControlClient!.Enabled = false;
                    btnDisconnectClient!.Enabled = false;
                    
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Disconnected selected client\r\n");
                }
                catch (Exception ex)
                {
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Error disconnecting client: {ex.Message}\r\n");
                }
            }
        }
        #endregion

        #region Client Control Functions
        private void SendCommandToClient(string command)
        {
            if (selectedClient != null && selectedClient.IsOnline)
            {
                SendToClient(selectedClient, command);
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Sent command to {selectedClient.IPAddress}: {command}\r\n");
            }
            else
            {
                MessageBox.Show("No client selected or client is offline", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnClientLeftClick_Click(object? sender, EventArgs e)
        {
            SendCommandToClient("MOUSE_CLICK:LEFT:CLICK");
        }

        private void BtnClientRightClick_Click(object? sender, EventArgs e)
        {
            SendCommandToClient("MOUSE_CLICK:RIGHT:CLICK");
        }

        private void BtnClientSendKeys_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtClientKeys?.Text))
            {
                string keys = txtClientKeys.Text;
                if (keys.Contains("+"))
                {
                    SendCommandToClient($"KEY_COMBINATION:{keys}");
                }
                else
                {
                    SendCommandToClient($"KEY:{keys}:PRESS");
                }
                txtClientKeys.Text = "";
            }
        }

        private void BtnClientScreenshot_Click(object? sender, EventArgs e)
        {
            SendCommandToClient("REQUEST_SCREENSHOT:");
            txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Requested screenshot from {selectedClient?.IPAddress}\r\n");
        }

        private void DisplayClientScreenshot(string base64Image)
        {
            this.Invoke(new Action(() =>
            {
                try
                {
                    byte[] imageBytes = Convert.FromBase64String(base64Image);
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        Image screenshot = Image.FromStream(ms);
                        if (picClientScreen?.Image != null)
                        {
                            picClientScreen.Image.Dispose();
                        }
                        picClientScreen!.Image = new Bitmap(screenshot);
                    }
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Screenshot received from client\r\n");
                }
                catch (Exception ex)
                {
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Error displaying screenshot: {ex.Message}\r\n");
                }
            }));
        }
        #endregion

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            isRunning = false;
            
            foreach (var client in connectedClients.ToList())
            {
                try
                {
                    SendToClient(client, "SERVER_SHUTDOWN:");
                    client.TcpClient?.Close();
                }
                catch { }
            }
            connectedClients.Clear();
            
            try { server?.Stop(); } catch { }
            
            this.Invoke(new Action(() =>
            {
                if (btnStart != null) btnStart.Enabled = true;
                if (btnStop != null) btnStop.Enabled = false;
                lstClients?.Items.Clear();
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Server stopped. All clients disconnected.\r\n");
                if (lblStatus != null)
                {
                    lblStatus.Text = "Status: Stopped";
                    lblStatus.ForeColor = Color.Red;
                }
                selectedClient = null;
                lblSelectedClient!.Text = "Selected: None";
                panelClientControl!.Visible = false;
                btnControlClient!.Enabled = false;
                btnDisconnectClient!.Enabled = false;
                
                if (picClientScreen?.Image != null)
                {
                    picClientScreen.Image.Dispose();
                    picClientScreen.Image = null;
                }
            }));
        }

        private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}