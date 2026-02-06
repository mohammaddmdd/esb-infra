using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models
{
    public class ResultDataModel
    {
        public string UniqueNumber { get; set; }
        public string RecordVersion { get; set; }
        public string Status { get; set; }
        public string BlockedAmount { get; set; }
        public string CreateDateTime { get; set; }
        public string BrokerPermission { get; set; }
        public string BrokerTransferAmount { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                UniqueNumber = response.UniqueNumber,
                RecordVersion = response.RecordVersion,
                Status = response.Status,
                BlockedAmount = response.BlockedAmount,
                CreateDateTime = response.CreateDateTime,
                BrokerPermission = response.BrokerPermission,
                BrokerTransferAmount = response.BrokerTransferAmount
            };
        }
    }
}
