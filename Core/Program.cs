namespace SolidBot
{
    using Discord;
    using Discord.Commands;
    using Discord.WebSocket;
    using Microsoft.Extensions.DependencyInjection;
    using Newtonsoft.Json.Linq;
    using System.Reflection;

    public class Program
    {
        private static DiscordSocketClient Client;
        private static CommandService Commands;
        private static IServiceProvider ServiceProvider;

        public static async Task Main(string[] args)
        {
            Client = new DiscordSocketClient(new DiscordSocketConfig
            {
                MessageCacheSize = 50, // Save the last 50 messages
                AlwaysDownloadUsers = true, // 
            });
            Client.Log += Log;

            Commands = new CommandService(new CommandServiceConfig
            {
                LogLevel = LogSeverity.Info,
                CaseSensitiveCommands = false,
            });
            Commands.Log += Log;

            ServiceProvider = ConfigureServices();
            await InitializeCommands();

            JObject config = Functions.GetConfig();
            config.TryGetValue("token", out JToken jsonToken);
            await Client.LoginAsync(TokenType.Bot, jsonToken.ToString());
            await Client.StartAsync();

            // Run the bot forever
            await Task.Delay(Timeout.Infinite);
        }

        /// <summary>
        /// Gather the collection of service classes.
        /// </summary>
        /// <returns></returns>
        private static IServiceProvider ConfigureServices()
        {
            var map = new ServiceCollection()
                .AddSingleton(new CommandHandler());

            return map.BuildServiceProvider();
        }

        /// <summary>
        /// Gather Modules to handle commands.
        /// </summary>
        private static async Task InitializeCommands()
        {
            await Commands.AddModulesAsync(Assembly.GetEntryAssembly(), ServiceProvider);
        }

        /// <summary>
        /// Log incoming message to the console and logfile.
        /// </summary>
        /// <param name="message">Incoming message object.</param>
        /// <returns>Completed Task.</returns>
        private static Task Log(LogMessage message)
        {
            string logMessage = $"{DateTime.Now,-20} [{message.Severity,8}] {message.Source}: {message.Message} {message.Exception}";
            string logfilePath = $"{AppDomain.CurrentDomain.BaseDirectory}\\Logs\\{DateTime.Now.Year}_{DateTime.Now.Month}_{DateTime.Now.Day}.log";

            // Log to file
            using (StreamWriter streamWriter = File.AppendText(logfilePath)) { streamWriter.WriteLine(logMessage); }

            // Print to terminal
            switch (message.Severity)
            {
                case LogSeverity.Critical:
                case LogSeverity.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LogSeverity.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case LogSeverity.Info:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case LogSeverity.Verbose:
                case LogSeverity.Debug:
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
            }
            Console.WriteLine(logMessage);
            Console.ResetColor();

            return Task.CompletedTask;
        }
    }
}