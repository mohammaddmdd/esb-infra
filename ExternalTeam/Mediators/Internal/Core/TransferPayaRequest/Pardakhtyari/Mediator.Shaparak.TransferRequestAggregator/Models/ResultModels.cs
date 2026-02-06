using Mediator.Shaparak.TransferRequestAggregator.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.TransferRequestAggregator.Models
{
    public class Result
    {
        public int status { get; set; }

        public string trackingNumber { get; set; }

        public string transactionId { get; set; } = "";

        public long registrationDate { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(int status, string trackingNumber,string transactionId, long registrationDate, List<Error> errors,int index)
        {
            return new Result
            {
                status = status,
                trackingNumber = trackingNumber,
                transactionId = transactionId,
                registrationDate = registrationDate,
                errors = errors != null && errors.Any() ? errors.Select(s=> Error.Set(s,index)).ToList() : null
            };
        }
    }
}
