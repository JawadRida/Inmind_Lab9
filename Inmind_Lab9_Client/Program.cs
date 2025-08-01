using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("💬 Inmind_Lab9 - Live Chat Client");
Console.WriteLine("Type 'exit' to leave the chat.\n");

Console.Write("Enter your name: ");
string user = Console.ReadLine()?.Trim();
if (string.IsNullOrEmpty(user)) user = "Anonymous";

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5048/chathub")
    .WithAutomaticReconnect() 
    .Build();

connection.On<string, string>("ReceiveMessage", (sender, message) =>
{
    Console.WriteLine($"\n[{sender}]: {message}");
});

connection.Reconnecting += ex =>
{
    Console.WriteLine("📶 Connection lost... reconnecting...");
    return Task.CompletedTask;
};

connection.Reconnected += id =>
{
    Console.WriteLine("Reconnected!");
    return Task.CompletedTask;
};

try
{
    await connection.StartAsync();
    Console.WriteLine("\nConnected to chat server! You can now send messages.\n");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to connect: {ex.Message}");
    Console.WriteLine("Make sure the ChatServer is running and URL is correct.");
    Console.ReadKey();
    return;
}

while (true)
{
    Console.Write("> ");
    string? message = Console.ReadLine();

    if (message?.ToLower() == "exit")
    {
        break;
    }

    if (!string.IsNullOrWhiteSpace(message))
    {
        try
        {
            await connection.InvokeAsync("SendMessage", user, message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Send failed: {ex.Message}");
        }
    }
}

await connection.StopAsync();
Console.WriteLine("\nDisconnected. Goodbye!");