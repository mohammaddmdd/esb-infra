namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum IBMMqPropertyType
    {
        String = 0,
        Bool = 1,
        Int = 2,
        DateTime = 3,
        Long = 4
    }

    public enum IBMAsyncExceptions
    {
        ASYNC_EXCEPTIONS_ALL = -1,//default 
        ASYNC_EXCEPTIONS_CONNECTIONBROKEN = 1
    }

    public enum IBMBindingOptions
    {
        MQCNO_STANDARD_BINDING = 0,
        MQCNO_FASTPATH_BINDING = 1,
        MQCNO_SHARED_BINDING = 256,
        MQCNO_ISOLATED_BINDING = 512,
        MQCNO_LOCAL_BINDING = 1024,
        MQCNO_CLIENT_BINDING = 2048,
    }

    public enum IBMDeliveryMode
    {
        NonPersistent = 0,
        Persistent = 1,
    }

    public enum IBM_MQIA_Q_Type
    {
        MQQT_LOCAL = 1,
        MQQT_MODEL = 2,
        MQQT_ALIAS = 3,
        MQQT_REMOTE = 6,
        MQQT_CLUSTER = 7,
    }
    public enum IBMAcknowledgeMode
    {
        AutoAcknowledge = 1,
        ClientAcknowledge,
        DupsOkAcknowledge,
        SessionTransacted
    }
}
