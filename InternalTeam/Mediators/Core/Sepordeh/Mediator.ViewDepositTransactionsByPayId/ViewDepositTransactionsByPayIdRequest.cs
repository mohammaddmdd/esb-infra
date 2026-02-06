using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;

namespace Mediator.ViewDepositTransactionsByPayId
{

    public class ViewDepositTransactionsByPayIdRequest
    {
        private string _uid;
        public string UID
        {
            get
            {
                return string.IsNullOrWhiteSpace(_uid) ? Guid.NewGuid().ToString().Replace("-", string.Empty) : _uid;
            }
            set { _uid = value; }
        }

        public string AccountNumber { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string PayId { get; set; }
    }


}
