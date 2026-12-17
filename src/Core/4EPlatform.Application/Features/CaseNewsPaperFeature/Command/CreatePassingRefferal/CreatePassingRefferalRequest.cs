using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePassingRefferal
{
    public class CreatePassingRefferalRequest
    {
        public AddNewsPaperReferralNoteDTO addNewsPaperReferralNoteDTO { get; set; }

        public CreatePassingRefferalRequest(AddNewsPaperReferralNoteDTO addNewsPaperReferralNoteDTO)
        {
            this.addNewsPaperReferralNoteDTO = addNewsPaperReferralNoteDTO;
        }

    }
}
