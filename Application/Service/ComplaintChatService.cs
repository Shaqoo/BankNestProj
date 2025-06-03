using Application.Dto;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class ComplaintChatService(IUserRepository userRepository, IComplaintChatMessageRepository chatMessageRepository,IUnitOfWork unitOfWork) : IComplaintChatService
    {
        public async Task<Result<ComplaintChatDto?>> GetComplaintChat(Guid messageId)
        {
             var complaint = await chatMessageRepository.GetComplaintChatMessage(a => a.Id == messageId);
            if (complaint == null)
            {
                return new Result<ComplaintChatDto?>();
            }
            return new Result<ComplaintChatDto?>
            {
                Data = new ComplaintChatDto
                {
                    ComplaintId = complaint.ComplaintId,
                    SenderUserId = complaint.SenderUserId,
                    IsDelivered = complaint.IsDelivered,
                    IsRead = complaint.IsRead,
                    Message = complaint.Message,
                    ReadAt = complaint.ReadAt,
                    SentAt = complaint.SentAt,  
                    Id = complaint.Id
                },
                Status = true,
                Message = "Complaint"
            };
        }

        public async Task<Result<ICollection<ComplaintChatDto>>> GetComplaintChats(Guid complaintId)
        {
             var complaintMessages = await chatMessageRepository.GetComplaintChatMessages(a => a.ComplaintId == complaintId);
            return new Result<ICollection<ComplaintChatDto>>
            {
                Data = complaintMessages.Select(a => new ComplaintChatDto {
                    Id = a.Id,
                    ComplaintId =a.ComplaintId,
                     IsDelivered = a.IsDelivered,
                     IsRead = a.IsRead,
                     Message= a.Message,
                     ReadAt = a.ReadAt,
                     SentAt = a.SentAt,
                     SenderUserId = a.SenderUserId,
                }).ToList(),
                Status = true,
                Message = "Complaints"
            };
        }

        public async Task<Result<ComplaintChatDto?>> MarkAsRead(Guid messageId)
        {
             var message = await chatMessageRepository.GetComplaintChatMessage(a => a.Id  == messageId);
            if (message == null)
            {
                return new Result<ComplaintChatDto?>();
            }
             message.IsRead = true;
             message.ReadAt = DateTime.UtcNow;
            chatMessageRepository.MarkAsRead(message);
            return new Result<ComplaintChatDto?>
            {
                Data = new ComplaintChatDto
                {
                    ComplaintId = message.ComplaintId,
                    SenderUserId = message.SenderUserId,
                    IsDelivered = message.IsDelivered,
                    IsRead = message.IsRead,
                    Message = message.Message,
                    ReadAt = message.ReadAt,
                    SentAt = message.SentAt,
                    Id = message.Id
                },
                Status = true,
                Message = "Complaint"
            };
        }

        public async Task<Result<ComplaintChatDto>> SendAMessage(CreateComplaintChatDto model)
        {
            var user = await userRepository.CheckIfExistsAsync(a => a.Id == Guid.Parse(model.SenderUserId));
            if(!user)
            {
                return new Result<ComplaintChatDto>
                {
                    Message = "User Not Found",
                     Status = false
                };
            }
            var complaintMessage = new ComplaintChatMessage
            {
                SenderUserId = model.SenderUserId,
                Message = model.Message,
                ComplaintId = model.ComplaintId,
                IsDelivered  = true,
            };
            await chatMessageRepository.SendAMessage(complaintMessage);
            await unitOfWork.SaveAsync();
            return new Result<ComplaintChatDto>
            {
                Data = new ComplaintChatDto
                {
                    Id = complaintMessage.Id,
                    ComplaintId = complaintMessage.ComplaintId,
                    IsDelivered = complaintMessage.IsDelivered,
                    IsRead = complaintMessage.IsRead,
                    Message = complaintMessage.Message,
                    ReadAt = complaintMessage.ReadAt,
                    SenderUserId = complaintMessage.SenderUserId,
                    SentAt = complaintMessage.SentAt
                },
                Status = true,
                Message = "Message Delivered"
            };
        }
    }
}
