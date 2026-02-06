namespace Mediator.Merat.MeratFileInquiry
{

    class ResponseModel
    {
        public Data data { get; set; }
        public Meta meta { get; set; }

        public string status { get; set; }
        public Error error { get; set; }
    }

    class Data
    {
        public string message { get; set; }
        public Result result { get; set; }
    }

    class Result
    {
        public Merat merat { get; set; }
        public Tas tas { get; set; }
        public object cheque { get; set; }
        public Message message { get; set; }
    }

    class Merat
    {
        public string NAME { get; set; }
        public string FAMILY_NAME { get; set; }
        public long DEBT_CEILING { get; set; }
        public string NATIONAL_CODE { get; set; }
        public long COMMITMENT_CEILING { get; set; }
        public long NEW_SHOMARE_PARVANDE { get; set; }
        public string EXPIRE_DATE { get; set; }
        public long REMAIN_DEBT_CEILING { get; set; }
        public long REPAY_MONTHLY_INSTALLMENT { get; set; }
    }

    class Tas
    {
        public int totalRemainedSarResid { get; set; }
        public int totalRemainedMoavagh { get; set; }
        public int totalRemainedMashkuk { get; set; }
    }

    class Cheque
    {
        public ChequeList[] chequeList { get; set; }

    }

    class ChequeList
    {
        public string chequeId { get; set; }
        public string bankCode { get; set; }
        public string branchCode { get; set; }
        public string bankBranch { get; set; }
        public string accountNumber { get; set; }
        public string chequeNumber { get; set; }
        public int amountCheque { get; set; }
        public string dateCheque { get; set; }
        public string dateBackCheque { get; set; }
    }


    class Meta
    {
        public string shamsiDate { get; set; }
    }

    class Error
    {
        public string code { get; set; }
        public Message message { get; set; }
    }

    class Message
    {
        public string fa { get; set; }
        public string en { get; set; }
    }

}


