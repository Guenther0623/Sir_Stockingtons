using DSharpPlus;
using DSharpPlus.CommandsNext;
using SirStockingtons.commands;
using SirStockingtons.config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SirStockingtons
{
    

    internal class Program
    {
        // make instance of discord client
        // make a private variable, we dont need to access it within other environments
        // make it static, as we don't need to change any variables or properties once it is initiated
        private static DiscordClient Client { get; set; }

        // same idea for the discord command extension client
        private static CommandsNextExtension Commands {  get; set; }
        
        
        static async Task Main(string[] args)
        {
            var jsonReader = new JSONReader();
            await jsonReader.ReadJSON();

            var discordConfig = new DiscordConfiguration()
            {
                Intents = DiscordIntents.All,
                Token = jsonReader.token,
                TokenType = TokenType.Bot,
                AutoReconnect = true
            };

            Client = new DiscordClient(discordConfig);

            Client.Ready += Client_Ready;

            var commandsConfig = new CommandsNextConfiguration()
            {
                StringPrefixes = new string[] {jsonReader.prefix}
            };

            Commands = Client.UseCommandsNext(commandsConfig);

            Commands.RegisterCommands<MyCommands>();

            await Client.ConnectAsync();
            //Delay of -1 makes the bot run forever (infinitely)
            await Task.Delay(-1);

        }

        private static Task Client_Ready(DiscordClient sender, DSharpPlus.EventArgs.ReadyEventArgs args)
        {
            return Task.CompletedTask;
        }
    }
}
