using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails;

namespace _4EPlatform.Application.Helpers.Validation
{
    public class SecretLevelValidation(IStringLocalizer<SharedResource> _sharedLocalizer)
    {
        public Result CheckSercrtLevel(List<SeCertLevelUpdateRequest> allSeCertLevel, Guid secretLevelNewId, Guid? CurrentLKSecretLevelId)
        {
            if (allSeCertLevel != null && allSeCertLevel.Any())
            {
                var secretLevelNew = allSeCertLevel.FirstOrDefault(sl => sl.Id == secretLevelNewId);

                if (secretLevelNew != null)
                {
                    var secretLevelCurrent = allSeCertLevel.FirstOrDefault(sl => sl.Id == CurrentLKSecretLevelId); ;

                    if (secretLevelCurrent != null)
                    {

                        if (secretLevelNew.Index < secretLevelCurrent.Index)
                        {
                            return Result.Error(_sharedLocalizer["The level of confidentiality cannot be reduced below the current level."]);
                        }
                    }

                }


            }
            return Result.Success();

        }
    }
}

