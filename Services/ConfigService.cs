using GamingDiscordBot.Models;
using Newtonsoft.Json;

namespace GamingDiscordBot.Services
{
    public class ConfigService
    {
        private readonly string _path = "Data/config.json";

        public BotConfig Load()
        {
            Directory.CreateDirectory("Data");

            if (!File.Exists(_path))
            {
                var cfg = new BotConfig();
                Save(cfg);
                return cfg;
            }

            return JsonConvert.DeserializeObject<BotConfig>(File.ReadAllText(_path)) ?? new BotConfig();
        }

        public void Save(BotConfig config)
        {
            Directory.CreateDirectory("Data");
            File.WriteAllText(_path, JsonConvert.SerializeObject(config, Formatting.Indented));
        }
    }
}