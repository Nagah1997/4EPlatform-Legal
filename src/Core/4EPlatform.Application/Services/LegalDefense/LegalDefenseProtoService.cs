using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;
using AutoMapper.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Services.LegalDefense
{
    public class LegalDefenseProtoService : LegalDefenceService.LegalDefenceServiceBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private ResponsePagination _ResponsePagination;

        public LegalDefenseProtoService(IUnitOfWork unitOfWork , IStringLocalizer<SharedResource> stringLocalizer )
        {
           _unitOfWork = unitOfWork;
          _stringLocalizer = stringLocalizer;
           _ResponsePagination = new ResponsePagination();

        }
        public async override Task<ResposneGetAllDefenseJudicialPhases> GetAllDefenseJudicialPhases(RequestGetAllDefenseJudicialPhases request, ServerCallContext context)
        {
           
            var PleadingStages = await _unitOfWork.Repository<PleadingStage>().GetAllAsNoTracking(request.PageNumber,request.PageSize, ref _ResponsePagination)
                                                                              .Select(x => new DefenseJudicialPhasesMessage
                                                                                {
                                                                                    Id = x.Id.ToString(),
                                                                                    NameAr = x.NameAr,
                                                                                    NameEn = x.NameEn

                                                                                }).ToListAsync();
            var response = new ResposneGetAllDefenseJudicialPhases
            {
                IsSucces = true,
                Message = _stringLocalizer["RetrieviedSuccessfully"],
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalItems = _ResponsePagination.TotalItems,
                TotalPages = _ResponsePagination.TotalPages
            };

            response.DefenseJudicialPhases.AddRange(PleadingStages);
            
            return response;
        }
        public async override Task<ResposneGetDefenseJudicialPhasesByIds> GetDefenseJudicialPhasesByIds(RequestGetDefenseJudicialPhasesByIds request, ServerCallContext context)
        {
            var Ids = new List<Guid>();
            foreach (var Id in request.Id)
            {
                
                var Result = Guid.TryParse(Id, out Guid JudgicialPhaseId);
                if (!Result)
                {
                    var FailResponse = new ResposneGetDefenseJudicialPhasesByIds
                    {
                        IsSucces = false,
                        Message = _stringLocalizer["InvalidIdFormat"]
                    };
                    return FailResponse;
                }
                Ids.Add(JudgicialPhaseId);
            }
            
            var PleadingStage = await _unitOfWork.Repository<PleadingStage>().GetAllAsNoTracking(x=> Ids.Contains(x.Id))
                                                                               .Select(x => new DefenseJudicialPhasesMessage
                                                                               {
                                                                                   Id = x.Id.ToString(),
                                                                                   NameAr = x.NameAr,
                                                                                   NameEn = x.NameEn

                                                                               }).ToListAsync();
            var response = new ResposneGetDefenseJudicialPhasesByIds
            {
                IsSucces = true,
                Message = _stringLocalizer["RetrieviedSuccessfully"],
                DefenseJudicialPhases = { PleadingStage }
            };

            return response;
        }
        public override async Task<ResponseGetAllRelatedDefensesByDefenseId> GetAllRelatedDefensesByDefenceId(RequestGetAllRelatedDefensesByDefenseId request, ServerCallContext context)
        {
            var predicate = BuildFilter(request);
         
            var relatedItems = await _unitOfWork.Repository<Domain.Models.CaseNewsPaperModels.CaseNewsPaperDefense>()
                                                .GetAllAsNoTracking( predicate,request.PageNumber,request.PageSize,ref _ResponsePagination)
                                                .Select(x => new 
                                                {
                                                    Id = x.CaseNewsPaperId.ToString(),

                                                    x.CaseNewsPaper

                                                }).ToListAsync();

            var relatedItemsMessages = relatedItems.Select(x => new RelatedDefensesMessage
            {
                Id = x.Id,
                CaseNumber = x.CaseNewsPaper?.Case?.TracsactionNumber ?? string.Empty,
                CaseNewsPaperName = x.CaseNewsPaper?.Name ?? string.Empty,
                CaseNewsPaperType = (int?)(x.CaseNewsPaper?.CaseNewsPaperType) ?? 0,
                CreatedDate = x.CaseNewsPaper?.CreatedOn.ToString("yyyy-MM-dd") ?? string.Empty,
                PleadingStageId = x.CaseNewsPaper?.CaseStage?.LKPleadingStageId?.ToString() ?? Guid.Empty.ToString(),
                PleadingStageAr = x.CaseNewsPaper?.CaseStage?.LKPleadingStage?.NameAr   ?? string.Empty,
                PleadingStageEn = x.CaseNewsPaper?.CaseStage?.LKPleadingStage?.NameEn   ?? string.Empty,
                Title = x.CaseNewsPaper?.Case?.CaseName ?? string.Empty,
            }).ToList();

            var response = new ResponseGetAllRelatedDefensesByDefenseId 
            {
                IsSucces = true,
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalItems = _ResponsePagination.TotalItems,
                TotalPages = _ResponsePagination.TotalPages,
                Message = _stringLocalizer["RetrieviedSuccessfully"],
                RelatedItems = { relatedItemsMessages }
            };
            return response;
        }
        public override async Task<ResponseGetAllLawsuitsForDefenses> GetAllLawsuitsForDefenses(RequestGetAllLawsuitsForDefenses request, ServerCallContext context)
        {
           var Lawsuits = new List<LawsuitForDefenseMessage>();
            foreach (var DefenseId in request.DefenseIds)
            {
                Guid.TryParse(DefenseId, out var ParsedDefenseId);
                var LawsuitForDefense = await _unitOfWork.Repository<Domain.Models.CaseNewsPaperModels.CaseNewsPaperDefense>()
                                                     .GetAllAsNoTracking(x => x.DefenseId == ParsedDefenseId)
                                                     .Select(x => new LawsuitForDefenseMessage
                                                     {
                                                         Id = x.CaseNewsPaper.Case.LKLawsuitType!= null ? x.CaseNewsPaper.Case.LKLawsuitTypeId.ToString() : null,
                                                         DefenseId = x.DefenseId.ToString(),
                                                         LawsuitNameAr = x.CaseNewsPaper.Case.LKLawsuitType != null ? x.CaseNewsPaper.Case.LKLawsuitType.NameAr : null,
                                                         LawsuitNameEn = x.CaseNewsPaper.Case.LKLawsuitType != null ? x.CaseNewsPaper.Case.LKLawsuitType.NameEn : null
                                                     }).FirstOrDefaultAsync();
                if (LawsuitForDefense != null)
                    Lawsuits.Add(LawsuitForDefense);
            }
            var response = new ResponseGetAllLawsuitsForDefenses
            {
                IsSucces = true,
                Message = _stringLocalizer["RetrieviedSuccessfully"],
                LawsuitForDefenseMessages = { Lawsuits }
            };
            return response;
        }
       

        private Expression<Func<Domain.Models.CaseNewsPaperModels.CaseNewsPaperDefense, bool>> BuildFilter(RequestGetAllRelatedDefensesByDefenseId request)
        {

            Guid.TryParse(request.DefenseId, out var defenseID);

            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (DateTime.TryParse(request.FromDate, out var parsedFromDate))
                fromDate = parsedFromDate;



          
            if (DateTime.TryParse(request.ToDate, out var parsedToDate))
                toDate = parsedToDate;
            

            return x =>
                x.DefenseId == defenseID &&

                (string.IsNullOrEmpty(request.Search) ||
                 x.CaseNewsPaper.Name.Contains(request.Search) ||
                 x.CaseNewsPaper.Case.TracsactionNumber.Contains(request.Search)) &&

                (!fromDate.HasValue ||
                 x.CaseNewsPaper.CreatedOn >= fromDate.Value) &&

                (!toDate.HasValue ||
                 x.CaseNewsPaper.CreatedOn <= toDate.Value) &&

                (request.CaseNewsPaperType == 0 ||
                 (int)x.CaseNewsPaper.CaseNewsPaperType == request.CaseNewsPaperType);
        }
    }
}
