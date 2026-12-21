using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using CatalogApi.Server.Data;
using CatalogApi.Server.Models;

namespace CatalogApi.Server.Hubs
{
    public class ChatHub : Hub
    {
        private readonly CatalogApiDbContext _context;

        public ChatHub(CatalogApiDbContext context)
        {
            _context = context;
        }

        // Привязываем соединение клиента к группе с его именем (для приватных сообщений)
        public async Task RegisterUser(string userName)
        {
            if (!string.IsNullOrWhiteSpace(userName))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, userName.Trim());
            }
        }

        // Серверный метод №1: обработка сообщения в общий чат
        public async Task SendGeneralMessage(string sender, string text)
        {
            if (string.IsNullOrWhiteSpace(sender) || string.IsNullOrWhiteSpace(text))
                return;

            var message = new ChatMessage
            {
                Sender = sender.Trim(),
                Recipient = null,
                Text = text.Trim(),
                SentAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            var timeStr = message.SentAt.ToLocalTime().ToString("HH:mm:ss");

            // Метод отправки №1: рассылка всем клиентам
            await Clients.All.SendAsync("ReceiveGeneralMessage", message.Sender, message.Text, timeStr);
        }

        // Серверный метод №2: обработка приватного сообщения
        public async Task SendPrivateMessage(string sender, string recipient, string text)
        {
            if (string.IsNullOrWhiteSpace(sender) ||
                string.IsNullOrWhiteSpace(recipient) ||
                string.IsNullOrWhiteSpace(text))
                return;

            var message = new ChatMessage
            {
                Sender = sender.Trim(),
                Recipient = recipient.Trim(),
                Text = text.Trim(),
                SentAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            var timeStr = message.SentAt.ToLocalTime().ToString("HH:mm:ss");

            // Метод отправки №2: отправка получателю (в его группу) и отправителю (Caller)
            await Clients.Group(message.Recipient).SendAsync(
                "ReceivePrivateMessage", message.Sender, message.Recipient, message.Text, timeStr);

            await Clients.Caller.SendAsync(
                "ReceivePrivateMessage", message.Sender, message.Recipient, message.Text, timeStr);
        }
    }
}