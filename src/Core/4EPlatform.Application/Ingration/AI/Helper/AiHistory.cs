using System.Text.Json;

namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public class AiHistory
    {


        public static async Task<Guid?> AddyAsync(
          IUnitOfWork unitOfWork,
          Guid referenceId,
          HistoryAction action,
          object request,
          string? response,
          string? tableName = null,
          List<CaseHistoryAttachment>? attachments = null,
          Guid? CaseStageId = null,
          Guid? CaseNewsPaperId = null)
        {
            try
            {
                var history = new History
                {
                    CaseId = referenceId,
                    Action = action,
                    IsFromAi = true,
                    TableName = tableName,
                    OldValue = JsonSerializer.Serialize(request, AiJsonOptions),
                    NewValue = response,
                    CreatedOn = DateTime.Now,
                    CaseStageId = CaseStageId,
                    CaseNewsPaperId = CaseNewsPaperId,

                };

                if (attachments is not null)
                {
                    foreach (var attachment in attachments)
                    {
                        attachment.CreatedOn = DateTime.Now;
                        history.CaseHistoryAttachments.Add(attachment);
                    }
                }

                await unitOfWork.Repository<History>().AddAsync(history);
                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitAsync();

                return history.Id;
            }
            catch
            {
                // A failure to record history should not bring down the operation itself.
                await unitOfWork.RollbackAsync();
                return null;
            }
        }

        private static readonly JsonSerializerOptions AiJsonOptions = new()
        {
            // Request and response are Arabic; without this they would be stored escaped.
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };
    }
}

