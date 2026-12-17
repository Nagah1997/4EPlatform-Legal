using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Queries.GetCaseDirectionById;

public class GetCaseDirectionByIdQuery : IRequest<Result<GetCaseDirectionByIdResponse>>
{
    public GetCaseDirectionByIdRequest Request { get; set; }

    public GetCaseDirectionByIdQuery(GetCaseDirectionByIdRequest request)
    {
        Request = request;
    }
}