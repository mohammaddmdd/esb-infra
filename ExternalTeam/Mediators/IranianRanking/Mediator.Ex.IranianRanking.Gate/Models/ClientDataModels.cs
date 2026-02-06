namespace Mediator.Ex.IranianRanking.Gate.Models
{
    public class ClientData
    {
        public int? ClientId { get; set; }
        public string Zone { get; set; }

        public static ClientData? Create(int? clientId, string zone)
            => clientId is not null || !string.IsNullOrWhiteSpace(zone)
                ? new ClientData { ClientId = clientId, Zone = zone }
                : null;
    }
}