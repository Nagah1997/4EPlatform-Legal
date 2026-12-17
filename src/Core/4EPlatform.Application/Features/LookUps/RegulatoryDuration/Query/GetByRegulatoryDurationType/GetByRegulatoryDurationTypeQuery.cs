using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.GetByRegulatoryDurationType;

public record GetByRegulatoryDurationTypeQuery(RegulatoryDurationType RegulatoryDurationType)
    : IRequest<Result<GetByRegulatoryDurationTypeResponse>>;