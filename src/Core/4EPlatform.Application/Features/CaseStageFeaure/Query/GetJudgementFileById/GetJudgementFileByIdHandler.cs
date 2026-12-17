using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetJudgementFileById
{
    public class GetJudgementFileByIdHandler : IRequestHandler<GetJudgementFileByIdQuery, Result<GetJudgementFileByIdResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public GetJudgementFileByIdHandler(IUnitOfWork unitOfWork , IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.unitOfWork = unitOfWork;
            this.stringLocalizer = stringLocalizer;
        }
        /// <summary>
        /// Retrieves the judgment file details for a specific judgment file ID.
        /// </summary>
        public async Task<Result<GetJudgementFileByIdResponse>> Handle(GetJudgementFileByIdQuery request, CancellationToken cancellationToken)
        {
            var JudgemntFile = await unitOfWork.Repository<CaseStageAttachment>()
                                               .GetAllAsNoTracking(x=>x.Id == request.Request.JudgementFileId)
                                               .Select(x=> new GetJudgementFileByIdResponse
                                               {
                                                    Id = x.Id,
                                                    CaseId = x.CaseStage.CaseId,
                                                    CaseStageId = x.CaseStageId,
                                                    FilePath = x.FileUrl,
                                                    LkAttachmentTypeId = x.LkAttachmentTypeId,
                                                    Note = x.Note,
                                                    LkSecretLevelId = x.LkSecretLevelId
                                               }).FirstOrDefaultAsync();
            if (JudgemntFile == null)
            {
                return Result<GetJudgementFileByIdResponse>.NotFound(stringLocalizer["CaseStageAttachmentNotFound"]);

            }
            return Result<GetJudgementFileByIdResponse>.Success(JudgemntFile, stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
