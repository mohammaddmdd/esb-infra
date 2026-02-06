namespace Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models.SubModels
{
    public class ClientData
    {
        public int? ClientId { get; set; }

        public string Zone { get; set; }

        public static ClientData Create(int? clientId, string zone)
        {
            if (clientId is null && string.IsNullOrWhiteSpace(zone))
                return null;

            return new ClientData { ClientId = clientId, Zone = zone };
        }
    }
}
