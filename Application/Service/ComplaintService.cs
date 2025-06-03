using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class ComplaintService(IUnitOfWork unitOfWork, IComplaintRepository complaintRepository, IAccountRepository accountRepository) : IComplaintService
    {
        public async Task<Result<ComplaintDto?>> GetComplaint(Guid complaintId)
        {
             var complaint = await complaintRepository.Complaint(a => a.Id == complaintId);
            if (complaint == null)
            {
                return new Result<ComplaintDto?>
                {
                    Data = null,
                    Message = "Complaint Not Found",
                    Status = false
                };
            }
            return new Result<ComplaintDto?>
            {
                Data = complaint.AsDto(),
                Message = "Complaint",
                Status = true
            };
        }

        public async Task<Result<int>> GetComplaintCountByAnOfficer(Guid accountOfficerId)
        {
            var complaints = await complaintRepository.GetComplaints(a => a.Account.AccountOfficerId == accountOfficerId);
            return new Result<int>
            {
                Data = complaints.Count(),
                Message = "",
                Status = true
            };
        }

        public async Task<Result<ICollection<ComplaintDto>>> GetComplaints(Guid accountId)
        {
             var complaints = await complaintRepository.GetComplaints(a => a.AccountId == accountId);
            if (complaints.Count == 0)
            {
                return new Result<ICollection<ComplaintDto>>
                {
                    Message = "No Complaint Found",
                    Status = false
                };
            }
            return new Result<ICollection<ComplaintDto>>
            {
                Status = true,
                Message = "Complaints",
                Data = complaints.Select(a => a.AsDto()).ToList()
            };
        }

        public async Task<Result<ICollection<ComplaintDto>>> GetComplaintsByAnOfficer(Guid accountOfficerId)
        {
            
            var complaints = await complaintRepository.GetComplaints(a => a.Account.AccountOfficerId == accountOfficerId);
            return new Result<ICollection<ComplaintDto>>
            {
                Data = complaints.Select(a => a.AsDto()).ToList(),
                Status = true,
                Message = "Complaints"
            };
        }

        public async Task<Result<int>> GetComplaintsCount()
        {
            var complaints = await complaintRepository.GetComplaints(a => a.ComplaintTitle != null);
            return new Result<int>
            {
                Data = complaints.Count,
                Status = true,
                Message = ""
            };
        }

        public async Task<Result<int>> GetUnRepliedComplaintCount()
        {
            var complaints = await complaintRepository.GetComplaints(a => a.Response == null || a.Response == string.Empty);
            return new Result<int>
            {
                Data = complaints.Count,
                Status = true,
                Message = ""
            };
        }
        public async Task<Result<int>> GetUnRepliedComplaintCountByAnOfficer(Guid accountOfficerId)
        {
             var complaints = await complaintRepository.GetComplaints(a => a.Account.AccountOfficerId == accountOfficerId);
            return new Result<int>
            {
                Data = complaints.Where(a => a.Response == string.Empty || a.Response == null).Count(),
                Message = "",
                Status = true
            };
        }

        public async Task<Result<ComplaintDto?>> LodgeComplaint(CreateComplaintDto model)
        {
            var check = await accountRepository.GetAccount(a => a.Id == model.AccountId && !a.IsDeleted);
            if(check == null)
            {
                return new Result<ComplaintDto?>
                {
                    Data = null,
                    Message = "Invalid Account Id",
                    Status = false
                };
            }
            var complaint = new Complaint
            {
                ComplaintDescription = model.ComplaintDescription,
                ComplaintTitle = model.ComplaintTitle,
                CreatedBy = check.AccountName,
                AccountId = model.AccountId,
            };
            await complaintRepository.CreateComplaint(complaint);
            await unitOfWork.SaveAsync();
            return new Result<ComplaintDto?>
            {
                Status = true,
                Data = complaint.AsDto(),
                Message = "Complaint Lodged Successfully"
            };
        }

        public async Task<Result<ComplaintDto?>> ReplyComplaint(Guid complaintId, Guid accountOfficerId,string reply)
        {
            var complaint = await complaintRepository.Complaint(a => a.Id == complaintId);
            if (complaint == null)
            {
                return new Result<ComplaintDto?>
                {
                    Data = null,
                    Message = "Complaint Not Found",
                    Status = false
                };
            }
            if(complaint.Account.AccountOfficerId != accountOfficerId)
            {
                return new Result<ComplaintDto?>
                {
                    Data = null,
                    Message = "Complaint Not Found",
                    Status = false
                };
            }
            complaint.Response = reply;
            complaintRepository.UpdateComplaint(complaint);
            await unitOfWork.SaveAsync();
            return new Result<ComplaintDto?>
            {
                Data = complaint.AsDto(),
                Message = "Complaint",
                Status = true
            };
        }
    }
}
