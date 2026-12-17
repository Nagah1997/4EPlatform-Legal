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

namespace _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll
{

    /// <summary>
    /// Retrieves a paginated list of case status lookup data.
    /// Returns the case status names in both Arabic and English along with creation information.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="GetLkCaseStatusQuery"/> to fetch legal case statuses.
    /// </summary>
    public class GetLkCaseStatusHandler : IRequestHandler<GetLkCaseStatusQuery, Result<GetLK_LkCaseStatusResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLkCaseStatusHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        public async Task<Result<GetLK_LkCaseStatusResponse>> Handle(GetLkCaseStatusQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LkCaseStatus>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllLkCaseStatusDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    IsSeed = x.IsSeed,  
                    IsHaveSession = x.IsHaveSession,
                    PleadingStatus = x.PleadingStatus,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetLK_LkCaseStatusResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetLK_LkCaseStatusResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetLK_LkCaseStatusResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    
    }
}
