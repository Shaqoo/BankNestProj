using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IComplaintService
    {
        Task<Result<ComplaintDto?>> LodgeComplaint(CreateComplaintDto model);
        Task<Result<ComplaintDto?>> GetComplaint(Guid complaintId);
        Task<Result<ICollection<ComplaintDto>>> GetComplaints(Guid accountId);
        Task<Result<ComplaintDto?>> ReplyComplaint(Guid complaintId,Guid accountOfficerId,string reply);
        Task<Result<int>> GetUnRepliedComplaintCount();
        Task<Result<int>> GetUnRepliedComplaintCountByAnOfficer(Guid accountOfficerId);
        Task<Result<int>> GetComplaintsCount();
        Task<Result<int>> GetComplaintCountByAnOfficer(Guid accountOfficerId);
        Task<Result<ICollection<ComplaintDto>>> GetComplaintsByAnOfficer(Guid accountOfficerId);


    }
}
