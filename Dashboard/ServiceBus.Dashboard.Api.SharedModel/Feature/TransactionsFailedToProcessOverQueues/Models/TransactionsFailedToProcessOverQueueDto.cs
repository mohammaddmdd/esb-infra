using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.TransactionsFailedToProcessOverQueues.Models
{
    public class TransactionsFailedToProcessOverQueueDto
    {
        public long Id { get; set; }
        public string BatchTransaction { get; set; }
        public string TransactionId { get; set; }
        public string RequestId { get; set; }
        public string ExecuterZone { get; set; }
        public string TransactionKinds { get; set; }
        public string CorrelationId { get; set; }
        public DateTime InsertDate { get; set; }

    }

    public class TransactionsFailedToProcessOverQueueMapper
    {

        public static TransactionsFailedToProcessOverQueueDto Map(TransactionsFailedToProcessOverQueue model)
        {
            if(model == null)
                return new TransactionsFailedToProcessOverQueueDto();

            return new TransactionsFailedToProcessOverQueueDto 
            {
                Id = model.Id,
                BatchTransaction = model.BatchTransaction,  
                TransactionId = model.TransactionId,
                RequestId = model.RequestId,
                ExecuterZone = model.ExecuterZone,
                TransactionKinds = model.TransactionKinds,
                CorrelationId = model.CorrelationId,
                InsertDate = model.InsertDate,
            };
        }

        public static List<TransactionsFailedToProcessOverQueueDto> Map(List<TransactionsFailedToProcessOverQueue> model)
        {
            return model.Select(Map).ToList();
        }
    }
}
