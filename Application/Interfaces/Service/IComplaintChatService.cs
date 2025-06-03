using Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Service
{
    public interface IComplaintChatService
    {
        Task<Result<ComplaintChatDto>> SendAMessage(CreateComplaintChatDto model);
        Task<Result<ComplaintChatDto?>> GetComplaintChat(Guid messageId);
        Task<Result<ICollection<ComplaintChatDto>>> GetComplaintChats(Guid complaintId);
        Task<Result<ComplaintChatDto>> MarkAsRead(Guid messageId);
    }
}
