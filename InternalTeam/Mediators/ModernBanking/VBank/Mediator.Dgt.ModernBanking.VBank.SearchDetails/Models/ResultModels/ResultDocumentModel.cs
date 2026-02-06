using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultDocument
    {

        public ResultDocumentRequirement Requirement { get; set; }

        public ResultDocumentValue Value { get; set; }

        public static ResultDocument Create(ResponseDocument data)
        {
            if (data == null)
                return null;

            return new ResultDocument()
            {
                Requirement = ResultDocumentRequirement.Create(data.Requirement),

                Value = ResultDocumentValue.Create(data.Value),
            };
        }
    }
}
