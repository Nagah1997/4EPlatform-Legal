using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage
{
    public class GetPleadingStageHandler : IRequestHandler<GetPleadingStageQuery, Result<GetPleadingStageResponse>>
    {
        /// <summary>
        /// Retrieves a paginated list of pleading stages.
        /// The result should be filtered by case status and includes in LkCaseStatusController-->GetLkCaseStatusHandler.
        /// Arabic and English names along with creation details.
        /// </summary>
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        public GetPleadingStageHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        public async Task<Result<GetPleadingStageResponse>> Handle(GetPleadingStageQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(x => request.requestdto.LKCaseStatusId == null || x.LKCaseStatusId == request.requestdto.LKCaseStatusId,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllPleadingStageDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    LKCaseStatusId = x.LKCaseStatusId,
                    IsExecution = x.IsExecution,
                    IsSeed = x.IsSeed,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetPleadingStageResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetPleadingStageResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetPleadingStageResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    
    }
}
