using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeature.Query.GetCasePerson
{
    public class GetCasePersonQuery : IRequest<Result<GetCasePersonResponse>>
    {
        public GetCasePersonRequest request { get; set; }

        public GetCasePersonQuery(GetCasePersonRequest request)
        {
            this.request = request;
        }
    }
}

