namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum AcknowledgementStrategy
    {
        Before = 0,
        After = 1
    }

    public enum ProcessStrategy
    {
        sync = 0 , 
        async = 1 ,
    }

    //public enum BatchStrategy
    //{
    //    Time = 0,
    //    Count = 1,
    //}
}
