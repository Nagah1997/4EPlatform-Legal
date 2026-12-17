using _4EPlatform.Application.IClientGrpc.TemplateClient;
using _4EPlatform.Application.Protos.TemplateProtos;

namespace _4EPlatform.Infrastructure.ClientGrpc.Template
{
    public class TemplateClient : ITemplateClient
    {
        private readonly TemplateServerService.TemplateServerServiceClient _client;

        public TemplateClient(
            TemplateServerService.TemplateServerServiceClient client)
        {
            _client = client;
        }

        public async Task<ResponseGetDepartmentDataByIDS> GetDepartmentDataByIds(List<string> departmentIds, List<string> fieldIds, List<string> optionIds)
        {
            var request = new RequestGetDepartmentDataByIDS();

            if (departmentIds.Count > 0)
            {
                request.DepartmentsIds.AddRange(departmentIds.Distinct());
            }

            if (fieldIds.Count > 0)
            {
                request.FieldIds.AddRange(fieldIds.Distinct());
            }

            if (optionIds.Count > 0)
            {
                request.OptionIds.AddRange(optionIds.Distinct());
            }

            return await _client.GetDepartmentDataByIDSAsync(request);
        }
    }
}