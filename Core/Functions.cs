namespace SolidBot
{
    using Newtonsoft.Json.Linq;
    using Newtonsoft.Json;
    using Discord.WebSocket;

    public static class Functions
    {
        /// <summary>
        /// Gets the URL for a member's avatar.
        /// </summary>
        /// <param name="user">User.</param>
        /// <param name="size">Size of the avatar.</param>
        /// <returns>URL of the member's avatar.</returns>
        public static string GetAvatarUrl(SocketUser user, ushort size = 1024)
        {
            // Get user avatar and resize it. If the user has no avatar, get the default Discord avatar.
            return user.GetAvatarUrl(size: size) ?? user.GetDefaultAvatarUrl();
        }

        /// <summary>
        /// Gets JSON Config file.
        /// </summary>
        /// <returns>JSON object representing the file.</returns>
        public static JObject GetConfig()
        {
            // Get the config file.
            using StreamReader configJson = new StreamReader($"{AppDomain.CurrentDomain.BaseDirectory}Config.json");
            return (JObject)JsonConvert.DeserializeObject(configJson.ReadToEnd());
        }
    }
}
