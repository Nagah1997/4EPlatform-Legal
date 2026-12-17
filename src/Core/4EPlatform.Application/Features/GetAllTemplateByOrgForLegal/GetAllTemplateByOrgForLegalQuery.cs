namespace _4EPlatform.Application.Features.GetAllTemplateByOrgForLegal
{
    public class GetAllTemplateByOrgForLegalQuery : IRequest<Result<GetAllTemplateByOrgForLegalResponse>>
    {
        public List<GetAllTemplateByOrgForLegalRequest> Dtos { get; set; }


        public GetAllTemplateByOrgForLegalQuery(List<GetAllTemplateByOrgForLegalRequest> dtos)
        {

            Dtos = dtos;
        }


    }
}
