using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels
{
    public class QueueResponseMessageModel
    {
        public int StatusCode { get; set; }

        public string ContentType { get; set; }

        public object Body { get; set; }

        public List<Header> Headers { get; set; }

        public static QueueResponseMessageModel Create(DispatcherMessage dispatcherMessage, object  esbResponse,double esbProgressTime)
        {
            return new QueueResponseMessageModel {
                Body = esbResponse,
                StatusCode = (int)dispatcherMessage.StatusCode,
                ContentType = dispatcherMessage.ContentType,
                Headers = new List<Header>
                {
                    new Header()
                    {
                        Key="EsbProgressTime",
                        Value = esbProgressTime.ToString()
                    }
                }
            };
        }
    }

    public class QueueResponseMessageModelWithClaim : QueueResponseMessageModel
    {
        public object Claim { get; set; }
        public object TransactionClaim { get; set; }
    }

    public class Header
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
