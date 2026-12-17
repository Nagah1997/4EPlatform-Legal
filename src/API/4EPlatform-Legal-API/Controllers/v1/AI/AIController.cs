using _4EPlatform.Application.BCoreSmart;
using _4EPlatform.Application.Features.StudyAiFeature.Command;
using _4EPlatform.Application.Ingration.AI.Command.Brief;
using _4EPlatform.Application.Ingration.AI.Command.Classify;
using _4EPlatform.Application.Ingration.AI.Command.Feedback;
using _4EPlatform.Application.Ingration.AI.Command.Keyphrases;
using _4EPlatform.Application.Ingration.AI.Command.SmartReview;
using _4EPlatform.Application.Ingration.AI.Command.Pleading.StatementOfClaim;
using _4EPlatform.Application.Ingration.AI.Command.Pleading.ReplyMemorandum;
using _4EPlatform.Application.Ingration.AI.Command.Pleading.AppealObjection;
using _4EPlatform.Application.Ingration.AI.Command.Pleading.SufficiencyMemorandum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _4EPlatform_Legal_API.Controllers.v1.AI
{
    public class AIController :  BaseController
    {
        private readonly IMediator _mediator;

        public AIController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Smart study classification (تصنيف ذكي للدراسة) — proxies /classify/v4.</summary>
        [HttpPost("Classify")]
        public async Task<Result<SmartAiResponse>> Classify(
           [FromForm] ClassifyRequest request,
           [FromQuery] Guid referenceId,
           CancellationToken ct)
        {
            return  await _mediator.Send(
                new ClassifyCommand(request, referenceId), ct);

        }
        /// <summary>Smart study suggestion (اقتراح ذكي للدراسة) — proxies /keyphrases/v4.</summary>

        [HttpPost("Keyphrases")]
        public async Task<Result<SmartAiResponse>> V4(
          [FromForm] KeyphrasesRequest request,
          [FromQuery] Guid referenceId,
          CancellationToken ct)
        {
            return await _mediator.Send(
                new KeyphrasesCommand(request, referenceId), ct);

           
        }
        /// <summary>Smart file analysis (تحليل ذكي للملف) — proxies /brief/v2.</summary>

        [HttpPost("Brief")]
        public async Task<Result<SmartAiResponse>> Brief([FromForm] BriefRequest request,
            [FromQuery] Guid referenceId)
         => await _mediator.Send(
                new BriefCommand(request, referenceId));

        /// <summary>Smart study review (مراجعة ذكية للدراسة) — proxies /smart-review/v2.</summary>
        [HttpPost("SmartReview")]
        public async Task<Result<SmartAiResponse>> SmartReview([FromForm] SmartReviewRequest request,
            [FromQuery] Guid referenceId)
            =>  await _mediator.Send(
                new SmartReviewCommand(request, referenceId));

        /// <summary>Smart statement of claim (صحيفة دعوى) — proxies /pleading/v2/statement-of-claim.</summary>
        [HttpPost("StatementOfClaim")]
        public async Task<Result<SmartAiResponse>> StatementOfClaim(
            [FromForm] StatementOfClaimRequest request,
            [FromQuery] Guid referenceId,
            CancellationToken ct)
            => await _mediator.Send(
                new StatementOfClaimCommand(request, referenceId), ct);

        /// <summary>Smart reply memorandum (مذكرة رد) — proxies /pleading/v2/reply-memorandum/from-files.</summary>
        [HttpPost("ReplyMemorandum")]
        public async Task<Result<SmartAiResponse>> ReplyMemorandum(
            [FromForm] ReplyMemorandumRequest request,
            [FromQuery] Guid referenceId,
            CancellationToken ct)
            => await _mediator.Send(
                new ReplyMemorandumCommand(request, referenceId), ct);

        /// <summary>Smart appeal objection (صحيفة اعتراض) — proxies /pleading/v2/appeal-objection/from-files.</summary>
        [HttpPost("AppealObjection")]
        public async Task<Result<SmartAiResponse>> AppealObjection(
            [FromForm] AppealObjectionRequest request,
            [FromQuery] Guid referenceId,
            CancellationToken ct)
            => await _mediator.Send(
                new AppealObjectionCommand(request, referenceId), ct);

        /// <summary>Smart sufficiency memorandum (مذكرة تمسك واكتفاء) — proxies /pleading/v2/sufficiency-memorandum/from-files.</summary>
        [HttpPost("SufficiencyMemorandum")]
        public async Task<Result<SmartAiResponse>> SufficiencyMemorandum(
            [FromForm] SufficiencyMemorandumRequest request,
            [FromQuery] Guid referenceId,
            CancellationToken ct)
            => await _mediator.Send(
                new SufficiencyMemorandumCommand(request, referenceId), ct);

        /// <summary>
        /// Adds a like, a dislike or a comment to a smart history row (the HistoryId a call returned).
        /// It is stored against that row and comes back with it, no history row is created.
        /// </summary>
        [HttpPost("Feedback")]
        public async Task<Result<AddHistoryFeedbackResponse>> Feedback([FromBody] AddHistoryFeedbackRequest dto)
            => await _mediator.Send(new AddHistoryFeedbackCommand(dto));
    }
}
