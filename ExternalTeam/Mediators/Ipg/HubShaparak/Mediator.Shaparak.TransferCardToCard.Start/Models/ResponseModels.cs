
using Mediator.Shaparak.TransferCardToCard.Start.Extensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Shaparak.TransferCardToCard.Start.Models
{
    public class Response
    {
        public string trackingNumber { get; set; }
        public long registrationDate { get; set; }
        public long transactionDate { get; set; }
        public int stan { get; set; }
        public int amount { get; set; }
        public string rrn { get; set; }
        public string additionalResponseData { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }

        public static Response Create(int status, string trackingNumber, int amount, List<Errors> errorList)
        {
            return new Response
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
