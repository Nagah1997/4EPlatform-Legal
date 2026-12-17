using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCasePerson
{
    public class UpdateCasePersonCommand : IRequest<Result<UpdateCasePersonResponse>>
    {
        public UpdateCasePersonRequest request { get; set; }
        public UpdateCasePersonCommand(UpdateCasePersonRequest request)
        {
            this.request = request;
        }
    }
}
