using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultChequeValue
    {
        public long? UniqueNumber { get; set; }

        public long? RecordVersion { get; set; }
        public string SayadId { get; set; }

        public string Serial { get; set; }

        public string Series { get; set; }

        public string AssuranceSerial { get; set; }

        public long? Status { get; set; }

        public static ResultChequeValue Create(ResponseChequeValue data)
        {
            if (data == null)
                return null;

            return new ResultChequeValue()
            {
                RecordVersion = data.RecordVersion,

                UniqueNumber = data.UniqueNumber,

                SayadId = data.SayadId,

                Serial = data.Serial,

                Series = data.Series,

                AssuranceSerial = data.AssuranceSerial,

                Status = data.Status,
            };
        }
    }
}
