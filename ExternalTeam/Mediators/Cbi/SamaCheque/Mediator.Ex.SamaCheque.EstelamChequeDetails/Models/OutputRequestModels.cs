using Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels;
using System;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models
{
    public class OutputRequest
    {
        public PersonInfo PersonInfo { get; set; }
        public string RequestInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            return new OutputRequest
            {
                PersonInfo = PersonInfo.Create(inputRequest),
                RequestInfo = Guid.NewGuid().ToString()
            };
        }
    }
}
