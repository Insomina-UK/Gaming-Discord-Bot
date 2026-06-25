using Discord;
using Discord.WebSocket;
using GamingDiscordBot.Services;

namespace GamingDiscordBot.Bot
{
    public class BotService
    {
        private DiscordSocketClient? _client;

        private readonly ProfileService _profiles = new();
        private readonly ModuleSettingsService _moduleService = new();

        public bool IsRunning { get; private set; }

        public int ServerCount => _client?.Guilds.Count ?? 0;
        public int UserCount => _client?.Guilds.Sum(x => x.MemberCount) ?? 0;

        public event Action<string>? OnLog;

        public async Task StartAsync(string token)
        {
            if (IsRunning)
                return;

            var config = new DiscordSocketConfig
            {
                GatewayIntents =
                    GatewayIntents.Guilds |
                    GatewayIntents.GuildMessages |
                    GatewayIntents.MessageContent |
                    GatewayIntents.GuildMembers
            };

            _client = new DiscordSocketClient(config);

            _client.Log += LogAsync;
            _client.Ready += ReadyAsync;
            _client.MessageReceived += MessageReceivedAsync;
            _client.SlashCommandExecuted += SlashCommandExecutedAsync;

            await _client.LoginAsync(TokenType.Bot, token);
            await _client.StartAsync();

            IsRunning = true;
            Log("Bot is starting...");
        }

        public async Task StopAsync()
        {
            if (_client == null)
                return;

            await _client.StopAsync();
            await _client.LogoutAsync();

            IsRunning = false;
            Log("Bot stopped.");
        }

        private async Task ReadyAsync()
        {
            Log($"Bot online as {_client?.CurrentUser.Username}");
            Log($"Servers: {ServerCount}");
            Log($"Users: {UserCount}");

            await RegisterSlashCommandsAsync();
        }

        private async Task RegisterSlashCommandsAsync()
        {
            if (_client == null)
                return;

            var profile = new SlashCommandBuilder()
                .WithName("profile")
                .WithDescription("View your gaming profile");

            var rank = new SlashCommandBuilder()
                .WithName("rank")
                .WithDescription("View your XP and level");

            var leaderboard = new SlashCommandBuilder()
                .WithName("leaderboard")
                .WithDescription("View the top 10 players");

            var lfg = new SlashCommandBuilder()
                .WithName("lfg")
                .WithDescription("Post a looking-for-group message")
                .AddOption("game", ApplicationCommandOptionType.String, "Game name", true)
                .AddOption("players", ApplicationCommandOptionType.Integer, "Players needed", true)
                .AddOption("mode", ApplicationCommandOptionType.String, "Game mode", false);

            var setgame = new SlashCommandBuilder()
                .WithName("setgame")
                .WithDescription("Set your main game")
                .AddOption("game", ApplicationCommandOptionType.String, "Your main game", true);

            var setplatform = new SlashCommandBuilder()
                .WithName("setplatform")
                .WithDescription("Set your gaming platform")
                .AddOption("platform", ApplicationCommandOptionType.String, "PC, Xbox, PlayStation, Switch, Mobile", true);

            foreach (var guild in _client.Guilds)
            {
                await guild.CreateApplicationCommandAsync(profile.Build());
                await guild.CreateApplicationCommandAsync(rank.Build());
                await guild.CreateApplicationCommandAsync(leaderboard.Build());
                await guild.CreateApplicationCommandAsync(lfg.Build());
                await guild.CreateApplicationCommandAsync(setgame.Build());
                await guild.CreateApplicationCommandAsync(setplatform.Build());
            }

            Log("Slash commands registered.");
        }

        private async Task SlashCommandExecutedAsync(SocketSlashCommand command)
        {
            try
            {
                switch (command.CommandName)
                {
                    case "profile":
                        await HandleProfile(command);
                        break;

                    case "rank":
                        await HandleRank(command);
                        break;

                    case "leaderboard":
                        await HandleLeaderboard(command);
                        break;

                    case "lfg":
                        await HandleLfg(command);
                        break;

                    case "setgame":
                        await HandleSetGame(command);
                        break;

                    case "setplatform":
                        await HandleSetPlatform(command);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log($"Slash command error: {ex.Message}");

                if (!command.HasResponded)
                    await command.RespondAsync("❌ Something went wrong running that command.", ephemeral: true);
            }
        }

        private async Task HandleProfile(SocketSlashCommand command)
        {
            if (!_moduleService.Load().ProfilesEnabled)
            {
                await command.RespondAsync("❌ Profiles module is disabled.", ephemeral: true);
                return;
            }

            var p = _profiles.GetOrCreate(command.User.Id, command.User.Username);

            var embed = new EmbedBuilder()
                .WithTitle($"🎮 {command.User.Username}'s Gaming Profile")
                .WithColor(Discord.Color.Blue)
                .AddField("Level", p.Level, true)
                .AddField("XP", p.XP, true)
                .AddField("Main Game", p.MainGame, true)
                .AddField("Platform", p.Platform, true)
                .WithThumbnailUrl(command.User.GetAvatarUrl() ?? command.User.GetDefaultAvatarUrl())
                .Build();

            await command.RespondAsync(embed: embed);
        }

        private async Task HandleRank(SocketSlashCommand command)
        {
            if (!_moduleService.Load().LevelingEnabled)
            {
                await command.RespondAsync("❌ Leveling module is disabled.", ephemeral: true);
                return;
            }

            var p = _profiles.GetOrCreate(command.User.Id, command.User.Username);

            await command.RespondAsync(
                $"🏆 **{command.User.Username}** is level **{p.Level}** with **{p.XP} XP**.");
        }

        private async Task HandleLeaderboard(SocketSlashCommand command)
        {
            if (!_moduleService.Load().LevelingEnabled)
            {
                await command.RespondAsync("❌ Leveling module is disabled.", ephemeral: true);
                return;
            }

            var top = _profiles.Leaderboard();

            if (top.Count == 0)
            {
                await command.RespondAsync("No leaderboard data yet.");
                return;
            }

            var desc = "";

            for (int i = 0; i < top.Count; i++)
            {
                desc += $"**#{i + 1}** {top[i].Username} — Level {top[i].Level} / {top[i].XP} XP\n";
            }

            var embed = new EmbedBuilder()
                .WithTitle("🏆 Gaming Leaderboard")
                .WithDescription(desc)
                .WithColor(Discord.Color.Gold)
                .Build();

            await command.RespondAsync(embed: embed);
        }

        private async Task HandleLfg(SocketSlashCommand command)
        {
            if (!_moduleService.Load().LfgEnabled)
            {
                await command.RespondAsync("❌ LFG module is disabled.", ephemeral: true);
                return;
            }

            var game = command.Data.Options.First(x => x.Name == "game").Value.ToString();
            var players = command.Data.Options.First(x => x.Name == "players").Value.ToString();
            var mode = command.Data.Options.FirstOrDefault(x => x.Name == "mode")?.Value?.ToString() ?? "Any";

            var embed = new EmbedBuilder()
                .WithTitle("🎯 Looking For Group")
                .WithColor(Discord.Color.Green)
                .AddField("Player", command.User.Mention, true)
                .AddField("Game", game, true)
                .AddField("Players Needed", players, true)
                .AddField("Mode", mode, true)
                .WithFooter("Reply if you want to join.")
                .Build();

            await command.RespondAsync(embed: embed);
        }

        private async Task HandleSetGame(SocketSlashCommand command)
        {
            if (!_moduleService.Load().ProfilesEnabled)
            {
                await command.RespondAsync("❌ Profiles module is disabled.", ephemeral: true);
                return;
            }

            var game = command.Data.Options.First(x => x.Name == "game").Value.ToString() ?? "Not set";

            _profiles.SetGame(command.User.Id, command.User.Username, game);

            await command.RespondAsync($"✅ Your main game is now **{game}**.", ephemeral: true);
        }

        private async Task HandleSetPlatform(SocketSlashCommand command)
        {
            if (!_moduleService.Load().ProfilesEnabled)
            {
                await command.RespondAsync("❌ Profiles module is disabled.", ephemeral: true);
                return;
            }

            var platform = command.Data.Options.First(x => x.Name == "platform").Value.ToString() ?? "Not set";

            _profiles.SetPlatform(command.User.Id, command.User.Username, platform);

            await command.RespondAsync($"✅ Your platform is now **{platform}**.", ephemeral: true);
        }

        private async Task MessageReceivedAsync(SocketMessage message)
        {
            if (message.Author.IsBot)
                return;

            var modules = _moduleService.Load();

            if (modules.LevelingEnabled)
            {
                _profiles.AddXp(message.Author.Id, message.Author.Username, 10);
            }

            if (message.Content.Equals("!ping", StringComparison.OrdinalIgnoreCase))
            {
                await message.Channel.SendMessageAsync("🏓 Pong!");
            }

            if (message.Content.Equals("!modules", StringComparison.OrdinalIgnoreCase))
            {
                await message.Channel.SendMessageAsync(
                    $"**Modules**\n" +
                    $"Profiles: `{modules.ProfilesEnabled}`\n" +
                    $"Leveling: `{modules.LevelingEnabled}`\n" +
                    $"LFG: `{modules.LfgEnabled}`\n" +
                    $"Giveaways: `{modules.GiveawaysEnabled}`\n" +
                    $"Moderation: `{modules.ModerationEnabled}`");
            }
        }

        private Task LogAsync(LogMessage msg)
        {
            Log(msg.ToString());
            return Task.CompletedTask;
        }

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}