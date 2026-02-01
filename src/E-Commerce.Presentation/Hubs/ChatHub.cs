using Microsoft.AspNetCore.SignalR;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Presentation.Hubs
{
    public class ChatHub : Hub
    {
        // In-memory, KHÔNG DB
        private static readonly List<Chat> _chats = new();

        public async Task SendChat(string sender, string content)
        {
            var chat = new Chat
            {
                Sender = sender,
                Content = content
            };

            _chats.Add(chat);

            await Clients.All.SendAsync("ReceiveChat", chat);
        }

        public async Task GetHistory()
        {
            await Clients.Caller.SendAsync("LoadHistory", _chats);
        }
    }
}
