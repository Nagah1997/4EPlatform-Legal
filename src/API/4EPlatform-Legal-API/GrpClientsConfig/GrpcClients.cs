using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Application.Proto;
using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Application.Protos.JudgmentPermission;
using _4EPlatform.Application.Protos.TemplateProtos;
using _4EPlatform.Application.Protos.TransactionCaseProto;
using _4EPlatform.Application.Protos.VacationsProto;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;
using _4EPlatform_studies_Aggregator.Protos.Users;
using CheckDeleteFileGrpc;
using ControlPanel.ORGHierararchy.Protos;
using ControlPanel.UserManagement.Protos;
using Notification.Aggregator.Protos;
using SercertLevelUser.UserManagement.Protos;

namespace _4EPlatform_studies_API.GrpClientsConfig
{
    public static class GrpcClients
    {

        public static void AddUserManagementGrpcClients(
            this IServiceCollection services,
            string UserManagmentUrl)
        {

            services.AddGrpcServiceClientWithClientCredentials<UserProtoService.UserProtoServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<SercertLevelUserProto.SercertLevelUserProtoClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<UserRoleTypeService.UserRoleTypeServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<PermissionGroupingService.PermissionGroupingServiceClient>(UserManagmentUrl);

        }


        public static void AddCommonGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<LookUpsService.LookUpsServiceClient>(url);
            services.AddGrpcServiceClient<VacationsProtoService.VacationsProtoServiceClient>(url);
        }

        public static void AddCategoryGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<OpeningKeysProtoServies.OpeningKeysProtoServiesClient>(url);
            services.AddGrpcServiceClient<StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient>(url);
        }
        public static void AddDefenseGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<LegalDefenceService.LegalDefenceServiceClient>(url);
        }


        public static void AddTransactionGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<TransactionCaseProtoService.TransactionCaseProtoServiceClient>(url);
        }
        public static void AddOrgHierararchyGrpcClients(this IServiceCollection services, string orgHierararchyUrl)
        {
            services.AddGrpcServiceClient<OrgMembersProtoService.OrgMembersProtoServiceClient>(orgHierararchyUrl);
        }
        public static void AddNotificationGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClientWithClientCredentials<ReceivedNotificationServices.ReceivedNotificationServicesClient>(url);

        }
        public static void AddLegalPermissionClient(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<LegalPermissionActionService.LegalPermissionActionServiceClient>(url);
            services.AddGrpcServiceClient<LegalPermissionProtoService.LegalPermissionProtoServiceClient>(url);
        }
        public static void DocumentArchiveClient(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<CheckDeleteFiles.CheckDeleteFilesClient>(url);

        }
        public static void AddTemplateGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<TemplateServerService.TemplateServerServiceClient>(url);
        }



        public static void AddStudyGrpcClients(this IServiceCollection services, string StudyManagmentUrl)
        {
            services.AddGrpcServiceClient<StudyPermissionProtoServies.StudyPermissionProtoServiesClient>(StudyManagmentUrl);
        }
        public static void AddBlogGrpcClients(this IServiceCollection services, string BlogManagmentUrl)
        {
            services.AddGrpcServiceClient<JudgmentPermissionProtoService.JudgmentPermissionProtoServiceClient>(BlogManagmentUrl);
        }
    }
}
