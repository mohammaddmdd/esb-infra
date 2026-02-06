using System.Collections.Generic;

namespace Mediator.In.CCA.PayDividend.Models
{
    public class ResultData
    {
        public string RequestNumber { get; set; }

        public List<string> ErrorMessages { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                RequestNumber = response.Data?.RequestNumber,
                ErrorMessages = response.Errors
            };
        }
    }
}