using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.FullBlockingAccount.Models
{
    public class ResultDataModel
    {
        public string TraceNumber { get; set; }
        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                TraceNumber = response.TraceNumber,
            };
        }
    }
}
