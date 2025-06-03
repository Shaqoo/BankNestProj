using Application.Dto;
using Application.Interfaces.Service;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;

namespace Host.Hubs
{
    [Authorize]
    public class ComplaintChatHub(IComplaintChatService complaintChatService) : Hub
    {
        public async Task SendMessage(Guid complaintId, string message)
        {
            var senderUserId = Context.UserIdentifier!;
            var chatMessage = new CreateComplaintChatDto
            {
                ComplaintId = complaintId,
                Message = message,
                SenderUserId = senderUserId
            };

            var chat = await complaintChatService.SendAMessage(chatMessage);

            await Clients.Group(complaintId.ToString())
                         .SendAsync("ReceiveMessage", chat.Data);
        }

        public async Task MarkAsRead(Guid messageId)
        {
             var msg = await complaintChatService.MarkAsRead(messageId);
            if (msg != null || msg.Data != null)
            {
                await Clients.Group(msg.Data.ComplaintId.ToString())
                             .SendAsync("MessageRead", msg.Data.Id, msg.Data.ReadAt);
            }
        }

        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var complaintId = httpContext!.Request.Query["complaintId"];
            await Groups.AddToGroupAsync(Context.ConnectionId, complaintId);
            await base.OnConnectedAsync();
        }
    }
    

}
