using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultPerson
    {
        public string NationalCode { get; set; }

        public string Name { get; set; }

        public static ResultPerson Create(ResponsePerson data)
        {
            if (data == null)
                return null;

            return new ResultPerson()
            {
                NationalCode = data.NationalCode,

                Name = data.Name,
            };
        }
    }
}
