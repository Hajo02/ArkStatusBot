using Discord;
using Discord.WebSocket;
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

class Program
{
    private static DiscordSocketClient _client;
    private static readonly string _serverIP = "99.93.7.39";

    static async Task Main(string[] args)
    {
        Console.WriteLine("🚀 ARK Status Bot - FIXED INTENTS");

        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged
                          | GatewayIntents.GuildMembers
                          | GatewayIntents.GuildPresences
                          | GatewayIntents.MessageContent  // ← KLÍČOVÉ!
        });

        _client.Log += async (msg) =>
            Console.WriteLine($"[{msg.Severity}] {msg.Message}");

        _client.Ready += ClientReady;
        _client.MessageReceived += HandleMessage;

        await _client.LoginAsync(TokenType.Bot, "MTQ2ODIxMTkzMzM0NDk2MDY2OA.GVYTzp.IJWY3whfcM3DiXz4FspfMCA2ZVhj2Cp_n_ZT6k");
        await _client.StartAsync();

        await Task.Delay(-1);
    }

    static async Task ClientReady()
    {
        Console.WriteLine("✅ BOT READY!");
        Console.WriteLine($"📡 {_client.Guilds.First().Name}");
    }

    static async Task HandleMessage(SocketMessage message)
    {
        if (message.Author.IsBot) return;
        if (message.Content == "!status")
        {
            bool isOnline = PingServer(_serverIP, 7777);
            await message.Channel.SendMessageAsync(
                $"🦕 **ARK kluy13ix** | {(isOnline ? "🟢 ONLINE" : "🔴 OFFLINE")} | **99.93.7.39:7777**");
        }
    }

    static bool PingServer(string ip, int port)
    {
        try
        {
            using var client = new TcpClient();
            client.ReceiveTimeout = 3000;
            client.Connect(ip, port);
            return true;
        }
        catch { return false; }
    }
}
