using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeature.Command.UpdateCasePerson
{
    public class UpdateCasePersonHandler : IRequestHandler<UpdateCasePersonCommand, Result<UpdateCasePersonResponse>>
    {
        private readonly IUnitOfWork _unit;
        private IStringLocalizer<SharedResource> _localizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUser;

        public UpdateCasePersonHandler(IUnitOfWork unit, IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContext , ILoginUserValidation loginUserValidation)
        {
            _unit = unit;
            _localizer = localizer;
            _loginUserValidation = loginUserValidation;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }
        /// <summary>
        ///  this handler is responsible for updating the case persons of a case, 
        ///  it will check if the case exists and if the logged in user is authorized to update the case persons,
        ///  then it will update the case persons by adding new ones and removing the ones that are not in the request, 
        ///  finally it will save the changes to the database and return a success response.
        /// </summary>
        /// <returns>Task<Result<UpdateCasePersonResponse>></returns>
        /// <exception cref="RpcException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        ///
        public async Task<Result<UpdateCasePersonResponse>> Handle(UpdateCasePersonCommand request, CancellationToken cancellationToken)
        {
            var CaseEntity = await _unit.Repository<Case>().GetAllAsTracking(x => x.Id == request.request.CaseId)
                                                           .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity == null)
                return Result.NotFound(_localizer["NotFound"]);

            if(!CaseEntity.CaseTeamMembers.Any( _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(CaseEntity.Id).Compile()))
              return Result.Unauthorized(_localizer["UnAuthorized"]);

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
            if (CaseEntity.CaseStages.Count(x => x.State != State.Deleted && x.CaseStageStatus == CaseStageStatus.Inprogress) == 1)
            {

                var firstStage = CaseEntity.CaseStages.FirstOrDefault();
               
                var IsRequestStage = firstStage?.LKPleadingStage?.pleadingData == PleadingData.Request;
               
                if (IsRequestStage == true&& request.request.IsClaimed == false)
                    return Result.Error(_localizer["YouCantStartWithRequestCaseStageFormRival"]);

                if (firstStage != null)
                {
                    if (request.request.IsClaimed == true)
                    {

                        firstStage.IsClaimed = true;
                    }
                    else
                    {
                        firstStage.IsClaimed = false;
                    }
                    await _unit.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(firstStage);
                }
            }

            var RemovedCasePersons = CaseEntity.CasePersons.Where(x => !request.request.CasePersons.Select(c => c.LitigantId).Contains(x.LitigantId)).ToList();
            if (RemovedCasePersons.Count > 0)
            {
                foreach (var item in RemovedCasePersons)
                {
                    CaseEntity.CasePersons.Remove(item);
                }
            }
            CaseEntity.IsClaimed = request.request.IsClaimed;


            await _unit.Repository<Case>().UpdateAsync(CaseEntity);
            await _unit.SaveChangesAsync();
            await _unit.CommitAsync();
            return Result.Success(new UpdateCasePersonResponse(), _localizer["UpdatedSuccessfully"]);


        }
    }
}
