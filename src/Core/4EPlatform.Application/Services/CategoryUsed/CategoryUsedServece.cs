using _4EPlatform.Application.Proto;

namespace _4EPlatform.Application.Services.CategoryUsed
{
    public class CategoryUsedServece : OpeningKeysProtoServies.OpeningKeysProtoServiesBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public CategoryUsedServece(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
        }

        public async override Task<IslegalCategoryUsedResponseProto> IsCategoryUsed(IslegalCategoryUsedRequestProto requestProto, ServerCallContext context)
        {
            var IsFound = await _unitOfWork.Repository<CaseCategory>().GetAllAsNoTracking(a => a.CategoryId.ToString().ToLower() == requestProto.Id.ToLower()).AnyAsync();

            var res = new IslegalCategoryUsedResponseProto();
            res.StudyCategories = IsFound;

            return res;

        }

        /// <summary>
        /// Checks whether an opening key is linked to any case, so the category service can block its deletion.
        /// An opening key counts as used when an active (non-deleted) link exists to a non-deleted case.
        /// </summary>
        public async override Task<IsLegalOpeningKeyUsedResponseProto> IsOpeningKeyUsed(IsLegalOpeningKeyUsedRequestProto request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.Id, out Guid openingKeyId))
            {
                throw new RpcException(new Grpc.Core.Status(StatusCode.InvalidArgument, "Invalid opening key id"));
            }

            var isUsed = await _unitOfWork.Repository<CaseOpeningKey>()
                .GetAllAsNoTracking(x => x.OpeningKeyId == openingKeyId && x.State != State.Deleted && x.Case.State != State.Deleted)
                .AnyAsync(context.CancellationToken);

            return new IsLegalOpeningKeyUsedResponseProto { IsUsed = isUsed };
        }
    }
}
