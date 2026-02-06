using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultMaster
    {
        public long? UniqueNumber { get; set; }

        public string ExpireDate { get; set; }

        public string BranchCode { get; set; }

        public string Description { get; set; }


        public static ResultMaster Create(ResponseMaster data)
        {
            if (data == null)
                return null;

            return new ResultMaster()
            {
                UniqueNumber = data.UniqueNumber,

                ExpireDate = data.ExpireDate,

                BranchCode = data.BranchCode,

                Description = data.Description
            };
        }
    }
}
