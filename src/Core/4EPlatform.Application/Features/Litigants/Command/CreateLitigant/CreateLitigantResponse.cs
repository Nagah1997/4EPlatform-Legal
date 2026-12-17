namespace _4EPlatform.Application.Features.Litigants.CreateLitigant.Command
{
    public class CreateLitigantResponse
    {
        public LitigantResponseDto LitigantDto { get; set; } = null!;
    }

    public class LitigantResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? Template { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
