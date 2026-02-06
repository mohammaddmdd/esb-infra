namespace Mediator.Ex.SmartTurn.GetCenterService.Models.SubModels
{
    public class ServiceInfo
    {
        public string ServiceId { get; set; }

        public string ServiceName { get; set; }

        public static ServiceInfo Set(Data data)
        {
            if (data is null) return null;

            return new ServiceInfo
            {
                ServiceId = data.ServiceId,
                ServiceName = data.ServiceName
            };
        }
    }
}
