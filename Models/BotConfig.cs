namespace GamingDiscordBot.Models
{
    public class BotConfig
    {
        public string Token { get; set; } = "";
        public string Prefix { get; set; } = "!";
        public ulong LogChannelId { get; set; }
    }
}