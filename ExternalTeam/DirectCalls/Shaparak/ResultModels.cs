using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shaparak
{
    public class BaseResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }
    }

    public class ResultCardInfo:BaseResult
    {        
        public ResultDataCardInfo ResultData { get; set; }
    }   

    public class ResultDataCardInfo
    {
        public string TransactionId { get; set; }
        
        public string ShaparakTID { get; set; }
        
        public string RegistrationDate { get; set; }
        
        public string TransactionDate { get; set; }
        
        public int SeqNumber { get; set; }
        
        public string RefrenceNumber { get; set; }
        
        public string AdditionalResponseData { get; set; }
        
        public string CardHolderName { get; set; }
        
        public string ApprovalCode { get; set; }
        
        public long Amount { get; set; }
        
        public string SecurityFactor { get; set; }
    }
}
