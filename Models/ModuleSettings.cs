namespace GamingDiscordBot.Models
{
    public class ModuleSettings
    {
        public bool ProfilesEnabled { get; set; } = true;
        public bool LevelingEnabled { get; set; } = true;
        public bool LfgEnabled { get; set; } = true;
        public bool GiveawaysEnabled { get; set; } = true;
        public bool ModerationEnabled { get; set; } = true;
    }
}