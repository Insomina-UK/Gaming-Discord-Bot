using GamingDiscordBot.Models;
using GamingDiscordBot.Services;

namespace GamingDiscordBot
{
    public partial class ModuleManagerForm : Form
    {
        private readonly ModuleSettingsService _service = new();
        private ModuleSettings _settings = new();

        public ModuleManagerForm()
        {
            InitializeComponent();

            _settings = _service.Load();

            chkProfiles.Checked = _settings.ProfilesEnabled;
            chkLeveling.Checked = _settings.LevelingEnabled;
            chkLfg.Checked = _settings.LfgEnabled;
            chkGiveaways.Checked = _settings.GiveawaysEnabled;
            chkModeration.Checked = _settings.ModerationEnabled;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settings.ProfilesEnabled = chkProfiles.Checked;
            _settings.LevelingEnabled = chkLeveling.Checked;
            _settings.LfgEnabled = chkLfg.Checked;
            _settings.GiveawaysEnabled = chkGiveaways.Checked;
            _settings.ModerationEnabled = chkModeration.Checked;

            _service.Save(_settings);

            MessageBox.Show("Module settings saved.");
            Close();
        }
    }
}