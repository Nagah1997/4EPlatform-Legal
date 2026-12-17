namespace _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam
{
    public class ProcessAndCreateTeamValidation
        : AbstractValidator<ProcessAndCreateTeamRequest>
    {
        private readonly bool _isIncomingSecretary;
        public ProcessAndCreateTeamValidation(IStringLocalizer<SharedResource> localizer, bool isIncomingSecretary)
        {
            _isIncomingSecretary = isIncomingSecretary;

            When(x => !_isIncomingSecretary, () =>
            {
                RuleFor(x => x.TeamMembers)
                    .Must(HaveRequiredRoles)
                    .WithMessage(localizer["YouMustAddTeamMember"]);

                RuleFor(x => x.TeamMembers)
                    .Must(AllParticipantsHaveSameWeight)
                    .WithMessage(localizer["AllParticipantsMustHaveTheSameWeight"]);

                RuleFor(x => x.TeamMembers)
                    .Must(TotalWeightMustBe100)
                    .WithMessage(localizer["TotalWeightMustBeEqual100"]);
            });

            When(x => _isIncomingSecretary, () =>
            {
                RuleFor(x => x.TeamMembers)
                    .Must(RepresntorWeightNotExceed100)
                    .WithMessage(localizer["WeightMustNotExceed100"]);

                RuleFor(x => x.TeamMembers)
                    .Must(OnlyRepresntorAllowed)
                    .WithMessage(localizer["OnlyRepresntorAllowedInThisState"]);
            });

            RuleFor(x => x.CaseWeight)
                .GreaterThan(0)
                .WithMessage(localizer["CaseWeightMustBeGreaterThanZero"]);


        }

        private bool RepresntorWeightNotExceed100(ICollection<CreateTeamMemberDto> members)
        {
            var repWeight = members
                .Where(x => x.TeamMemberType == TeamMemberType.LegalRepresntor)
                .Sum(x => x.MemberWeight.GetValueOrDefault());

            return repWeight <= 100;
        }
        private bool OnlyRepresntorAllowed(ICollection<CreateTeamMemberDto> members)
        {
            return members.All(x => x.TeamMemberType == TeamMemberType.LegalRepresntor);
        }
        private bool HaveRequiredRoles(ICollection<CreateTeamMemberDto> members)
        {
            bool HasMainAndRep(TeamMemberType type)
            {
                var list = members.Where(x => x.TeamMemberType == type).ToList();

                return list.Any(x => !x.IsRepresntor) &&
                       list.Any(x => x.IsRepresntor);
            }

            var hasStudy = HasMainAndRep(TeamMemberType.LegalStudy);
            var hasCertified = HasMainAndRep(TeamMemberType.LegalCertified);
            var hasRepresentative = HasMainAndRep(TeamMemberType.LegalRepresntor);

            var hasParticipant = members.Any(x =>
                x.TeamMemberType == TeamMemberType.Legalparticipant);

            return hasStudy && hasCertified && hasRepresentative && hasParticipant;
        }
        private bool AllParticipantsHaveSameWeight(ICollection<CreateTeamMemberDto> members)
        {
            var participants = members
                .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant)
                .ToList();

            return participants
                .Select(x => x.MemberWeight ?? 0)
                .Distinct()
                .Count() <= 1;
        }
        private bool TotalWeightMustBe100(ICollection<CreateTeamMemberDto> members)
        {
            var participants = members
                .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant)
                .ToList();

            var participantWeight = participants
                .Select(x => x.MemberWeight ?? 0)
                .FirstOrDefault();

            var otherRolesWeight = members
                .Where(x => x.TeamMemberType != TeamMemberType.Legalparticipant)
                .Sum(x => x.MemberWeight ?? 0);

            return (participantWeight + otherRolesWeight) == 100;
        }
    }
}