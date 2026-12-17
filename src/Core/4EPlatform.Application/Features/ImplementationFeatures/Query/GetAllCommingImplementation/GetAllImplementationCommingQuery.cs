using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllCommingpleading;
using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllCommingImplementation
{
    public class GetAllImplementationCommingQuery : IRequest<Result<GetAllImplementationCommingResponse>>
    {
        public GetAllImplementationCommingRequest Request { get; set; }
    }
}
