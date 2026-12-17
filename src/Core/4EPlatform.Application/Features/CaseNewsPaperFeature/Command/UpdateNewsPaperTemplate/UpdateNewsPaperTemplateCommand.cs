namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.UpdateNewsPaperTemplate
{
    public class UpdateNewsPaperTemplateCommand : IRequest<Result<UpdateNewsPaperTemplateResponse>>
    {
       
        public Guid CaseNewsPaperId { get; set; }

   
        public UpdateNewsPaperTemplateRequest Request { get; set; }

    
        public UpdateNewsPaperTemplateCommand(Guid Id, UpdateNewsPaperTemplateRequest request)
        {
            CaseNewsPaperId = Id;
            Request = request;
        }
    }
    
    }

