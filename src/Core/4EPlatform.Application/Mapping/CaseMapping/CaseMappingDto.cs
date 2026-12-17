using _4EPlatform.Application.Features.CaseFeatures.Query.Dto;
using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatform.Application.Proto;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;

namespace _4EPlatform.Application.Mapping.CaseMapping
{
    public class CaseMappingDto : ICaseMappingDto
    {
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookupClient;
        private readonly IStudyCategoryClient _studyCategoryClient;
        private readonly IOpeningKeyClient _openingKeyClient;

        public CaseMappingDto(
            IUserClient userClient,
            ILookupClient lookupClient,
            IStudyCategoryClient studyCategoryClient,
            IOpeningKeyClient openingKeyClient)
        {
            _userClient = userClient;
            _lookupClient = lookupClient;
            _studyCategoryClient = studyCategoryClient;
            _openingKeyClient = openingKeyClient;
        }

        public async Task MapExternalData(params CaseDetailsDto[] caseDetailsDtos)
        {
            var casesList = caseDetailsDtos.ToList();

            var userDataTask = FetchAndMapUsers(casesList);
            var secretLevelAttachmentTask = FetchAndMapSecretLevelAttachment(casesList);
            var attachmentTypesTask = FetchAndMapAttachmentTypes(casesList);
            var categoriesTask = FetchAndMapCategories(casesList);
            var openingKeysTask = FetchAndMapOpeningKeys(casesList);

            await Task.WhenAll(
                userDataTask,
                secretLevelAttachmentTask,
                attachmentTypesTask,
                categoriesTask,
                openingKeysTask);

            var userClientsDict = userDataTask.Result;
            var secretLevelAttachmentDict = secretLevelAttachmentTask.Result;
            var attachmentTypesDict = attachmentTypesTask.Result;
            var categories = categoriesTask.Result;
            var openingKeysDict = openingKeysTask.Result;

            StitchMainData(
                casesList,
                userClientsDict,
                secretLevelAttachmentDict,
                attachmentTypesDict,
                categories,
                openingKeysDict);
        }

        private async Task<Dictionary<Guid, ResponseGetUserById>> FetchAndMapUsers(List<CaseDetailsDto> caseDetailsDtos)
        {
            var userIds = new HashSet<Guid>();

            foreach (var referral in caseDetailsDtos.SelectMany(c => c.CaseReferrals ?? []).Where(r => r.UserId.HasValue && r.UserId.Value != Guid.Empty))
            {
                userIds.Add(referral.UserId!.Value);
            }

            foreach (var referral in caseDetailsDtos.SelectMany(c => c.CaseReferrals ?? []).Where(r => r.CreatedBy.HasValue && r.CreatedBy.Value != Guid.Empty))
            {
                userIds.Add(referral.CreatedBy!.Value);
            }

            if (!userIds.Any())
                return new Dictionary<Guid, ResponseGetUserById>();

            var userClients = await _userClient.GetUsersByIds(userIds.Select(id => id.ToString()).ToList());

            return userClients.ToDictionary(u =>
            {
                Guid.TryParse(u.UserId, out Guid result);
                return result;
            }, u => u);
        }

        private async Task<Dictionary<Guid, ResponseGetLookUpSecertLevelById>> FetchAndMapSecretLevelAttachment(List<CaseDetailsDto> caseDetailsDtos)
        {
            var lKSecretLevelIds = new List<string>();

            foreach (var caseDto in caseDetailsDtos)
            {
                if (caseDto.LKSecertLevelId.HasValue)
                {
                    lKSecretLevelIds.Add(caseDto.LKSecertLevelId.Value.ToString());
                }

                if (caseDto.AttachmentCases != null)
                {
                    var attachmentSecretLevelIds = caseDto.AttachmentCases
                        .Where(a => a.LkSecretLevelId.HasValue)
                        .Select(a => a.LkSecretLevelId!.Value.ToString());
                    lKSecretLevelIds.AddRange(attachmentSecretLevelIds);
                }
            }

            if (!lKSecretLevelIds.Any())
                return new Dictionary<Guid, ResponseGetLookUpSecertLevelById>();

            var secretLevels = await _lookupClient.GetListOfSecretLevelAsync(lKSecretLevelIds.Distinct().ToList());

            return secretLevels.ToDictionary(kvp =>
            {
                Guid.TryParse(kvp.Id, out Guid result);
                return result;
            }, kvp => kvp);
        }

        private async Task<Dictionary<Guid, ResponseGetLookUpById>> FetchAndMapAttachmentTypes(List<CaseDetailsDto> caseDetailsDtos)
        {
            var lKAttachmentTypeIds = new List<string>();

            foreach (var caseDto in caseDetailsDtos)
            {
                if (caseDto.AttachmentCases != null)
                {
                    var attachmentTypeIds = caseDto.AttachmentCases
                        .Where(a => a.LkAttachmentTypeId.HasValue)
                        .Select(a => a.LkAttachmentTypeId!.Value.ToString());
                    lKAttachmentTypeIds.AddRange(attachmentTypeIds);
                }
            }

            if (!lKAttachmentTypeIds.Any())
                return new Dictionary<Guid, ResponseGetLookUpById>();

            var attachmentTypes = await _lookupClient.GetListLkAttachmentTypeAsync(lKAttachmentTypeIds.Distinct().ToList());

            return attachmentTypes.ToDictionary(s =>
            {
                Guid.TryParse(s.Id, out Guid result);
                return result;
            }, s => s);
        }

        private async Task<List<StudyCategoriesDataProto>> FetchAndMapCategories(List<CaseDetailsDto> caseDetailsDtos)
        {
            var categoryIds = new List<string>();

            foreach (var caseDto in caseDetailsDtos)
            {
                if (caseDto.CaseCategories != null)
                {
                    var ids = caseDto.CaseCategories
                        .Where(c => c.CategoryId != Guid.Empty)
                        .Select(c => c.CategoryId.ToString());
                    categoryIds.AddRange(ids);
                }
            }

            if (!categoryIds.Any())
                return [];

            var categories = await _studyCategoryClient.GetCategoriesByIds(categoryIds.Distinct().ToList());

            return categories;
        }

        private async Task<Dictionary<Guid, OpeningKeyFileDataProto>> FetchAndMapOpeningKeys(List<CaseDetailsDto> caseDetailsDtos)
        {
            var openingKeyIds = new List<string>();

            foreach (var caseDto in caseDetailsDtos)
            {
                if (caseDto.CaseOpeningKeys != null)
                {
                    var ids = caseDto.CaseOpeningKeys
                        .SelectMany(ok => ok.OpeningKeys ?? [])
                        .Where(ok => ok.Id != Guid.Empty)
                        .Select(ok => ok.Id.ToString());
                    openingKeyIds.AddRange(ids);
                }
            }

            if (!openingKeyIds.Any())
                return new Dictionary<Guid, OpeningKeyFileDataProto>();

            var openingKeys = await _openingKeyClient.GetOpeningKeysByIds(openingKeyIds.Distinct().ToList());

            return openingKeys.ToDictionary(ok =>
            {
                Guid.TryParse(ok.Id, out Guid result);
                return result;
            }, ok => ok);
        }

        private void StitchMainData(
            List<CaseDetailsDto> caseDetailsDtos,
            Dictionary<Guid, ResponseGetUserById> userClientsDict,
            Dictionary<Guid, ResponseGetLookUpSecertLevelById> secretLevelAttachmentDict,
            Dictionary<Guid, ResponseGetLookUpById> attachmentTypesDict,
            List<StudyCategoriesDataProto> categories,
            Dictionary<Guid, OpeningKeyFileDataProto> openingKeysDict)
        {
            foreach (var caseDto in caseDetailsDtos)
            {
                if (caseDto.LKSecertLevelId.HasValue &&
                    secretLevelAttachmentDict.TryGetValue(caseDto.LKSecertLevelId.Value, out var caseSecretLevel))
                {
                    caseDto.SecretLevelNameAr = caseSecretLevel.NameAr;
                    caseDto.SecretLevelNameEn = caseSecretLevel.NameEn;
                }

                if (caseDto.AttachmentCases != null)
                {
                    foreach (var attachmentDto in caseDto.AttachmentCases)
                    {
                        if (attachmentDto.LkSecretLevelId.HasValue &&
                            secretLevelAttachmentDict.TryGetValue(attachmentDto.LkSecretLevelId.Value, out var secretLevel))
                        {
                            attachmentDto.LKSecretLevelNameEn = secretLevel.NameEn;
                            attachmentDto.LkSecretLevelNameAr = secretLevel.NameAr;
                        }

                        if (attachmentDto.LkAttachmentTypeId.HasValue &&
                            attachmentTypesDict.TryGetValue(attachmentDto.LkAttachmentTypeId.Value, out var attachmentType))
                        {
                            attachmentDto.LKAttachmentTypeEn = attachmentType.NameEn;
                            attachmentDto.LKAttachmentTypeAr = attachmentType.NameAr;
                        }
                    }
                }

                if (caseDto.CaseCategories != null && categories.Count > 0)
                {
                    caseDto.CaseCategories = caseDto.CaseCategories
                        .Select(c => c.CategoryId.ToString())
                        .Select(id => FindFullCategoryTree(categories, id))
                        .Where(tree => tree != null && tree.CategoryId != Guid.Empty)
                        .GroupBy(tree => tree!.CategoryId)
                        .Select(g => g.First()!)
                        .ToList();
                }

                if (caseDto.CaseOpeningKeys != null)
                {
                    var requestedOpeningKeyIds = caseDto.CaseOpeningKeys
                        .SelectMany(ok => ok.OpeningKeys ?? [])
                        .Where(ok => ok.Id != Guid.Empty)
                        .Select(ok => ok.Id)
                        .ToHashSet();

                    var groupedOpeningKeys = new List<CaseOpeningKeyDto>();

                    foreach (var openingKey in openingKeysDict.Values)
                    {
                        var matchedOpeningKeys = openingKey.OpeningKeys?
                            .Where(ok => Guid.TryParse(ok.Id, out var openingKeyId) && requestedOpeningKeyIds.Contains(openingKeyId))
                            .Select(ok => new CaseOpeningKeyItemDto
                            {
                                Id = Guid.TryParse(ok.Id, out var id) ? id : Guid.Empty,
                                Name = ok.Name,
                                ClassificationsType = ok.ClassificationsType
                                    .Select(ct => (ClassificationsType)ct)
                                    .Distinct()
                                    .ToList()
                            })
                            .Where(ok => ok.Id != Guid.Empty)
                            .ToList() ?? [];

                        if (matchedOpeningKeys.Count > 0)
                        {
                            groupedOpeningKeys.Add(new CaseOpeningKeyDto
                            {
                                Id = Guid.TryParse(openingKey.Id, out var fileId) ? fileId : Guid.Empty,
                                OpeningKeyFileName = openingKey.Name,
                                OpeningKeys = matchedOpeningKeys
                            });
                        }
                    }

                    caseDto.CaseOpeningKeys = groupedOpeningKeys
                        .Where(ok => ok.Id != Guid.Empty)
                        .ToList();
                }

                if (caseDto.CaseReferrals != null)
                {
                    foreach (var referralDto in caseDto.CaseReferrals)
                    {
                        if (referralDto.UserId.HasValue &&
                            referralDto.UserId.Value != Guid.Empty &&
                            userClientsDict.TryGetValue(referralDto.UserId.Value, out var userInfo))
                        {
                            referralDto.UserName = userInfo.FirstName + " " + userInfo.SecondName + " " + userInfo.ThirdName;
                            referralDto.UserImage = userInfo.ImgUrl;
                        }

                        if (referralDto.CreatedBy.HasValue &&
                            referralDto.CreatedBy.Value != Guid.Empty &&
                            userClientsDict.TryGetValue(referralDto.CreatedBy.Value, out var createdByUserInfo))
                        {
                            referralDto.CreatedByUserName = createdByUserInfo.FirstName + " " + createdByUserInfo.SecondName + " " + createdByUserInfo.ThirdName;
                            referralDto.CreatedByUserImage = createdByUserInfo.ImgUrl;
                        }
                    }
                }
            }
        }

        private bool FindPath(StudyCategoriesDataProto node, string targetId, List<StudyCategoriesDataProto> path)
        {
            if (node == null) return false;

            path.Add(node);

            if (node.Id != null && node.Id.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                return true;

            foreach (var child in node.StudyCategory)
            {
                if (FindPath(child, targetId, path))
                    return true;
            }

            path.RemoveAt(path.Count - 1);
            return false;
        }

        private CaseCategoryDto BuildTreeFromPath(List<StudyCategoriesDataProto> path)
        {
            CaseCategoryDto? root = null;
            CaseCategoryDto? current = null;

            foreach (var level in path)
            {
                var dto = new CaseCategoryDto
                {
                    CategoryId = Guid.TryParse(level.Id, out Guid id) ? id : Guid.Empty,
                    NameAr = level.NameAr,
                    NameEn = level.NameEn,
                    ClassificationsType = level.ClassificationsTypes.Select(ct => (ClassificationsType)ct).Distinct().ToList(),
                    StudyCategories = new List<CaseCategoryDto>()
                };

                if (root == null) root = dto;
                else current!.StudyCategories.Add(dto);

                current = dto;
            }

            return root!;
        }

        private CaseCategoryDto? FindFullCategoryTree(IEnumerable<StudyCategoriesDataProto> roots, string targetId)
        {
            foreach (var root in roots)
            {
                var path = new List<StudyCategoriesDataProto>();
                if (FindPath(root, targetId, path))
                    return BuildTreeFromPath(path);
            }
            return null;
        }
    }
}