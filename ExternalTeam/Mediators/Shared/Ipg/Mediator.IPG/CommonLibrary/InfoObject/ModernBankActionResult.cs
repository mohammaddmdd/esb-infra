using Fanap.IPG.Common;
using System.Collections.Generic;

namespace IPG.CommonLibrary.InfoObject
{
    public class ModernBankActionResult
    {
        public bool IsSuccess { get; set; }
        public object ResultData { get; set; }
        public object[] ObjArray { get; set; }
        public string Message { get; set; }
        public MessageResult Result { get; set; }
        public int MessageCode { get; set; }
        public List<DataInfo> Data { get; set; }

        public ModernBankActionResult()
        {
            IsSuccess = false;
            Message = "";
        }
        public class DataInfo
        {
            public DepositType DepositType { get; set; }
            public string DepositNumber { get; set; }
            public string DepositName { get; set; }
        }

        public class DepositType
        {
            public bool DepositRight { get; set; }
        }
    }
}
