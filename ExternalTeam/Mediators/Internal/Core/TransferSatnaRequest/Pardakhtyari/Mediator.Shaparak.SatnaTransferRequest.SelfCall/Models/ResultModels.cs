using System.Linq;
using System.Collections.Generic;
using Mediator.Shaparak.SatnaTransferRequest.SelfCall.Models.SubModels;

namespace Mediator.Shaparak.SatnaTransferRequest.SelfCall.Models
{
    public class Result
    {
        public int status { get; set; }

        public string trackingNumber { get; set; }

        public string transactionId { get; set; }

        public long registrationDate { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(List<Error> errors, string trackingNumber, long registrationDate, int status)
        {
            return new Result
            {
                trackingNumber = trackingNumber,
                registrationDate = registrationDate,
                status = status,
                errors = errors != null && errors.Any() ? errors : null
            };
        }

        public static Result Set(List<Error> errors)
        {
            return new Result
            {
                errors = errors != null && errors.Any() ? errors : null
            };
        }
    }
}
