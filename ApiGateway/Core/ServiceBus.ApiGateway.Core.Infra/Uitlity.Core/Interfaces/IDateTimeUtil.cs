using System;

namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IDateTimeUtil
    {
        string GetLongPersianDate(DateTime date);
        string GetShortPersianDate(DateTime date);
        
    }
}
