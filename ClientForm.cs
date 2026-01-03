using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RemoteDesktopApp
{
    public partial class ClientForm : Form
    {
        private TcpClient? client;
        private NetworkStream? stream;
        private Thread? receiveThread;
        private bool isConnected = false;
        private readonly int port = 8080;

        private PictureBox? picRemoteScreen;
        private TextBox? txtServerIP;
        private Button? btnConnect;
        private Button? btnDisconnect;
        private TextBox? txtLog;
        private Label? lblTitle;
        private Label? lblStatus;
        private Panel? panel1;
        private Panel? panelConnection;
        private Panel? panelControl;
        private Label? lblServerIP;
        private Button? btnLeftClick;
        private Button? btnRightClick;
        private Button? btnDoubleClick;
        private Button? btnKeyboard;
        private TextBox? txtKeyboard;
        private CheckBox? chkControlMode;
        private bool controlMode = false;
        private Point lastMousePosition = Point.Empty;

        public ClientForm()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Remote Desktop - Client";
            this.Size = new Size(1000, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += ClientForm_FormClosing;

            panel1 = new Panel();
            panel1.Dock = DockStyle.Fill;
            panel1.BackColor = Color.White;

            lblTitle = new Label();
            lblTitle.Text = "Remote Desktop Viewer & Controller";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 78, 146);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);

            panelConnection = new Panel();
            panelConnection.BorderStyle = BorderStyle.FixedSingle;
            panelConnection.Location = new Point(20, 60);
            panelConnection.Size = new Size(950, 60);
            panelConnection.BackColor = Color.FromArgb(248, 249, 250);

            lblServerIP = new Label();
            lblServerIP.Text = "Server IP Address:";
            lblServerIP.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblServerIP.AutoSize = true;
            lblServerIP.Location = new Point(10, 20);

            txtServerIP = new TextBox();
            txtServerIP.Location = new Point(140, 17);
            txtServerIP.Size = new Size(200, 25);
            txtServerIP.Font = new Font("Segoe UI", 10);
            txtServerIP.Text = "127.0.0.1";

            btnConnect = new Button();
            btnConnect.Text = "Connect";
            btnConnect.Size = new Size(100, 30);
            btnConnect.Location = new Point(360, 15);
            btnConnect.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnConnect.BackColor = Color.FromArgb(0, 123, 255);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.Click += BtnConnect_Click;

            btnDisconnect = new Button();
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.Size = new Size(120, 30);
            btnDisconnect.Location = new Point(470, 15);
            btnDisconnect.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDisconnect.BackColor = Color.FromArgb(108, 117, 125);
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.FlatAppearance.BorderSize = 0;
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Enabled = false;
            btnDisconnect.Click += BtnDisconnect_Click;

            chkControlMode = new CheckBox();
            chkControlMode.Text = "Remote Control";
            chkControlMode.Font = new Font("Segoe UI", 10);
            chkControlMode.AutoSize = true;
            chkControlMode.Location = new Point(610, 20);
            chkControlMode.CheckedChanged += ChkControlMode_CheckedChanged;

            lblStatus = new Label();
            lblStatus.Text = "Status: Disconnected";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(750, 20);

            picRemoteScreen = new PictureBox();
            picRemoteScreen.Location = new Point(20, 140);
            picRemoteScreen.Size = new Size(950, 450);
            picRemoteScreen.BorderStyle = BorderStyle.FixedSingle;
            picRemoteScreen.BackColor = Color.Black;
            picRemoteScreen.SizeMode = PictureBoxSizeMode.StretchImage;
            picRemoteScreen.MouseMove += PicRemoteScreen_MouseMove;
            picRemoteScreen.MouseDown += PicRemoteScreen_MouseDown;
            picRemoteScreen.MouseUp += PicRemoteScreen_MouseUp;
            picRemoteScreen.MouseDoubleClick += PicRemoteScreen_MouseDoubleClick;
            picRemoteScreen.MouseWheel += PicRemoteScreen_MouseWheel;

            panelControl = new Panel();
            panelControl.BorderStyle = BorderStyle.FixedSingle;
            panelControl.Location = new Point(20, 610);
            panelControl.Size = new Size(950, 100);
            panelControl.BackColor = Color.FromArgb(248, 249, 250);
            panelControl.Enabled = false;

            btnLeftClick = new Button();
            btnLeftClick.Text = "Left Click";
            btnLeftClick.Size = new Size(120, 30);
            btnLeftClick.Location = new Point(20, 20);
            btnLeftClick.Font = new Font("Segoe UI", 10);
            btnLeftClick.Click += BtnLeftClick_Click;

            btnRightClick = new Button();
            btnRightClick.Text = "🖱️ Right Click";
            btnRightClick.Size = new Size(120, 30);
            btnRightClick.Location = new Point(150, 20);
            btnRightClick.Font = new Font("Segoe UI", 10);
            btnRightClick.Click += BtnRightClick_Click;

            btnDoubleClick = new Button();
            btnDoubleClick.Text = "🖱️ Double Click";
            btnDoubleClick.Size = new Size(120, 30);
            btnDoubleClick.Location = new Point(280, 20);
            btnDoubleClick.Font = new Font("Segoe UI", 10);
            btnDoubleClick.Click += BtnDoubleClick_Click;

            btnKeyboard = new Button();
            btnKeyboard.Text = "Send Keys";
            btnKeyboard.Size = new Size(120, 30);
            btnKeyboard.Location = new Point(410, 20);
            btnKeyboard.Font = new Font("Segoe UI", 10);
            btnKeyboard.Click += BtnKeyboard_Click;

            txtKeyboard = new TextBox();
            txtKeyboard.Location = new Point(550, 20);
            txtKeyboard.Size = new Size(200, 30);
            txtKeyboard.Font = new Font("Segoe UI", 10);
            txtKeyboard.PlaceholderText = "Type text or special keys (e.g., ENTER, TAB)";

            Button[] specialKeys = new Button[]
            {
                new Button() { Text = "ENTER", Location = new Point(20, 60), Size = new Size(80, 30) },
                new Button() { Text = "TAB", Location = new Point(110, 60), Size = new Size(80, 30) },
                new Button() { Text = "ESC", Location = new Point(200, 60), Size = new Size(80, 30) },
                new Button() { Text = "BACKSPACE", Location = new Point(290, 60), Size = new Size(100, 30) },
                new Button() { Text = "CTRL+C", Location = new Point(400, 60), Size = new Size(80, 30) },
                new Button() { Text = "CTRL+V", Location = new Point(490, 60), Size = new Size(80, 30) },
                new Button() { Text = "ALT+TAB", Location = new Point(580, 60), Size = new Size(80, 30) }
            };

            foreach (var btn in specialKeys)
            {
                btn.Font = new Font("Segoe UI", 9);
                btn.Click += SpecialKey_Click;
                panelControl.Controls.Add(btn);
            }

            panelControl.Controls.Add(btnLeftClick);
            panelControl.Controls.Add(btnRightClick);
            panelControl.Controls.Add(btnDoubleClick);
            panelControl.Controls.Add(btnKeyboard);
            panelControl.Controls.Add(txtKeyboard);

            txtLog = new TextBox();
            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.ReadOnly = true;
            txtLog.Location = new Point(20, 720);
            txtLog.Size = new Size(950, 50);
            txtLog.Font = new Font("Consolas", 9);
            txtLog.BackColor = Color.FromArgb(248, 249, 250);

            panelConnection.Controls.Add(lblServerIP);
            panelConnection.Controls.Add(txtServerIP);
            panelConnection.Controls.Add(btnConnect);
            panelConnection.Controls.Add(btnDisconnect);
            panelConnection.Controls.Add(chkControlMode);
            panelConnection.Controls.Add(lblStatus);

            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(panelConnection);
            panel1.Controls.Add(picRemoteScreen);
            panel1.Controls.Add(panelControl);
            panel1.Controls.Add(txtLog);

            this.Controls.Add(panel1);

            this.KeyPreview = true;
            this.KeyDown += ClientForm_KeyDown;
            this.KeyUp += ClientForm_KeyUp;
        }

        private void ChkControlMode_CheckedChanged(object? sender, EventArgs e)
        {
            controlMode = chkControlMode?.Checked ?? false;
            panelControl!.Enabled = controlMode && isConnected;
            
            if (picRemoteScreen != null)
            {
                picRemoteScreen.Cursor = controlMode ? Cursors.Cross : Cursors.Default;
            }
            
            txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Control mode: {(controlMode ? "Enabled" : "Disabled")}\r\n");
        }

        #region Mouse Control Events
        private void PicRemoteScreen_MouseMove(object? sender, MouseEventArgs e)
        {
            if (controlMode && isConnected && stream != null)
            {
                if (lastMousePosition != e.Location)
                {
                    SendCommand($"MOUSE_MOVE:{e.X}:{e.Y}");
                    lastMousePosition = e.Location;
                }
            }
        }

        private void PicRemoteScreen_MouseDown(object? sender, MouseEventArgs e)
        {
            if (controlMode && isConnected && stream != null)
            {
                if (e.Button == MouseButtons.Left)
                    SendCommand($"MOUSE_CLICK:LEFT:DOWN");
                else if (e.Button == MouseButtons.Right)
                    SendCommand($"MOUSE_CLICK:RIGHT:DOWN");
            }
        }

        private void PicRemoteScreen_MouseUp(object? sender, MouseEventArgs e)
        {
            if (controlMode && isConnected && stream != null)
            {
                if (e.Button == MouseButtons.Left)
                    SendCommand($"MOUSE_CLICK:LEFT:UP");
                else if (e.Button == MouseButtons.Right)
                    SendCommand($"MOUSE_CLICK:RIGHT:UP");
            }
        }

        private void PicRemoteScreen_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (controlMode && isConnected && stream != null)
            {
                if (e.Button == MouseButtons.Left)
                    SendCommand($"MOUSE_CLICK:DOUBLE:CLICK");
            }
        }

        private void PicRemoteScreen_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (controlMode && isConnected && stream != null)
            {
                SendCommand($"MOUSE_WHEEL:{e.Delta}");
            }
        }

        private void BtnLeftClick_Click(object? sender, EventArgs e)
        {
            SendCommand($"MOUSE_CLICK:LEFT:CLICK");
        }

        private void BtnRightClick_Click(object? sender, EventArgs e)
        {
            SendCommand($"MOUSE_CLICK:RIGHT:CLICK");
        }

        private void BtnDoubleClick_Click(object? sender, EventArgs e)
        {
            SendCommand($"MOUSE_CLICK:DOUBLE:CLICK");
        }
        #endregion

        #region Keyboard Control Events
        private void ClientForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (controlMode && isConnected && stream != null && !e.Handled)
            {
                string keyName = e.KeyCode.ToString();
                SendCommand($"KEY:{keyName}:DOWN");
                e.Handled = true;
            }
        }

        private void ClientForm_KeyUp(object? sender, KeyEventArgs e)
        {
            if (controlMode && isConnected && stream != null && !e.Handled)
            {
                string keyName = e.KeyCode.ToString();
                SendCommand($"KEY:{keyName}:UP");
                e.Handled = true;
            }
        }

        private void BtnKeyboard_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtKeyboard?.Text) && isConnected && stream != null)
            {
                string text = txtKeyboard.Text;
                
                if (text.Contains("+"))
                {
                    SendCommand($"KEY_COMBINATION:{text}");
                }
                else
                {
                    SendCommand($"KEY:{text}:PRESS");
                }
                
                txtKeyboard.Text = "";
            }
        }

        private void SpecialKey_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && isConnected && stream != null)
            {
                string keyCommand = btn.Text;
                
                if (keyCommand.Contains("+"))
                {
                    SendCommand($"KEY_COMBINATION:{keyCommand}");
                }
                else
                {
                    SendCommand($"KEY:{keyCommand}:PRESS");
                }
            }
        }
        #endregion

        private void SendCommand(string command)
        {
            try
            {
                if (stream != null && client != null && client.Connected)
                {
                    byte[] data = Encoding.UTF8.GetBytes(command);
                    stream.Write(data, 0, data.Length);
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Sent: {command}\r\n");
                }
            }
            catch (Exception ex)
            {
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Send error: {ex.Message}\r\n");
            }
        }

        private void BtnConnect_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServerIP?.Text))
            {
                MessageBox.Show("Please enter a server IP address", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                client = new TcpClient();
                client.Connect(txtServerIP.Text, port);
                stream = client.GetStream();

                isConnected = true;

                receiveThread = new Thread(ReceiveScreenUpdates);
                receiveThread.Start();

                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Connected to {txtServerIP.Text}\r\n");
                
                if (lblStatus != null)
                {
                    lblStatus.Text = "Status: Connected";
                    lblStatus.ForeColor = Color.Green;
                }
                
                if (btnConnect != null) btnConnect.Enabled = false;
                if (btnDisconnect != null) btnDisconnect.Enabled = true;
                if (txtServerIP != null) txtServerIP.Enabled = false;
                if (panelControl != null) panelControl.Enabled = controlMode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Connection failed: {ex.Message}\r\n");
            }
        }

        private void ReceiveScreenUpdates()
        {
            try
            {
                while (isConnected && client != null && client.Connected && stream != null)
                {
                    byte[] sizeBytes = new byte[4];
                    int bytesRead = stream.Read(sizeBytes, 0, 4);
                    
                    if (bytesRead != 4) break;
                    
                    int imageSize = BitConverter.ToInt32(sizeBytes, 0);
                    
                    byte[] imageData = new byte[imageSize];
                    int totalRead = 0;
                    
                    while (totalRead < imageSize)
                    {
                        int read = stream.Read(imageData, totalRead, imageSize - totalRead);
                        if (read == 0) break;
                        totalRead += read;
                    }

                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        Image receivedImage = Image.FromStream(ms);
                        
                        this.Invoke(new Action(() =>
                        {
                            if (picRemoteScreen != null)
                            {
                                if (picRemoteScreen.Image != null)
                                {
                                    picRemoteScreen.Image.Dispose();
                                }
                                picRemoteScreen.Image = new Bitmap(receivedImage);
                                picRemoteScreen.Refresh();
                            }
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Error: {ex.Message}\r\n");
                }));
            }
            finally
            {
                this.Invoke(new Action(() =>
                {
                    txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Disconnected from server\r\n");
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Status: Disconnected";
                        lblStatus.ForeColor = Color.Red;
                    }
                    if (btnConnect != null) btnConnect.Enabled = true;
                    if (btnDisconnect != null) btnDisconnect.Enabled = false;
                    if (txtServerIP != null) txtServerIP.Enabled = true;
                    if (panelControl != null) panelControl.Enabled = false;
                    
                    if (picRemoteScreen?.Image != null)
                    {
                        picRemoteScreen.Image.Dispose();
                        picRemoteScreen.Image = null;
                    }
                }));
            }
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            Disconnect();
        }

        private void Disconnect()
        {
            isConnected = false;
            
            try { stream?.Close(); } catch { }
            try { client?.Close(); } catch { }
            
            if (lblStatus != null)
            {
                lblStatus.Text = "Status: Disconnected";
                lblStatus.ForeColor = Color.Red;
            }
            if (btnConnect != null) btnConnect.Enabled = true;
            if (btnDisconnect != null) btnDisconnect.Enabled = false;
            if (txtServerIP != null) txtServerIP.Enabled = true;
            if (panelControl != null) panelControl.Enabled = false;
            txtLog?.AppendText($"[{DateTime.Now:HH:mm:ss}] Disconnected\r\n");
            
            if (picRemoteScreen?.Image != null)
            {
                picRemoteScreen.Image.Dispose();
                picRemoteScreen.Image = null;
            }
        }

        private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Disconnect();
        }
    }
}