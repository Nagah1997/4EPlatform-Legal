namespace _4EPlatform.Application.Features.CaseCompleteStage.Command.Update
{
    public class UpdateComplationStageCommand : IRequest<Result<UpdateComplationStageResponse>>
    {
        public UpdateComplationStageRequest Request { get; set; }

        public UpdateComplationStageCommand(UpdateComplationStageRequest request)
        {
            Request = request;
        }
    }
}