using _4EPlatform.Application.Features.Referral.DTO;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.Referral.Query.GetAllReferralNotes
{
    public class GetAdditionalFilesAndReferralNotesResponse
    {
        public List<GetAllReferralNotesResponseDTO> getAllReferralNotesResponseDTOs { get; set; }
        public List<GetAllAdditionAttachmentDTO> GetAllAdditionAttachmentDTOs { get; set; }
        public ResponsePagination ReferalResponsePagination { get; set; } = new ResponsePagination();
        public ResponsePagination AttachmentResponsePagination { get; set; } = new ResponsePagination();

    }
}
