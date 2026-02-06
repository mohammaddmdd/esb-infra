using System;

namespace Fanap.IPG.Common.Models.Payment
{
    public class GetTrxStateParamsModel
    {
        public int RefNumber { get; set; }
        public DateTime TranDate{ get; set; }
    }

    public class TrxStateResult
    {
        public TrxStateResult()
        { }

        public TrxStateResult(string trxKind, string state)
        {
            TrxKind = trxKind;
            State = state;
        }
        public string TrxKind { get; set; }
        public string State { get; set; }
    }
}
