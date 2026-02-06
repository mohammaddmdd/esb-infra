using System;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class EnumUtil : IEnumUtil
    {
       public  T ParseEnum<T>(string value)
       {
           return (T)Enum.Parse(typeof(T), value, true);
       }
    }
}
