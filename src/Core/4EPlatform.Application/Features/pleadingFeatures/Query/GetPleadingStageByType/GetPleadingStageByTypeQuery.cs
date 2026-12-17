namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetPetitionStages
{
    public class GetPetitionStagesQuery : IRequest<Result<GetPetitionStagesResponse>>
    {
        public GetPetitionStagesRequest Request { get; set; }
        public GetPetitionStagesQuery(GetPetitionStagesRequest request)
        {
            Request = request;
        }
    }
}
