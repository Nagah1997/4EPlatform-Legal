namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformanceForBOG
{
    public class AddClaimForPerformanceForBOGCommand : IRequest<Result<AddClaimForPerformanceForBOGResponse>>
    {
        public AddClaimForPerformanceForBOGRequest Request { get; set; }

        public AddClaimForPerformanceForBOGCommand(AddClaimForPerformanceForBOGRequest request)
        {
            Request = request;
        }
    }
}
