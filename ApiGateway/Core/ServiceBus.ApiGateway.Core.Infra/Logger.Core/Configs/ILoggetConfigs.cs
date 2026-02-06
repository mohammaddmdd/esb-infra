namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Configs
{
    public interface ILoggetConfigs<T> where T : class
    {
        string FileName { get;  }
        string Layout { get;  }
    }
}
