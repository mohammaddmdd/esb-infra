using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.StateInquiry.Models
{
    public class ResultData
    {
        public string State { get; set; }

        public bool? IsBeneficiary { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null || response.Info == null)
                return null;

            return new ResultData()
            {
                IsBeneficiary = response.Info?.IsBeneficiary,
                State = response.Info?.State
            };
        }
    }
}
