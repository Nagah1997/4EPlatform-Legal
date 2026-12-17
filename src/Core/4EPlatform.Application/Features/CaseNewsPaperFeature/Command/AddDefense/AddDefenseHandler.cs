using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense.Validator;
using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense
{
    public class AddDefenseHandler : IRequestHandler<AddDefneseCommand, Result<AddDefenseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IDefenseClient _defenseClient;
        private readonly Guid _loggedInUser;
        public AddDefenseHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IDefenseClient defenseClient ,IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _defenseClient = defenseClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }
        /// <summary>
        /// Creates a defense newspaper (defense memo) for a case stage, validating team membership and applying required business rules before persisting the defense record.
        /// </summary>
        public async Task<Result<AddDefenseResponse>> Handle(AddDefneseCommand request, CancellationToken cancellationToken)
        {
            var ResultValidation = await new AddDefenseRequestValidator(_stringLocalizer).ValidateAsync(request.Request);
            if (!ResultValidation.IsValid)
            {
                return Result.Error(new ErrorList(ResultValidation.Errors.Select(e => e.ErrorMessage).ToList()));
            }
            if (request.Request.defenses.Count != 0 && request.Request.defenses.All(x => x.DefenseId != null))
            {
                var defenses = await _unitOfWork.Repository<CaseNewsPaperDefense>()
                                                .GetAllAsNoTracking(d => request.Request.defenses.Select(x => x.DefenseId).ToList().Contains(d.DefenseId) && 
                                                                                d.CaseNewsPaperId == request.Request.CaseNewspaperId)
                                                .ToListAsync();
                if (defenses.Count > 0)
                    return Result.Unavailable( _stringLocalizer["DefenseAlreadyAddedForNewspaper"]);
               
                foreach (var defense in request.Request.defenses)
                {
                        
                        
                        var caseDefense = new CaseNewsPaperDefense()
                        {
                            CaseNewsPaperId = request.Request.CaseNewspaperId,
                            DefenseId = defense.DefenseId ?? Guid.Empty
                        };
                        await _unitOfWork.Repository<CaseNewsPaperDefense>().AddAsync(caseDefense);
                    
                }
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
                var addDefenseResponse = new AddDefenseResponse()
                {

                    DefenseIds = request.Request.defenses.Select(d => d.DefenseId ?? Guid.Empty).ToList()

                };
                return Result.Success(addDefenseResponse, _stringLocalizer["AddedSuccessfully"]);
            }
            else
            {
                var RequestAddDefense = new RequestedAddDefenceMessage()
                {
                    NewspaperId = request.Request.CaseNewspaperId.ToString(),
                    UserID = _loggedInUser.ToString(),
                    ReferenceDefence = (int)ReferenceDefense.Legal,
                    Defences = { request.Request.defenses.Select(d => new NewspapersDefenceMessage() { DefenceText = d.DefenseText, DefenceType = d.DefenseTypeId.ToString(), DefenceJudicialPhaseId = d.JudicialPhaseId.ToString() }) }
                };

                var response = await _defenseClient.AddNewDefenseAsync(RequestAddDefense);
                if (!response.IsSucces)
                {
                    return Result.Error(new ErrorList(new List<string>() { response.Message }));
                }

                foreach (var defenseId in response.DefenceID)
                {
                    var caseDefense = new CaseNewsPaperDefense()
                    {
                        CaseNewsPaperId = request.Request.CaseNewspaperId,
                        DefenseId = Guid.Parse(defenseId)
                    };
                    await _unitOfWork.Repository<CaseNewsPaperDefense>().AddAsync(caseDefense);
                }
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var addDefenseResponse = new AddDefenseResponse()
                {

                    DefenseIds = response.DefenceID.Select(id => Guid.Parse(id)).ToList()

                };
                return Result.Success(addDefenseResponse, _stringLocalizer["AddedSuccessfully"]);
            }
        }
    }
}
