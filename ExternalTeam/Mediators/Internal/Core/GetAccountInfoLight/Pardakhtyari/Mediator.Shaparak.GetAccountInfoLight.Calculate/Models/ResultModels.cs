using Mediator.Shaparak.GetAccountInfoLight.Calculate.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.GetAccountInfoLight.Calculate.Models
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
    }
}
