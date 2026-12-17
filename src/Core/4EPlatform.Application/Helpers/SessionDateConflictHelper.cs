using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Helpers
{
    public static class SessionDateConflictHelper
    {
        /// <summary>
        /// Checks in-memory if the stage already has a session on the same date.
        /// Call after the caseStage is already loaded with its sessions included.
        /// </summary>
        public static bool HasConflict(IEnumerable<CaseStageSession> existingSessions, DateTime sessionDate, Guid? excludeSessionId = null)
        {
            return existingSessions.Any(x =>
                x.SessionDate.Date == sessionDate.Date &&
                (!excludeSessionId.HasValue || x.Id != excludeSessionId.Value));
        }
    }
}