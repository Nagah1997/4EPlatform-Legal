using _4EPlatform.Application.Protos.TransactionTaskProto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Services
{
  
    public class TaskRealtedCases(IUnitOfWork _unitOfWork) : TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceBase
    {


        public override async Task<GetCasesByIdsResponse> GetCasesByIds(GetCasesByIdsRequest request, ServerCallContext context)

        {
            var caseIds = request.CaseIds.Where(x => Guid.TryParse(x, out _)).Select(Guid.Parse).ToList();

            var entities = _unitOfWork.Repository<Case>()
           .GetAllAsTracking(x => caseIds.Contains(x.Id))
          .ToList();

            var cases = entities.Select(item => new CaseProtoModel
            {

                CaseName = item?.CaseName ?? "",
                LawsuitDescription = item?.LawsuitDescription ?? "",
                Code = item?.Code ?? "",
                CreatedBy = item?.CreatedBy.ToString() ?? "",
                UserIds = { item?.CaseTeamMembers.Select(x => x).Select(x => x.UserId.ToString()??"").ToList() ?? new List<string>() }

            }).ToList();
            var response = new GetCasesByIdsResponse();
            response.CaseProtoModel.AddRange(cases);
            return response;
        }

    }

}


