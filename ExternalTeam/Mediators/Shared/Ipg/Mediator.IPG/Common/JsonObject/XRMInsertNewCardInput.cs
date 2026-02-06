namespace Fanap.IPG.Common.JsonObject
{
    public class XRMInsertNewCardInput
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp{ get; set; }
        public InserNewCardDetail[] InserNewCardDetails { get; set; }
    }

    public class InserNewCardDetail
    {
        public string AppPAN { get; set; }
        public string XrmGroup { get; set; }
        public int? XrmMerchantType { get; set; }
        public bool XrmMerchantTypeSpecified { get; set; }
    }
}
