namespace Fanap.IPG.Common.JsonObject
{
    public class POSTermResetCodeInput
    {
        public int ClientMerchID { get; set; }
        public int ClientTermID { get; set; }
        public string TimeStamp { get; set; }
        public int OrigTermID { get; set; }
    }
}
