using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultDocumentDocumentType
    {
        public long? UniqueNumber { get; set; }

        public string Name { get; set; }

        public bool? IsIdentity { get; set; }

        public static ResultDocumentDocumentType Create(ResponseDocumentDocumentType data)
        {
            if (data == null)
                return null;

            return new ResultDocumentDocumentType()
            {
                UniqueNumber = data.UniqueNumber,

                Name = data.Name,

                IsIdentity = data.IsIdentity
            };
        }

    }
}
