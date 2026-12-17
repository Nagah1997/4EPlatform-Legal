using _4EPlatform.Application.Features.StudyAiFeature.Command;
using _4EPlatform.Application.Ingration.AI.Helper;

namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.StatementOfClaim
{
    public class StatementOfClaimHandler(
        IAiBackendClient _client,
        IUnitOfWork _unitOfWork,
        IWebHostEnvironment _host,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<StatementOfClaimCommand, Result<SmartAiResponse>>
    {
        public async Task<Result<SmartAiResponse>> Handle(
            StatementOfClaimCommand request, CancellationToken cancellationToken)
        {
            if (!request.Request.HasAnySource())
                return Result<SmartAiResponse>.Error(
                    _stringLocalizer["NoSourceProvided"]);

            string endpoint = "/pleading/v2/statement-of-claim";
            if (request.Request.Full)
                endpoint += "?full=true";

            var fields = request.Request.ToFields();
            var files = request.Request.ToFiles();

            var call = await _client.PostMultipartRawAsync(
                endpoint,
                fields,
                files,
                cancellationToken);

            var attachments = await AttachmentBuilder.BuildAsync(
                request.ReferenceId,
                fields,
                _host,
                files,
                cancellationToken);

            var loggedRequest = RequestSnapshot.Build(
                fields, attachments);

            var historyId = await AiHistory.AddyAsync(
                _unitOfWork,
                request.ReferenceId,
                HistoryAction.SmartStatementOfClaim,
                loggedRequest,
                call.Content,
                endpoint,
                attachments);

            if (!call.IsSuccess)
                return Result<SmartAiResponse>.Error(call.Error);

            //return Result<SmartAiResponse>.Error(
            //    _stringLocalizer[call.StatusCode == 504
            //        ? "SmartServiceTimeout"
            //        : "SmartServiceFailed"]);

            return Result<SmartAiResponse>.Success(new SmartAiResponse
            {
                HistoryId = historyId,
                StatusCode = call.StatusCode,
                Result = call.Content
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
