using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Litigants.CreateLitigant.Command
{
    public class CreateLitigantRequest
    {
        public Guid? Id { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Name { get; set; } = null!;
        [PreventInjection(allowNewLines: true)]
        public string? PhoneNumber { get; set; } = null!;
        [PreventInjection(allowNewLines: true)]
        public string? IdentityNumber { get; set; } = null!;
        public Guid? LKIdentityTypeId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Template { get; set; }
    }
}
