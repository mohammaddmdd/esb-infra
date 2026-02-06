using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Hamyari.RequestLoanList.Models
{
    public class ResultDataModel
    {
        public static List<SuccessResponseModel> Set(List<SuccessResponseModel> response)
        {
            if (response == null)
                return null;
            return response;
        }
    }
}
