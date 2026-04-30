namespace WinFormsApp4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblIp = new Label();
            txtIp = new TextBox();
            btnConnect = new Button();
            btnListen = new Button();
            txtLog = new TextBox();
            lblMessage = new Label();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblNickname = new Label();
            txtNickname = new TextBox();
            btnDisconnect = new Button();
            lblKey = new Label();
            txtKey = new TextBox();
            btnSelectFile = new Button();
            txtFileName = new TextBox();
            SuspendLayout();
            // 
            // lblIp
            // 
            lblIp.AutoSize = true;
            lblIp.Location = new Point(161, 15);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(60, 15);
            lblIp.TabIndex = 2;
            lblIp.Text = "상대방 IP:";
            // 
            // txtIp
            // 
            txtIp.Location = new Point(227, 12);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(100, 23);
            txtIp.TabIndex = 3;
            txtIp.Text = "127.0.0.1";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(333, 11);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "접속";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnListen
            // 
            btnListen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnListen.Location = new Point(416, 11);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(75, 23);
            btnListen.TabIndex = 5;
            btnListen.Text = "연결 대기";
            btnListen.UseVisualStyleBackColor = true;
            btnListen.Click += btnListen_Click;
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Location = new Point(12, 100);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(560, 221);
            txtLog.TabIndex = 10;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(12, 335);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(46, 15);
            lblMessage.TabIndex = 11;
            lblMessage.Text = "메시지:";
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(64, 332);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(427, 23);
            txtMessage.TabIndex = 12;
            txtMessage.KeyDown += txtMessage_KeyDown;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Location = new Point(497, 332);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 13;
            btnSend.Text = "전송";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // lblNickname
            // 
            lblNickname.AutoSize = true;
            lblNickname.Location = new Point(12, 15);
            lblNickname.Name = "lblNickname";
            lblNickname.Size = new Size(46, 15);
            lblNickname.TabIndex = 0;
            lblNickname.Text = "닉네임:";
            // 
            // txtNickname
            // 
            txtNickname.Location = new Point(64, 12);
            txtNickname.Name = "txtNickname";
            txtNickname.Size = new Size(80, 23);
            txtNickname.TabIndex = 1;
            txtNickname.Text = "User1";
            // 
            // btnDisconnect
            // 
            btnDisconnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(497, 11);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(75, 23);
            btnDisconnect.TabIndex = 6;
            btnDisconnect.Text = "종료";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, 44);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(60, 15);
            lblKey.TabIndex = 7;
            lblKey.Text = "보안 키:";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(78, 41);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(163, 23);
            txtKey.TabIndex = 8;
            txtKey.Text = "SecureShare123!";
            txtKey.UseSystemPasswordChar = true;
            // 
            // btnSelectFile
            // 
            btnSelectFile.Location = new Point(12, 70);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(75, 23);
            btnSelectFile.TabIndex = 14;
            btnSelectFile.Text = "파일 선택";
            btnSelectFile.UseVisualStyleBackColor = true;
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // txtFileName
            // 
            txtFileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFileName.Location = new Point(93, 70);
            txtFileName.Name = "txtFileName";
            txtFileName.ReadOnly = true;
            txtFileName.Size = new Size(479, 23);
            txtFileName.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 361);
            Controls.Add(txtFileName);
            Controls.Add(btnSelectFile);
            Controls.Add(txtKey);
            Controls.Add(lblKey);
            Controls.Add(btnDisconnect);
            Controls.Add(txtNickname);
            Controls.Add(lblNickname);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lblMessage);
            Controls.Add(txtLog);
            Controls.Add(btnListen);
            Controls.Add(btnConnect);
            Controls.Add(txtIp);
            Controls.Add(lblIp);
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TCP 채팅 프로그램";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnListen;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblNickname;
        private System.Windows.Forms.TextBox txtNickname;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.TextBox txtFileName;
    }
}
