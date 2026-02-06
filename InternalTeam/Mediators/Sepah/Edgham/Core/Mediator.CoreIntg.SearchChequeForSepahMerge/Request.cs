using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CoreIntg.SearchChequeForSepahMerge
{
    public class Request : CoreEdghamRequest
    {

        [Description("شماره سپرده")]
        public string CommittedDepositNumber { get; set; }

        [Description("کد صیاد")]
        public string SayadSerialNumber { get; set; }
        public string Serial { get; set; }
        public string Seri { get; set; }
    }
}
