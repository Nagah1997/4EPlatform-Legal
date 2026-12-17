using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllCommingpleading;
using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllpleading
{
    public class GetAllpleadingCommingQuery : IRequest<Result<GetAllpleadingCommingResponse>>
    {
        public GetAllpleadingCommingRequest Request { get; set; }
    }
}
