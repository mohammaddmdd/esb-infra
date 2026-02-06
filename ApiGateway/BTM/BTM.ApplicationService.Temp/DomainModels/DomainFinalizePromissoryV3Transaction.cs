

namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainFinalizePromissoryV3Transaction
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedIssuePdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedIssuePdf { get; set; }

        #endregion 
        public string EndPointAddress { get; set; }
    }
}
