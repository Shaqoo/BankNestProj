using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public record RoleDto(Guid Id,string Name,string Description);
    public record CreateRoleRequestModel
    {
        [Required]
        [MaxLength(25,ErrorMessage = "Enter A Valid Role Name")]
        public required string Name { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Enter A Valid Description")]
        public required string Description { get; set; }
    }
}
