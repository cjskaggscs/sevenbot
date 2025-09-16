namespace SolidBot
{
    using Discord.Commands;
    using Discord.Interactions;

    public class SlashCommandModules : InteractionModuleBase
    {
        [SlashCommand("Hello", "Say hello to the bot.")]
        public async Task Hello() => await ReplyAsync($"Hello there, **{Context.User.Username}**!");
    }
}
