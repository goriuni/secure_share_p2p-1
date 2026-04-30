using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp4
{
    // 통신 패킷 구조 정의
    public class SecurePacket
    {
        public string Type { get; set; } = "TEXT"; // TEXT, FILE_INFO, FILE_ACCEPT, FILE_REJECT, FILE_DATA, DISCONNECT
        public string Sender { get; set; } = "";
        public string Data { get; set; } = "";
        public string FileName { get; set; } = "";
        public string Timestamp { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    // AES-256 암호화 헬퍼 클래스
    public static class CryptoHelper
    {
        private static readonly int Iterations = 1000;
        private static readonly int KeySize = 256;

        public static string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText)) return "";
            byte[] salt = new byte[16];
            using var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = deriveBytes.GetBytes(KeySize / 8);
            byte[] iv = deriveBytes.GetBytes(16);
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                cs.Write(plainBytes, 0, plainBytes.Length);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText, string password)
        {
            if (string.IsNullOrEmpty(cipherText)) return "";
            try
            {
                byte[] salt = new byte[16];
                using var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
                byte[] key = deriveBytes.GetBytes(KeySize / 8);
                byte[] iv = deriveBytes.GetBytes(16);
                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
                using var reader = new StreamReader(cs);
                return reader.ReadToEnd();
            }
            catch { return "[복호화 실패]"; }
        }

        public static string EncryptBytes(byte[] data, string password)
        {
            byte[] salt = new byte[16];
            using var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = deriveBytes.GetBytes(KeySize / 8);
            byte[] iv = deriveBytes.GetBytes(16);
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cs.Write(data, 0, data.Length);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static byte[] DecryptBytes(string cipherText, string password)
        {
            byte[] salt = new byte[16];
            using var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = deriveBytes.GetBytes(KeySize / 8);
            byte[] iv = deriveBytes.GetBytes(16);
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var outputMs = new MemoryStream();
            cs.CopyTo(outputMs);
            return outputMs.ToArray();
        }
    }

    public partial class Form1 : Form
    {
        private TcpListener? _listener;
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private bool _isConnected = false;
        private string? _pendingFilePath; // 전송 대기 중인 파일 경로

        public Form1()
        {
            InitializeComponent();
        }

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText(msg + Environment.NewLine)));
            else
                txtLog.AppendText(msg + Environment.NewLine);
        }

        private async void btnListen_Click(object sender, EventArgs e)
        {
            btnListen.Enabled = false; btnConnect.Enabled = false;
            try
            {
                _listener = new TcpListener(IPAddress.Any, 8080);
                _listener.Start();
                Log("서버: 대기 중...");
                _client = await _listener.AcceptTcpClientAsync();
                Log("서버: 연결됨!");
                _listener.Stop();
                await SetupConnectionAndReceive();
            }
            catch (Exception ex) { Log("오류: " + ex.Message); btnListen.Enabled = true; btnConnect.Enabled = true; }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string targetIp = txtIp.Text;
            if (string.IsNullOrWhiteSpace(targetIp)) return;
            btnListen.Enabled = false; btnConnect.Enabled = false;
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(targetIp, 8080);
                Log("클라이언트: 연결됨!");
                await SetupConnectionAndReceive();
            }
            catch (Exception ex) { Log("오류: " + ex.Message); btnListen.Enabled = true; btnConnect.Enabled = true; }
        }

        private async Task SetupConnectionAndReceive()
        {
            if (_client == null) return;
            _isConnected = true;
            this.Invoke(new Action(() => { btnDisconnect.Enabled = true; }));
            NetworkStream stream = _client.GetStream();
            _reader = new StreamReader(stream);
            _writer = new StreamWriter(stream) { AutoFlush = true };
            try
            {
                while (_isConnected)
                {
                    string? json = await _reader.ReadLineAsync();
                    if (json == null) break;
                    var packet = JsonSerializer.Deserialize<SecurePacket>(json);
                    if (packet != null) HandleIncomingPacket(packet);
                }
            }
            catch { Log("시스템: 연결 끊김."); }
            finally { Disconnect(); }
        }

        private async void HandleIncomingPacket(SecurePacket packet)
        {
            string nickname = string.IsNullOrWhiteSpace(txtNickname.Text) ? "익명" : txtNickname.Text;

            switch (packet.Type)
            {
                case "TEXT":
                    string decryptedText = CryptoHelper.Decrypt(packet.Data, txtKey.Text);
                    Log($"[{packet.Sender}] {decryptedText}");
                    break;

                case "FILE_INFO":
                    Log($"[{packet.Sender}] 파일 전송 요청: {packet.FileName}");
                    var result = MessageBox.Show($"{packet.Sender}님이 파일을 보내려고 합니다.\n파일명: {packet.FileName}\n수락하시겠습니까?", "파일 전송 요청", MessageBoxButtons.YesNo);
                    
                    if (result == DialogResult.Yes)
                    {
                        Log("시스템: 파일 전송을 수락했습니다. 데이터 수신 대기 중...");
                        await SendPacket(new SecurePacket { Type = "FILE_ACCEPT", Sender = nickname, FileName = packet.FileName });
                    }
                    else
                    {
                        Log("시스템: 파일 전송을 거절했습니다.");
                        await SendPacket(new SecurePacket { Type = "FILE_REJECT", Sender = nickname, FileName = packet.FileName });
                    }
                    break;

                case "FILE_ACCEPT":
                    Log($"시스템: {packet.Sender}님이 파일 전송을 수락했습니다. 데이터를 암호화하여 전송합니다.");
                    if (!string.IsNullOrEmpty(_pendingFilePath))
                    {
                        await TransmitFileData(_pendingFilePath);
                        _pendingFilePath = null;
                    }
                    break;

                case "FILE_REJECT":
                    Log($"시스템: {packet.Sender}님이 파일 전송을 거절했습니다.");
                    _pendingFilePath = null;
                    break;

                case "FILE_DATA":
                    try
                    {
                        Log($"시스템: 파일 데이터를 수신 중입니다 -> {packet.FileName}");
                        byte[] fileData = CryptoHelper.DecryptBytes(packet.Data, txtKey.Text);
                        string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Received_" + packet.FileName);
                        File.WriteAllBytes(savePath, fileData);
                        Log($"시스템: 파일 수신 및 복호화 완료! 저장 위치: {savePath}");
                    }
                    catch { Log("시스템: 파일 복호화 또는 저장 중 오류가 발생했습니다."); }
                    break;

                case "DISCONNECT":
                    Log("시스템: 상대방이 연결을 종료했습니다.");
                    Disconnect();
                    break;
            }
        }

        private void btnSend_Click(object sender, EventArgs e) => SendMessage();

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendMessage(); e.SuppressKeyPress = true; }
        }

        private async void SendMessage()
        {
            if (!_isConnected || _writer == null) return;
            string nickname = string.IsNullOrWhiteSpace(txtNickname.Text) ? "익명" : txtNickname.Text;
            string msg = txtMessage.Text;
            if (string.IsNullOrWhiteSpace(msg)) return;
            try
            {
                string encryptedData = CryptoHelper.Encrypt(msg, txtKey.Text);
                await SendPacket(new SecurePacket { Type = "TEXT", Sender = nickname, Data = encryptedData });
                Log($"나: {msg}");
                txtMessage.Clear();
            }
            catch (Exception ex) { Log("발신 오류: " + ex.Message); Disconnect(); }
        }

        private async void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (!_isConnected || _writer == null)
            {
                Log("시스템: 연결된 상태가 아닙니다.");
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFileName.Text = ofd.FileName;
                    _pendingFilePath = ofd.FileName;
                    
                    string nickname = string.IsNullOrWhiteSpace(txtNickname.Text) ? "익명" : txtNickname.Text;
                    string fileName = Path.GetFileName(_pendingFilePath);
                    
                    Log($"시스템: {fileName} 파일 전송 요청을 보냈습니다. 상대방의 승인을 기다립니다...");
                    await SendPacket(new SecurePacket { Type = "FILE_INFO", Sender = nickname, FileName = fileName });
                }
            }
        }

        // 실제 파일 데이터 전송 로직
        private async Task TransmitFileData(string filePath)
        {
            try
            {
                string nickname = string.IsNullOrWhiteSpace(txtNickname.Text) ? "익명" : txtNickname.Text;
                string fileName = Path.GetFileName(filePath);
                byte[] fileBytes = File.ReadAllBytes(filePath);

                Log($"시스템: {fileName} 파일을 암호화하여 전송 중...");
                string encryptedFileData = CryptoHelper.EncryptBytes(fileBytes, txtKey.Text);
                
                await SendPacket(new SecurePacket 
                { 
                    Type = "FILE_DATA", 
                    Sender = nickname, 
                    FileName = fileName, 
                    Data = encryptedFileData 
                });

                Log($"시스템: {fileName} 파일 전송 완료!");
            }
            catch (Exception ex)
            {
                Log("파일 전송 오류: " + ex.Message);
            }
        }

        // 공통 패킷 전송 메서드 (Null 체크 포함으로 경고 해결)
        private async Task SendPacket(SecurePacket packet)
        {
            if (_writer != null)
            {
                string json = JsonSerializer.Serialize(packet);
                await _writer.WriteLineAsync(json);
            }
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (_isConnected)
            {
                string nickname = string.IsNullOrWhiteSpace(txtNickname.Text) ? "익명" : txtNickname.Text;
                await SendPacket(new SecurePacket { Type = "DISCONNECT", Sender = nickname });
            }
            Disconnect();
        }

        private void Disconnect()
        {
            if (!_isConnected) return;
            _isConnected = false;
            _reader?.Dispose(); _writer?.Dispose(); _client?.Close(); _listener?.Stop();
            Log("시스템: 초기 상태로 돌아갑니다.");
            this.Invoke(new Action(() => { btnListen.Enabled = true; btnConnect.Enabled = true; btnDisconnect.Enabled = false; }));
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}
