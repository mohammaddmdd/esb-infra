using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.ConvertCardNumberToIbanAndDeposit.Models
{
    internal class PodResultModel
    {
       
            public int RsCode { get; set; }

            public bool IsSuccess { get; set; }

            public string Message { get; set; }

            public List<ErrorItem> ErrorList { get; set; }

            public ResultData ResultData { get; set; }

    }
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }
        public PodAccount PodAccount { get; set; }
    }
    public class PodAccount
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }
        public string Sheba { get; set; }
        public string DepositNumber { get; set; }
        public string CardNumber { get; set; }
        public string CellphoneNumber { get; set; }
        public string NationalCode { get; set; }
    }
    }