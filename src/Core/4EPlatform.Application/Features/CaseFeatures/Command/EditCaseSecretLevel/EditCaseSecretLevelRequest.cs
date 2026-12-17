

using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseSecretLevel
{
    public class EditCaseSecretLevelRequest
    {
        public Guid CaseId { get; set; }
        public Guid? LKSecertLevelId { get; set; } // 
        public List<SeCertLevelUpdateRequest> allSeCertLevel { get; set; } = new List<SeCertLevelUpdateRequest>();

    }

   
    
}
