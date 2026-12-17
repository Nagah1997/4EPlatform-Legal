namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal
{
    public class AddNewsPaperReferralNoteDTO
    {
        public Guid NewsPaperId { get; set; }
       
        [PreventInjection(allowNewLines: true)]
        public string Note { get; set; }
        public TeamMemberType teamMemberType { get; set; }
        public MemberAction MemberAction { get; set; } = MemberAction.Passing;

        public List<Guid>? ToUserIds { get; set; }
    }
}
