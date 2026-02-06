namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class CheckClientBusinessRuleAccessModel
    {
        public bool InternalError { get; set; }
        public bool CanRead { get; set; }
        public bool CanCreate { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }
        public bool CanUpdateMetaData { get; set; }
        public bool WebServicAccess { get; set; }
    }

}
