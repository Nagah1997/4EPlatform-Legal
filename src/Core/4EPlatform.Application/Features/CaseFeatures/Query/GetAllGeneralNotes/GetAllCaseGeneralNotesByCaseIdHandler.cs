using _4EPlatform.Application.Helpers.LoginUserValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllGeneralNotes
{
    public class GetAllCaseGeneralNotesByCaseIdHandler : IRequestHandler<GetAllCaseGeneralNotesByCaseIdQuery, Result<GetAllCaseGeneralNotesByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUserClient _userClient;
        private readonly ILoginUserValidation _userValidation;
        private readonly Guid _LoggedIn;
        private  ResponsePagination _ResponsePagination;


        public GetAllCaseGeneralNotesByCaseIdHandler(IUnitOfWork unitOfWork , IStringLocalizer<SharedResource> stringLocalizer , IUserClient userClient , IHttpContextAccessor httpContext ,ILoginUserValidation userValidation)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _userClient = userClient;
            _userValidation = userValidation;
            _LoggedIn = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            _ResponsePagination = new ResponsePagination();

        }
        /// <summary>
        /// Retrieves a paginated list of general notes for a specific case,
        /// enriched with author information, after verifying the logged-in user is a team member.
        /// </summary>
        public async Task<Result<GetAllCaseGeneralNotesByCaseIdResponse>> Handle(GetAllCaseGeneralNotesByCaseIdQuery request, CancellationToken cancellationToken)
        {
       
            var Case = await _unitOfWork.Repository<Case>()
                                                   .GetAllAsNoTracking(x => x.Id == request.Request.CaseId)
                                                   .Include(x=>x.CaseTeamMembers)
                                                   .FirstOrDefaultAsync();
            if (Case == null)
                return Result<GetAllCaseGeneralNotesByCaseIdResponse>.NotFound(_stringLocalizer["CaseNotFound"]);

            if(!Case.CaseTeamMembers.Any(x=> x.UserId == _LoggedIn))
                return Result<GetAllCaseGeneralNotesByCaseIdResponse>.Forbidden(_stringLocalizer["NotAuthorizedToSeeGeneralNoteForThisCase"]);

          var GeneralNotes= await _unitOfWork.Repository<CaseGeneralNote>()
                                                   .GetAllAsNoTracking(x => x.CaseId == request.Request.CaseId, 
                                                                       request.Request.PageIndex, 
                                                                       request.Request.PageSize, ref _ResponsePagination)
                                                   .ToListAsync();

            var UserIds = GeneralNotes.Select(x => x.CreatedBy).ToList();

            var  Users = await GetUserData(UserIds);

            var CaseGeneralNotes = GeneralNotes.Select(x => new CaseGeneralNoteDto
            { 
                Id = x.Id,
                Note = x.Note,
                CreatedBy = Users.ContainsKey(x.CreatedBy) ? Users[x.CreatedBy].UserName : string.Empty,
                ImageUrl = Users.ContainsKey(x.CreatedBy) ? Users[x.CreatedBy].ImgUrl : string.Empty,
                CreatedOn = x.CreatedOn,
                TeamMemberType = x.TeamMemberType
            }).ToList();

            var response = new GetAllCaseGeneralNotesByCaseIdResponse
            {
                CaseGeneralNotes = CaseGeneralNotes,
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalItems = _ResponsePagination.TotalItems,
                TotalPages = _ResponsePagination.TotalPages
            };
            return Result<GetAllCaseGeneralNotesByCaseIdResponse>.Success(response, _stringLocalizer["RetrievedSuccessfully"]);

        }
        private async Task<Dictionary<Guid, ResponseGetUserById>> GetUserData(List<Guid> Ids)
        {
            var userIds = new List<string>();
            userIds.AddRange(Ids.Select(x => x.ToString()).ToList());
            var user = await _userClient.GetUsersByIds(userIds);
            return user.ToDictionary(x => Guid.Parse(x.UserId), x => x);
        }
    }
}
