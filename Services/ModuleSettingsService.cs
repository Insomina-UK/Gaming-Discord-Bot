using GamingDiscordBot.Models;
using Newtonsoft.Json;

namespace GamingDiscordBot.Services
{
    public class ModuleSettingsService
    {
        private readonly string _path = "Data/modules.json";

        public ModuleSettings Load()
        {
            Directory.CreateDirectory("Data");

            if (!File.Exists(_path))
            {
                var settings = new ModuleSettings();
                Save(settings);
                return settings;
            }

            return JsonConvert.DeserializeObject<ModuleSettings>(File.ReadAllText(_path)) ?? new ModuleSettings();
        }

        public void Save(ModuleSettings settings)
        {
            Directory.CreateDirectory("Data");
            File.WriteAllText(_path, JsonConvert.SerializeObject(settings, Formatting.Indented));
        }
    }
}