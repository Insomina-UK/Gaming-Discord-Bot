using GamingDiscordBot.Models;
using Newtonsoft.Json;

namespace GamingDiscordBot.Services
{
    public class ProfileService
    {
        private readonly string _path = "Data/profiles.json";
        private readonly List<PlayerProfile> _profiles;

        public ProfileService()
        {
            Directory.CreateDirectory("Data");

            if (!File.Exists(_path))
                File.WriteAllText(_path, "[]");

            _profiles = JsonConvert.DeserializeObject<List<PlayerProfile>>(File.ReadAllText(_path)) ?? new();
        }

        public PlayerProfile GetOrCreate(ulong userId, string username)
        {
            var profile = _profiles.FirstOrDefault(x => x.UserId == userId);

            if (profile == null)
            {
                profile = new PlayerProfile
                {
                    UserId = userId,
                    Username = username
                };

                _profiles.Add(profile);
                Save();
            }

            return profile;
        }

        public PlayerProfile AddXp(ulong userId, string username, int amount)
        {
            var profile = GetOrCreate(userId, username);

            profile.XP += amount;

            var required = profile.Level * 100;

            if (profile.XP >= required)
            {
                profile.XP -= required;
                profile.Level++;
            }

            Save();
            return profile;
        }

        public List<PlayerProfile> Leaderboard()
        {
            return _profiles
                .OrderByDescending(x => x.Level)
                .ThenByDescending(x => x.XP)
                .Take(10)
                .ToList();
        }

        public void SetGame(ulong userId, string username, string game)
        {
            var profile = GetOrCreate(userId, username);
            profile.MainGame = game;
            Save();
        }

        public void SetPlatform(ulong userId, string username, string platform)
        {
            var profile = GetOrCreate(userId, username);
            profile.Platform = platform;
            Save();
        }

        private void Save()
        {
            File.WriteAllText(_path, JsonConvert.SerializeObject(_profiles, Formatting.Indented));
        }
    }
}