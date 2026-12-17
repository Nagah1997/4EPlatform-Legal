using _4EPlatform.Application.Features.StudyAiFeature.Command;
using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatform.Application.Ingration.AI.Helper;
using System.Text.Json;

namespace _4EPlatform.Application.Ingration.AI.Command.Keyphrases
{
    public class KeyphrasesHandler(
       IAiBackendClient _client,
       IOpeningKeyClient _openingKeyClient,
       IUnitOfWork _unitOfWork,
       IWebHostEnvironment _host,
       IStringLocalizer<SharedResource> _stringLocalizer)
       : IRequestHandler<KeyphrasesCommand, Result<SmartAiResponse>>
    {
        public async Task<Result<SmartAiResponse>> Handle(
            KeyphrasesCommand request, CancellationToken cancellationToken)
        {
            if (!request.Request.HasAnySource())
                return Result<SmartAiResponse>.Error(
                    _stringLocalizer["NoSourceProvided"]);

            string endpoint = "/keyphrases/v4";

            var fields = request.Request.ToFields();
            var files = request.Request.ToFiles();

            var call = await _client.PostMultipartRawAsync(
                endpoint,
                fields,
                files,
                cancellationToken);

            if (!call.IsSuccess)
                return Result<SmartAiResponse>.Error(_stringLocalizer[call.StatusCode == 504 ? "SmartServiceTimeout" : "SmartServiceFailed"]);

            var attachments = await AttachmentBuilder.BuildAsync(
                request.ReferenceId,
                fields,
                _host,
                files,
                cancellationToken);

            var loggedRequest = RequestSnapshot.Build(
                fields, attachments);

            var aiResult = JsonSerializer.Deserialize<KeyphrasesResult>(call.Content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var keyphrases = aiResult?.Value?.Items?.Select(x => x.Keyphrase?.Trim())
                                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                                    .ToList() ?? [];

            var openingKeys = await _openingKeyClient.GetOrCreateOpeningKeys(keyphrases);

            var historyId = await AiHistory.AddyAsync(
                _unitOfWork,
                request.ReferenceId,
                HistoryAction.SmartKeyphrasesSuggestion,
                loggedRequest,
                call.Content,
                endpoint,
                attachments);

            return Result<SmartAiResponse>.Success(new SmartAiResponse
            {
                HistoryId = historyId,
                StatusCode = call.StatusCode,
                Result = call.Content,
                OpeningKeys = openingKeys
            }, _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
