namespace SolidBot
{
    using Discord;
    using Discord.Commands;
    using Discord.WebSocket;
    using System.Reflection;

    public class CommandHandler
    {
        private readonly DiscordSocketClient Client;
        private readonly CommandService Commands;

        public CommandHandler(DiscordSocketClient client, CommandService commands)
        {
            Client = client;
            Commands = commands;
        }

        public async Task InstallCommandsAsync()
        {
            Client.MessageReceived += HandleCommandAsync;
            Client.SlashCommandExecuted += HandleSlashCommandAsync;

            await Commands.AddModulesAsync(Assembly.GetEntryAssembly(), null);
        }

        private async Task HandleCommandAsync(SocketMessage messageParam)
        {
            // Don't process the command if it was a system message
            var message = messageParam as SocketUserMessage;
            if (message == null || message.Author.IsBot || message.Channel is IDMChannel) return;

            int argPos = 0;
        }
    }
}
