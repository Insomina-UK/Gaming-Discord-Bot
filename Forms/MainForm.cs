using GamingDiscordBot.Bot;
using GamingDiscordBot.Models;
using GamingDiscordBot.Services;

namespace GamingDiscordBot
{
    public partial class MainForm : Form
    {
        private readonly BotService _botService = new();
        private readonly ConfigService _configService = new();
        private BotConfig _config = new();

        public MainForm()
        {
            InitializeComponent();

            _config = _configService.Load();
            txtToken.Text = _config.Token;
            txtPrefix.Text = _config.Prefix;

            _botService.OnLog += AddLog;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            _config.Token = txtToken.Text.Trim();
            _config.Prefix = txtPrefix.Text.Trim();

            _configService.Save(_config);

            if (string.IsNullOrWhiteSpace(_config.Token))
            {
                MessageBox.Show("Please enter your bot token.");
                return;
            }

            await _botService.StartAsync(_config.Token);

            lblStatus.Text = "Online";
            lblStatus.ForeColor = Color.LimeGreen;
            UpdateStats();
        }

        private async void btnStop_Click(object sender, EventArgs e)
        {
            await _botService.StopAsync();

            lblStatus.Text = "Offline";
            lblStatus.ForeColor = Color.Red;
            UpdateStats();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _config.Token = txtToken.Text.Trim();
            _config.Prefix = txtPrefix.Text.Trim();

            _configService.Save(_config);
            AddLog("Config saved.");
        }

        private void UpdateStats()
        {
            lblServers.Text = _botService.ServerCount.ToString();
            lblUsers.Text = _botService.UserCount.ToString();
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => AddLog(message));
                return;
            }

            lstConsole.Items.Add(message);
            lstConsole.TopIndex = lstConsole.Items.Count - 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var form = new ModuleManagerForm();
            form.ShowDialog();
        }
    }
}