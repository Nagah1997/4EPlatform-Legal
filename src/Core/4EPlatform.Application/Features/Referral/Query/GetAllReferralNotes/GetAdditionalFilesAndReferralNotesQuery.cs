using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Query.GetAllReferralNotes
{
    public class GetAdditionalFilesAndReferralNotesQuery : IRequest<Result<GetAdditionalFilesAndReferralNotesResponse>>
    {
        public GetAllReferralNotesDTO _dto { get; set; }

        public GetAdditionalFilesAndReferralNotesQuery(GetAllReferralNotesDTO dto)
        {
            _dto = dto;
        }


    }
}
