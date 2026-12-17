using _4EPlatform.Application.Features.StudyAiFeature.Command;
using _4EPlatform.Application.Ingration.AI.Helper;
using _4EPlatForm.Infrastrucure.Migrations;
using Azure;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Identity.Client.Extensions.Msal;
using System.Text.Json;
using UploadHelper.Helpers;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace _4EPlatform.Application.Ingration.AI.Command.SmartReview
{
    public class SmartReviewHandler(
      IAiBackendClient _client,
      IUnitOfWork _unitOfWork,
      IWebHostEnvironment _host,
      IStringLocalizer<SharedResource> _stringLocalizer)
      : IRequestHandler<SmartReviewCommand, Result<SmartAiResponse>>
    {
        public async Task<Result<SmartAiResponse>> Handle(SmartReviewCommand request, CancellationToken cancellationToken)
        {
            if (!request.Request.HasAnySource())
                return Result<SmartAiResponse>.Error(_stringLocalizer["NoSourceProvided"]);

            string endpoint = "/smart-review/v2";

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
                    HistoryAction.SmartReview,
                    loggedRequest,
                    call.Content,
                     endpoint,
                    attachments);

            if (!call.IsSuccess)
                return Result<SmartAiResponse>.Error(
                    _stringLocalizer[call.StatusCode == 504 ? "SmartServiceTimeout" : "SmartServiceFailed"]);

            return Result<SmartAiResponse>.Success(new SmartAiResponse
            {
                HistoryId = historyId,
                StatusCode = call.StatusCode,
                Result = call.Content
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }

    }


}
