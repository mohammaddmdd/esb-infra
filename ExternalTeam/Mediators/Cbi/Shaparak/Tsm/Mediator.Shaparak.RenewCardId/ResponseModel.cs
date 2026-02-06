using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.Shaparak.RenewCardId
{
    public class ShaparakResponse
    {
        public string trackingNumber { get; set; }
        public string transactionId { get; set; }
        public long registrationDate { get; set; }
        public long cardId { get; set; }
        public long referenceExpiryDate { get; set; }
        public int status { get; set; }
        public IEnumerable<ShaparakError> errors { get; set; }

        public static string SetResponseModel(ShaparakResponse responseModel)
        {
            return new ShaparakResponse
            {
                errors = responseModel.errors
            }.ToJson();
        }
    }

    public class ShaparakError
    {
        public int errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }
    }
}
