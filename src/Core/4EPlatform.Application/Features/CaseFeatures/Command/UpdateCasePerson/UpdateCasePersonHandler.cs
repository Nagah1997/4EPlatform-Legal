using _4EPlatform.Application.Resources;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCasePerson
{
    public class UpdateCasePersonHandler : IRequestHandler<UpdateCasePersonCommand, Result<UpdateCasePersonResponse>>
    {
        private readonly IUnitOfWork _unit;
        private IStringLocalizer<SharedResource> _localizer;
        private readonly Guid _loggedInUser;

        public UpdateCasePersonHandler(IUnitOfWork unit, IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContext)
        {
            _unit = unit;
            _localizer = localizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }

        /// <summary>
        /// Updates the list of persons (litigants) associated with a case, adding new participants,
        /// updating roles, and soft-deleting unlisted persons with authorization validation.
        /// </summary>
        public async Task<Result<UpdateCasePersonResponse>> Handle(UpdateCasePersonCommand request, CancellationToken cancellationToken)
        {
            var CaseEntity = await _unit.Repository<Case>().GetAllAsTracking(x=>x.Id == request.request.CaseId)
                                                           .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity == null)
                return Result.NotFound(_localizer["NotFound"]);
            
            if (!CaseEntity.CaseTeamMembers.Any(x => x.UserId == _loggedInUser && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main))
                return Result.Forbidden(_localizer["UnAuthorized"]);

            foreach (var item in request.request.CasePersons)
            {
                var CasePersonEntity = CaseEntity.CasePersons.FirstOrDefault(x => x.LitigantId == item.LitigantId);
                if (CasePersonEntity != null)
                {
                    CasePersonEntity.CasePersonType = item.CasePersonType;
                }
                
                else
                {
                    var newCasePerson = new CasePerson
                    {
                        CaseId = request.request.CaseId,
                        LitigantId = item.LitigantId,
                        CasePersonType = item.CasePersonType
                    };
                    CaseEntity.CasePersons.Add(newCasePerson);
                }
            }
            var RemovedCasePersons  =  CaseEntity.CasePersons.Where(x=> !request.request.CasePersons.Select(c=>c.LitigantId).Contains(x.LitigantId)).ToList();
            if (RemovedCasePersons.Count > 0)
            {
                foreach (var item in RemovedCasePersons)
                {
                    CaseEntity.CasePersons.Remove(item);
                }
            }

            await _unit.Repository<Case>().UpdateAsync(CaseEntity);
            await _unit.SaveChangesAsync();
            await _unit.CommitAsync();
            return Result.Success(new UpdateCasePersonResponse(), _localizer["UpdatedSuccessfully"]);


        }
    }
}
