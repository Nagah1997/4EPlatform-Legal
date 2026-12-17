using _4EPlatform.Application.Protos.TemplateProtos;

namespace _4EPlatform.Application.IClientGrpc.TemplateClient
{
    public interface ITemplateClient
    {
        Task<ResponseGetDepartmentDataByIDS> GetDepartmentDataByIds(List<string> departmentIds, List<string> fieldIds, List<string> optionIds);
    }

}
