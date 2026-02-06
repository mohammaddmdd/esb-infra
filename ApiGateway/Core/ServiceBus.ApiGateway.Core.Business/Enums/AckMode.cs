namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum AckMode
    {
        AutoAcknowledge = 0,
        DupsOkAcknowledge = 1,
        ClientAcknowledge = 2,
        Transactional = 3,
        IndividualAcknowledge = 4
    }
}
