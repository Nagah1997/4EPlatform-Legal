namespace _4EPlatform.Application.Features.Litigants.Query.GetSettBureau
{
    public class GetSettBureauResponse
    {
        public SettBureauDto? settBureauDto { get; set; }
    }

    public class SettBureauDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? IdentityTypeName { get; set; }
        public bool IsBureau { get; set; } //هل هو الديوان أم لا
    }

}

