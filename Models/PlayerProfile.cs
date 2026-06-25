namespace GamingDiscordBot.Models
{
    public class PlayerProfile
    {
        public ulong UserId { get; set; }
        public string Username { get; set; } = "";
        public int XP { get; set; }
        public int Level { get; set; } = 1;
        public string MainGame { get; set; } = "Not set";
        public string Platform { get; set; } = "Not set";
    }
}