using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultDocumentValue
    {
        public string PodHash { get; set; }

        public static ResultDocumentValue Create(ResponseDocumentValue data)
        {
            if (data == null)
                return null;

            return new ResultDocumentValue()
            {
                PodHash = data.PodHash,
            };
        }
    }
}
