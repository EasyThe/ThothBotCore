using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace ThothBotCore.Discord.Entities
{
    class Credentials
    {
        private const string configFolder = "Config";
        private const string configFile = "Config.json";

        public static BotConfig botConfig;

        public static BotConfig GetConfig()
        {
            return botConfig ?? throw new Exception("Config not initialized");
        }

        static Credentials()
        {
            LoadConfig();
        }

        private static void LoadConfig()
        {
            string path = Path.Combine(configFolder, configFile);
            botConfig = new BotConfig();

            // Optional local-development fallback. Docker uses environment variables.
            if (File.Exists(path))
            {
                JsonConvert.PopulateObject(File.ReadAllText(path), botConfig);
            }

            ApplyEnvironmentVariables(botConfig);
            Validate(botConfig, path);
        }

        private static void ApplyEnvironmentVariables(BotConfig config)
        {
            SetString("BOT_TOKEN", value => config.Token = value);
            SetString("HIREZ_DEV_ID", value => config.devId = value);
            SetString("MONGODB_URL", value => config.MongoDbURL = value);
            SetString("SENTRY_DSN", value => config.Sentry = value);
            SetString("HIREZ_AUTH_KEY", value => config.authKey = value);
            SetString("CHALLONGE_KEY", value => config.challongeKey = value);
            SetString("TRELLO_KEY", value => config.trelloKey = value);
            SetString("TRELLO_TOKEN", value => config.trelloToken = value);
            SetString("PREFIX", value => config.prefix = value);
            SetString("SET_GAME", value => config.setGame = value);
            SetString("BOTS_API", value => config.botsAPI = value);
            SetString("DBL_API", value => config.dblAPI = value);
            SetString("DBGG_API", value => config.dbggAPI = value);
            SetString("BOTS_ON_DISCORD_API", value => config.BotsOnDiscordAPI = value);
            SetString("DISCORD_SERVICES_API", value => config.DiscordServicesAPI = value);
            SetString("DISCORD_LABS_API", value => config.DiscordLabsAPI = value);
            SetString("STATCORD_API", value => config.StatCordAPI = value);
            SetString("GOOGLE_API_KEY", value => config.GoogleAPIKey = value);
            SetString("METRICS_PORT", value => config.MetricsPort = value);

            string debug = Environment.GetEnvironmentVariable("BOT_DEBUG");
            if (debug != null)
            {
                config.Debug = bool.TryParse(debug, out bool parsed)
                    ? parsed
                    : throw new InvalidOperationException("BOT_DEBUG must be 'true' or 'false'.");
            }

            string isDev = Environment.GetEnvironmentVariable("IS_DEV");
            if (isDev != null)
            {
                config.IsDev = int.TryParse(isDev, out int parsed)
                    ? parsed
                    : throw new InvalidOperationException("IS_DEV must be an integer.");
            }
        }

        private static void SetString(string name, Action<string> setter)
        {
            string value = Environment.GetEnvironmentVariable(name);
            if (value != null)
            {
                setter(value);
            }
        }

        private static void Validate(BotConfig config, string localConfigPath)
        {
            var missing = new List<string>();

            if (string.IsNullOrWhiteSpace(config.Token) || config.Token == "TOKEN-HERE")
                missing.Add("BOT_TOKEN");
            if (string.IsNullOrWhiteSpace(config.MongoDbURL) || config.MongoDbURL == "MongoURL")
                missing.Add("MONGODB_URL");

            if (missing.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Missing required configuration: {string.Join(", ", missing)}. " +
                    $"Set the environment variable(s), or provide {localConfigPath} for local development.");
            }
        }

        public static void SaveConfig()
        {
            try
            {
                string path = Path.Combine(configFolder, configFile);

                if (!Directory.Exists(configFolder))
                {
                    Directory.CreateDirectory(configFolder);
                }

                string json = JsonConvert.SerializeObject(botConfig, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Config] Failed to save config.");
                Console.WriteLine(ex.Message);
            }
        }
    }

    public class BotConfig
    {
        public string Token { get; set; } = "TOKEN-HERE";
        public string devId { get; set; } = "HiRezDevID";
        public string MongoDbURL { get; set; } = "MongoURL";
        public string Sentry { get; set; } = "SentryURL";
        public string authKey { get; set; } = "HiRezAuthKey";
        public string challongeKey { get; set; } = "ChallongeKey";
        public string trelloKey { get; set; } = "TrelloKey";
        public string trelloToken { get; set; } = "TrelloToken";
        public string prefix { get; set; } = "!!";
        public string setGame { get; set; } = "!!help";
        public string botsAPI { get; set; } = "DiscordBotsAPIkey";
        public string dblAPI { get; set; } = "DiscordBotListAPIkey";
        public string dbggAPI { get; set; } = "DiscordBotsGGAPIkey";
        public string BotsOnDiscordAPI { get; set; } = "BotsOnDiscordAPIkey";
        public string DiscordServicesAPI { get; set; } = "DiscordServicesAPI";
        public string DiscordLabsAPI { get; set; } = "DiscordLabsAPI";
        public string StatCordAPI { get; set; } = "StatCordAPI";
        public string GoogleAPIKey { get; set; } = "GoogleAPIKey";
        public string MetricsPort { get; set; } = "9284";
        public bool Debug { get; set; } = false;
        public int IsDev { get; set; } = 0;
    }
}
