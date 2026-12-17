using _4EPlatform.Application.Features.StudyAiFeature.Command;
using _4EPlatform.Application.Ingration.AI.Helper;

namespace _4EPlatform.Application.Ingration.AI.Command.Classify
{
    public class ClassifyHandler(
           IAiBackendClient _client,
           IUnitOfWork _unitOfWork,
           IWebHostEnvironment _host,
           IStringLocalizer<SharedResource> _stringLocalizer)
           : IRequestHandler<ClassifyCommand, Result<SmartAiResponse>>
    {
        public async Task<Result<SmartAiResponse>> Handle(
            ClassifyCommand request, CancellationToken cancellationToken)
        {
            if (!request.Request.HasAnySource())
                return Result<SmartAiResponse>.Error(
                    _stringLocalizer["NoSourceProvided"]);

            string endpoint = "/litigation/classify";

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
                HistoryAction.SmartClassification,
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

