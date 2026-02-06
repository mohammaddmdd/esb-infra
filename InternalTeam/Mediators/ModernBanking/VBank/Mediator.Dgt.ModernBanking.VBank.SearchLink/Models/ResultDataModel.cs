using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchLink.Models
{
    public class ResultData
    {
        public long? TrackingCode { get; set; }
        public long? UniqueNumber { get; set; }
        public string Link { get; set; }

        public static ResultData Create(SuccessResponse data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                TrackingCode = data.TrackingCode,
                UniqueNumber = data.UniqueNumber,
                Link = data.Link
            };
        }

    }
}
