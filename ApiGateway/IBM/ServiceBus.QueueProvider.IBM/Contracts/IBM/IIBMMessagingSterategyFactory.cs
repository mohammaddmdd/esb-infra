namespace ServiceBus.QueueProvider.Contract.IBM
{
    public interface IIBMMessagingSterategyFactory
    {
        IIBMMessagingSterategy Create(IBMConnectionConfig config);
    }
}
