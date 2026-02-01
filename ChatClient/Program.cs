using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.SignalR.Client;
using System;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5000/chat")
    .WithAutomaticReconnect()
    .Build();

connection.On<Chat>("ReceiveChat", chat =>
{
    Console.WriteLine($"[{chat.Time:HH:mm}] {chat.Sender}: {chat.Content}");
});

connection.On<List<Chat>>("LoadHistory", chats =>
{
    Console.WriteLine("=== HISTORY ===");
    foreach (var c in chats)
        Console.WriteLine($"{c.Sender}: {c.Content}");
});

await connection.StartAsync();
await connection.InvokeAsync("GetHistory");

Console.Write("Your name: ");
var name = Console.ReadLine();

while (true)
{
    var text = Console.ReadLine();
    await connection.InvokeAsync("SendChat", name, text);
}
