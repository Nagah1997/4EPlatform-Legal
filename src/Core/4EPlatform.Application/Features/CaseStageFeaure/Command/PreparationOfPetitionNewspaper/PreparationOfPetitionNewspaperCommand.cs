namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.PreparationOfPetitionNewspaper
{
    public class PreparationOfPetitionNewspaperCommand : IRequest<Result<PreparationOfPetitionNewspaperResponse>>
    {
        public PreparationOfPetitionNewspaperRequest Request { get; set; }

        public PreparationOfPetitionNewspaperCommand(PreparationOfPetitionNewspaperRequest request)
        {
            Request = request;
        }
    }
}
