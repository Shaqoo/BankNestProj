using Application.Dto;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping
{
    public class LoanMappingProfile : Profile
    {
        public LoanMappingProfile()
        {
            // Loan => LoanDto
            CreateMap<Loan, LoanDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            // LoanRepayment => LoanRepaymentDto
            CreateMap<LoanRepayment, LoanRepaymentDto>();

            
        }
    }

}
