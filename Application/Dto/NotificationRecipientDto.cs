using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public record NotificationRecipientDto(Guid Id,bool IsRead,DateTime DateRead,string message,string header,DateTime DateCreated);
}
