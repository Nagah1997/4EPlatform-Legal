namespace _4EPlatform.Application.Features.CaseStageFeaure.DTO
{
    public class AddCaseStageFromSecrterDTO
    {
        public Guid CaseID { get; set; }
        public ExectionDocument ExectionDocument { get; set; } // سند التنفيذ
        public bool Isclaimed { get; set; }
        [PreventInjection(allowNewLines: true)]
        public String? GudgeNumber { get; set; }

        public Guid PleadingID { get; set; }

        public IFormFile? File { get; set; }

        public Guid LkCaseStatusID { get; set; }

        public EnemyNewspaperDTO? EnemyNewspaper { get; set; }

        public Guid? CaseStageId { get; set; }
    }

    public class EnemyNewspaperDTO
    {
        public IFormFile? EnemyNewspaperFile { get; set; }
    }

}