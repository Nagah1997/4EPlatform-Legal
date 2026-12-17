namespace _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;

using Ardalis.Result;
using MediatR;
public class GetAllLawsuitTypesQuery : IRequest<Result<GetAllLawsuitTypeResponse>>
{
    public GetAllLawsuitTypesRequest RequestDto { get; set; }
    public GetAllLawsuitTypesQuery(GetAllLawsuitTypesRequest requestDto)
    {
        RequestDto = requestDto;
    }
}