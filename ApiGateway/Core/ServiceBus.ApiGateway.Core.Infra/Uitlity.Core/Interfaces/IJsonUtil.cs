
namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IJsonUtil
    {
        string ToJson(object value);
        object Deserialize(string value);
        T Deserialize<T>(string value);
    }
}
