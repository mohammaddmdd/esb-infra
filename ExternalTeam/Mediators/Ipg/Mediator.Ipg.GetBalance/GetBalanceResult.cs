using System.Xml.Serialization;

namespace Mediator.Ipg.GetBalance
{
    public class GetBalanceResult
    {
        public bool IsSuccess { get; set; }
        public ObjArray ObjArray { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }
        public string Result { get; set; }
    }


    public class ObjArray
    {
        public  AnyType anyType { get; set; }
    }


    [XmlType("Account")]
    public class  AnyType
    {
        public ulong AccountInfo { get; set; }
        public long Type { get; set; }
        [XmlArrayItem("Balance", IsNullable = false)]
        public Balance[] Balances { get; set; }
        public string MainType { get; set; }
        public long Kind { get; set; }
    }


    public class  Balance
    {
        public decimal BalanceAmount { get; set; }
        public long Currency { get; set; }
        public long Type { get; set; }
        public string MainType { get; set; }
        public string Kind { get; set; }
    }
}


