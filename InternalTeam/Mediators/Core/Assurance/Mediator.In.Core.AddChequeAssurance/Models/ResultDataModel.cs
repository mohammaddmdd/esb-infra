using System;

namespace Mediator.In.Core.AddChequeAssurance.Models
{

    public class ResultData
    {

        public string AssuranceSerial { get; set; }
        public static ResultData Create(ResponseVO response)
        {
            if (response == null)
                return null;
            else
                return new ResultData()
                {
                    AssuranceSerial = response.AssuranceSerial,
                };
        }
    }
}


