namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure
{
    public class AddProcedureCommand : IRequest<Result<AddProcedureResponse>>
    {
        public AddProcedureRequest Request { get; }
        public AddProcedureCommand(AddProcedureRequest request)
        {
            Request = request;
        }
    }
}
