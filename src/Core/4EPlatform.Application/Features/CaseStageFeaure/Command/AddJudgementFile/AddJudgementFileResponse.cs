namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile
{
    public class AddJudgementFileResponse
    {
        public AddJudgementFileResponseDto AddJudgementFileDto { get; set; } = null!;
    }

    public class AddJudgementFileResponseDto
    {
        public Guid Id { get; set; }
    }
}
