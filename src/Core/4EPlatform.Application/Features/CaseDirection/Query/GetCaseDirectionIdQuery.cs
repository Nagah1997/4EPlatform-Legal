using _4EPlatform.Application.Features.CaseDirection.Query;

public class GetCaseDirectionIdQuery : IRequest<Result<CaseDirectionIdResponse>>
{
    public GetCaseDirectionRequest RequestDto { get; set; }
    public GetCaseDirectionIdQuery(GetCaseDirectionRequest requestDto)
    {
        RequestDto = requestDto;
    }
}