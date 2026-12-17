using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.GetLawsuitTypeById;

public class GetLawsuitTypeByIdQuery : IRequest<Result<GetLawsuitTypeByIdResponse>>
{
    public GetLawsuitTypeByIdRequest Request { get; set; }

    public GetLawsuitTypeByIdQuery(GetLawsuitTypeByIdRequest request)
    {
        Request = request;
    }
}
