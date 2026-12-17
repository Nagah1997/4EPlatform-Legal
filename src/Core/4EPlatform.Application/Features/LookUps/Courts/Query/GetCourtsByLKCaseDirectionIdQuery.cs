using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.LookUps.Courts.Query;

public record GetCourtsByLKCaseDirectionIdQuery(Guid CaseDirectionId) : IRequest<Result<List<GetCourtByLKCaseDirectionIdResponse>>>;