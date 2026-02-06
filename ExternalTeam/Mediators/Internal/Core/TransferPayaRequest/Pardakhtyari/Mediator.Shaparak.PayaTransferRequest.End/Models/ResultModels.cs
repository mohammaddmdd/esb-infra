using System.Collections.Generic;
using Mediator.Shaparak.PayaTransferRequest.End.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferRequest.End.Models
{
    public class Result
    {
        public int status { get; set; }

        public string trackingNumber { get; set; }

        public string transactionId { get; set; } = "";

        public long registrationDate { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(int status, string trackingNumber, long registrationDate, List<Error> errors)
        {
            return new Result
            {
                status = status,
                trackingNumber = trackingNumber,                
                registrationDate = registrationDate,
                errors = errors
            };
        }

        public static Result Set(int status, string trackingNumber, string transactionId, long registrationDate)
        {
            return new Result
            {
                status = status,
                trackingNumber = trackingNumber,
                transactionId = transactionId,
                registrationDate = registrationDate                
            };
        }
    }
}
