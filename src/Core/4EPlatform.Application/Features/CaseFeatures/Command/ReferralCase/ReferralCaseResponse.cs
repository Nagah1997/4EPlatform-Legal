namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase
{
    public class ReferralCaseResponse
    {
        public List<Error> Errors { get; set; } = new List<Error>();

    }

    public class Error
    {
        public string? fieldID { get; set; }
        public string? ErrorMessageAr { get; set; }
    }

}
