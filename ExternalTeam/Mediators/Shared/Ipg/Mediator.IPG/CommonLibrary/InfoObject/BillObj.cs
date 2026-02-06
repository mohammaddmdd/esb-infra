using Fanap.IPG.Common;
namespace IPG.CommonLibrary.InfoObject
{
    public class BillObj
    {
        public string CardNumber;
        public long? Amount;
        public long? BankId;
        public string Bankname;
        public string BillId;
        public string PaymentId;
        public string CompanyName;
        public BillOrganization CompanyType;
        public string ReceivedDate;
        public string RefrenceId;
        public bool Result;
        public string SequenceCounter;
        public SettleState SettledState;
        public string TerminalCode;
        public SwitchTerminalType TerminalType;
        public string ReceivedTime;
        public bool TrxState;
        public string ShaparakSettleDate;

    }
}
