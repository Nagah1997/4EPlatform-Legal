using _4EPlatForm.Infrastrucure.Pagination;


namespace _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll
{
    public class GetLK_LkCaseStatusResponse : ResponsePagination
    {
        public List<GetAllLkCaseStatusDto> dto { get; set; }
    }
}
