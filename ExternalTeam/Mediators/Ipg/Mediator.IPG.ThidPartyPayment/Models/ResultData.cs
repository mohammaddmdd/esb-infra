using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IPG.ThidPartyPayment.Models
{
    public class ResultData
    {
        public int SeqNumber { get; set; }
        public long ReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
    }
    public class SuccessResultData : ResultData
    {
        public string CompanyName { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new SuccessResultData
            {
                CompanyName = response?.ResultData.ToString(),
                TransactionDate = response.TransDate,
                ReferenceNumber = response.ReferenceNumber.ToSafeLong(),
                SeqNumber = response.SeqNumber.ToSafeInt()
            };
        }
    }
    public class UnsuccessResultData : ResultData
    {
        internal static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new UnsuccessResultData
            {
                TransactionDate = response.TransDate,
                ReferenceNumber = response.ReferenceNumber.ToSafeLong(),
                SeqNumber = response.SeqNumber.ToSafeInt()
            };
        }
    }
}
