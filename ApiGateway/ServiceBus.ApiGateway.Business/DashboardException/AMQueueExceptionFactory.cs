using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class AMQueueExceptionFactory : IAMQueueExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public AMQueueExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateAMQueue(AMQueue aMQueue)
        {
           return new EntityException("Duplicate AMQueue", _stringLocalizer["DuplicateValue", aMQueue.InBondQueueName + "_" + aMQueue.OutBondQueueName], typeof(AMQueue));
        }

        public InvalidDeleteEntityException InvalidAMQueueDelete(Guid aMQueueId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(AMQueue), aMQueueId.ToString());

        }

        public EntityNotFoundException AMQueueNotFound(Guid aMQueueId)
        {
            return new EntityNotFoundException(typeof(AMQueue), aMQueueId.ToString());
        }

        public Exception InsertAMQueueError(string key,Guid id,string innerException)
        {
            throw new EntityException("Insert Or Update AMQueue Error", _stringLocalizer["InsertOrUpdateError","صف‌ها " ,key], typeof(AMQueue),id.ToString(), innerException);
        }

        public EntityException InvalidConcurrentConsumerCount(int concurrentConsumerCount)
        {
            throw new EntityException("Invalid ConcurrentConsumerCount", $" خطا در تعداد کانسیومرهای صف {concurrentConsumerCount}", typeof(AMQueue), concurrentConsumerCount.ToString());//, innerException);
        }

        public EntityException InvalidMaxIncomingRequestCount(int maxIncomingRequestCount)
        {
            throw new EntityException("Invalid ConcurrentConsumerCount", $" خطا در حداکثر درخواست ورودی {maxIncomingRequestCount}", typeof(AMQueue), maxIncomingRequestCount.ToString());//, innerException);
        }

        public EntityException InvalidMaxIncomingRequestCheckingInterval(int maxIncomingRequestCheckingInterval)
        {
            throw new EntityException("Invalid MaxIncomingRequestCheckingInterval", $" خطا در بازه چک ورودی {maxIncomingRequestCheckingInterval}", typeof(AMQueue), maxIncomingRequestCheckingInterval.ToString());//, innerException);
        }

        public EntityException InvalidMaxCount(int maxCount)
        {
            throw new EntityException("Invalid MaxCount", $" خطا حداکثر تعداد {maxCount}", typeof(AMQueue), maxCount.ToString());//, innerException);
        }

        public EntityException InvalidMaxTime(int maxTime)
        {
            throw new EntityException("Invalid MaxTime", $" خطا حداکثر مدت {maxTime}", typeof(AMQueue), maxTime.ToString());//, innerException);
        }

    }
}