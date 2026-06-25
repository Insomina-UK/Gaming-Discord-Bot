namespace GamingDiscordBot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtToken;
        private TextBox txtPrefix;
        private Button btnStart;
        private Button btnStop;
        private Button btnSave;
        private Label lblStatus;
        private Label lblServers;
        private Label lblUsers;
        private ListBox lstConsole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtToken = new TextBox();
            txtPrefix = new TextBox();
            btnStart = new Button();
            btnStop = new Button();
            btnSave = new Button();
            lblStatus = new Label();
            lblServers = new Label();
            lblUsers = new Label();
            lstConsole = new ListBox();
            title = new Label();
            tokenLbl = new Label();
            prefixLbl = new Label();
            consoleLbl = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtToken
            // 
            txtToken.Location = new Point(25, 118);
            txtToken.Name = "txtToken";
            txtToken.PasswordChar = '●';
            txtToken.Size = new Size(520, 23);
            txtToken.TabIndex = 2;
            // 
            // txtPrefix
            // 
            txtPrefix.Location = new Point(570, 118);
            txtPrefix.Name = "txtPrefix";
            txtPrefix.Size = new Size(80, 23);
            txtPrefix.TabIndex = 4;
            txtPrefix.Text = "!";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(35, 150, 80);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(25, 170);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(140, 40);
            btnStart.TabIndex = 6;
            btnStart.Text = "Start Bot";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(180, 40, 40);
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.ForeColor = Color.White;
            btnStop.Location = new Point(180, 170);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(140, 40);
            btnStop.TabIndex = 7;
            btnStop.Text = "Stop Bot";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(680, 116);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 32);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save Config";
            btnSave.Click += btnSave_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(100, 23);
            lblStatus.TabIndex = 0;
            // 
            // lblServers
            // 
            lblServers.Location = new Point(0, 0);
            lblServers.Name = "lblServers";
            lblServers.Size = new Size(100, 23);
            lblServers.TabIndex = 0;
            // 
            // lblUsers
            // 
            lblUsers.Location = new Point(0, 0);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(100, 23);
            lblUsers.TabIndex = 0;
            // 
            // lstConsole
            // 
            lstConsole.BackColor = Color.FromArgb(25, 25, 32);
            lstConsole.BorderStyle = BorderStyle.FixedSingle;
            lstConsole.ForeColor = Color.White;
            lstConsole.Location = new Point(25, 370);
            lstConsole.Name = "lstConsole";
            lstConsole.Size = new Size(830, 152);
            lstConsole.TabIndex = 9;
            // 
            // title
            // 
            title.Location = new Point(0, 0);
            title.Name = "title";
            title.Size = new Size(100, 23);
            title.TabIndex = 0;
            // 
            // tokenLbl
            // 
            tokenLbl.Location = new Point(0, 0);
            tokenLbl.Name = "tokenLbl";
            tokenLbl.Size = new Size(100, 23);
            tokenLbl.TabIndex = 1;
            // 
            // prefixLbl
            // 
            prefixLbl.Location = new Point(0, 0);
            prefixLbl.Name = "prefixLbl";
            prefixLbl.Size = new Size(100, 23);
            prefixLbl.TabIndex = 3;
            // 
            // consoleLbl
            // 
            consoleLbl.Location = new Point(0, 0);
            consoleLbl.Name = "consoleLbl";
            consoleLbl.Size = new Size(100, 23);
            consoleLbl.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(326, 170);
            button1.Name = "button1";
            button1.Size = new Size(150, 40);
            button1.TabIndex = 10;
            button1.Text = "Modules";
            button1.Click += button1_Click;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(15, 15, 20);
            ClientSize = new Size(900, 560);
            Controls.Add(button1);
            Controls.Add(title);
            Controls.Add(tokenLbl);
            Controls.Add(txtToken);
            Controls.Add(prefixLbl);
            Controls.Add(txtPrefix);
            Controls.Add(btnSave);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(consoleLbl);
            Controls.Add(lstConsole);
            ForeColor = Color.White;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gaming Discord Bot Control Panel";
            ResumeLayout(false);
            PerformLayout();
        }

        private static (Panel panel, Label value) CreateStatBox(string title, string value, int x, int y)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 80),
                BackColor = Color.FromArgb(25, 25, 32)
            };

            var titleLbl = new Label
            {
                Text = title,
                Location = new Point(15, 10),
                Size = new Size(170, 25),
                ForeColor = Color.Gray
            };

            var valueLbl = new Label
            {
                Text = value,
                Location = new Point(15, 35),
                Size = new Size(170, 35),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };

            panel.Controls.Add(titleLbl);
            panel.Controls.Add(valueLbl);

            return (panel, valueLbl);
        }
        private Label title;
        private Label tokenLbl;
        private Label prefixLbl;
        private Label consoleLbl;
        private Button button1;
    }
}