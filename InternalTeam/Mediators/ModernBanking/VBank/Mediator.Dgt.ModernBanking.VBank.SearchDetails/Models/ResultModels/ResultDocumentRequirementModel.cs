using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using SharedLibrary_Temp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultDocumentRequirement
    {
        public long? UniqueNumber { get; set; }

        public string Description { get; set; }

        public ResultDocumentDocumentType DocumentType { get; set; }

        public static ResultDocumentRequirement Create(ResponseDocumentRequirement data)
        {
            if (data == null)
                return null;

            return new ResultDocumentRequirement()
            {
                UniqueNumber = data.UniqueNumber,

                Description = data.Description,

                DocumentType = ResultDocumentDocumentType.Create(data.DocumentType)
            };
        }
    }
}
