namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformance
{
    public class AddClaimForPerformanceCommand : IRequest<Result<AddClaimForPerformanceResponse>>
    {
        public AddClaimForPerformanceRequest Request { get; set; }

        public AddClaimForPerformanceCommand(AddClaimForPerformanceRequest request)
        {
            Request = request;
        }
    }       
}
