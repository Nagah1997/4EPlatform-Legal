namespace _4EPlatform.Application.Helpers.TeamMemberIndex
{
    public static class ReOrderHelper
    {
        /// <summary>
        /// Helper class responsible for re-ordering team members and assigning index values
        /// based on their priority, role type, and whether they are main members or representatives.
        /// Also validates that no duplicate users exist across all team member roles.
        /// </summary>
        public static string? ReOrderTeamMembers(List<CaseTeamMember> members)
        {
            if (members == null || !members.Any())
                return null;

            bool hasDuplicate = members
             .Where(x => x.State != State.Deleted && x.UserId != Guid.Empty)
             .GroupBy(x => x.UserId)
             .Any(g => g.Count() > 1);

            if (hasDuplicate)
                return "DuplicateTeamMember";

            var priorityOrder = new List<TeamMemberType>
            {
                TeamMemberType.TechnicalOffice,
                TeamMemberType.SecretaryTechnicalOffice,
                TeamMemberType.LegalSecretary,
                TeamMemberType.LegalSupervisor,
                TeamMemberType.LegalStudy,
                TeamMemberType.Legalparticipant,
                TeamMemberType.LegalCertified,
                TeamMemberType.LegalRepresntor
            };

            int currentIndex = 1;

            foreach (var type in priorityOrder)
            {
                var group = members
                    .Where(x => x.TeamMemberType == type && x.State != State.Deleted)
                    .ToList();

                if (!group.Any())
                    continue;

                bool hasRepresentative = group.Any(x => x.IsRepresntor);
                bool hasMain = group.Any(x => !x.IsRepresntor);

                if (hasRepresentative && hasMain)
                {
                    foreach (var member in group)
                    {
                        member.Index = currentIndex;
                    }

                    currentIndex++;
                }
                else
                {
                    foreach (var member in group)
                    {
                        member.Index = currentIndex;
                        currentIndex++;
                    }
                }
            }
            return null;
        }
    }
}