using System.Linq.Expressions;

namespace _4EPlatform.Application.Helpers.LoginUserValidation
{
    public interface ILoginUserValidation
    {
        public Task CheckLoginUserSecretLevel(List<ResponseGetLookUpSecertLevelById>? secretLevelList = null, Guid? CaseLKSecretLEvelId = null, Guid? CaseID = null);
        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmerAndMainAndActive(Guid caseId);
        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmer(Guid caseId);
        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(Guid caseId);
    }


}
