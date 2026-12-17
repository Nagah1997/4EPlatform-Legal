using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.SessionModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class CaseStageSessionConfigration : GenricConfigration<CaseStageSession, Guid>
    {
    }
}
