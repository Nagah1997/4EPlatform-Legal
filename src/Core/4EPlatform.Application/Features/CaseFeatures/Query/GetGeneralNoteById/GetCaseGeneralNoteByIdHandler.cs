using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetGeneralNoteById
{
    public class GetCaseGeneralNoteByIdHandler : IRequestHandler<GetCaseGeneralNoteByIdQuery, Result<GetCaseGeneralNoteByIdResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;
        private readonly IUserClient userClient;

        public GetCaseGeneralNoteByIdHandler(IUnitOfWork unitOfWork , IStringLocalizer<SharedResource> stringLocalizer , IUserClient userClient)
        {
            this.unitOfWork = unitOfWork;
            this.stringLocalizer = stringLocalizer;
            this.userClient = userClient;
        }
        /// <summary>
        /// Retrieves a single general case note by its ID, enriched with author information.
        /// </summary>
        public async Task<Result<GetCaseGeneralNoteByIdResponse>> Handle(GetCaseGeneralNoteByIdQuery request, CancellationToken cancellationToken)
        {
            var Note  =await unitOfWork.Repository<CaseGeneralNote>().GetAllAsNoTracking(x => x.Id == request.Request.NoteId).FirstOrDefaultAsync();
            
            if (Note == null)     
                return Result<GetCaseGeneralNoteByIdResponse>.NotFound(stringLocalizer["NotFound"]);

            var userData = await GetUserData(new List<Guid> { Note.CreatedBy });

            var response = new GetCaseGeneralNoteByIdResponse
            {
                NoteId = Note.Id,
                Note = Note.Note,
                TeamMemberType = Note.TeamMemberType,
                CreatedBy = userData.ContainsKey(Note.CreatedBy) ? userData[Note.CreatedBy].UserName : string.Empty,
                ImageUrl = userData.ContainsKey(Note.CreatedBy) ? userData[Note.CreatedBy].ImgUrl : string.Empty,
                CreatedAt = Note.CreatedOn
            };
            return Result<GetCaseGeneralNoteByIdResponse>.Success(response);

        }
        private async Task<Dictionary<Guid, ResponseGetUserById>> GetUserData(List<Guid> Ids)
        {
            var userIds = new List<string>();
            userIds.AddRange(Ids.Select(x => x.ToString()).ToList());
            var user = await userClient.GetUsersByIds(userIds);
            return user.ToDictionary(x => Guid.Parse(x.UserId), x => x);
        }
    }
}
