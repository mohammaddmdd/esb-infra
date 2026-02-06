

using Mediator.Shaparak.GetCardInformation.Start.Extensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Shaparak.GetCardInformation.Start.Models
{
    public class ShaparakResponse
    {
        public string trackingNumber { get; set; }
        public long registrationDate { get; set; }
        public long transactionDate { get; set; }
        public int stan { get; set; }
        public int amount { get; set; }
        public string rrn { get; set; }
        public string additionalResponseData { get; set; }
        public string cardHolderName { get; set; }
        public string approvalCode { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }

        public static ShaparakResponse Create(string trackingNumber, List<Errors> errorList, int status, int amount)
        {
            return new ShaparakResponse
            {
                trackingNumber = trackingNumber,
                registrationDate = DateTime.UtcNow.ToTotalMilliseconds(),
                amount = !errorList.Any(x => x.referenceName == "amount") ? amount : 0,
                status = status,
                errors = errorList
            };
        }
    }
    public class Errors
    {
        public int errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }

        public static Errors Create(int errorCode, string errorDesc, string extraData, string originalValue, string referenceName)
        {
            return new Errors
            {
                errorCode = errorCode,
                errorDescription = errorDesc,
                extraData = extraData,
                originalValue = originalValue,
                referenceName = referenceName
            };
        }
    }
}
