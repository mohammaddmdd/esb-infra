using System.Collections.Generic;
namespace SiaghEsbCall.Models.ResultModels
{
    //---------------------------------------------------------------------------SIAGH--------------------------------------------------------------------//
    public class SiaghResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultBlockInfo> Result { get; set; }
    }

    //---------------------------------------------------------------------------POL----------------------------------------------------------------------//

    public class PolResultData
    {
        public List<Transaction> Transactions { get; set; }
    }

    public class Transaction
    {
        public string CustomerNumber { get; set; }
        public string DepositNumber { get; set; }
        public string IBAN { get; set; }
        public string DestIBAN { get; set; }
        public string DebtorName { get; set; }
        public string CreditorName { get; set; }
        public double OriginalAmount { get; set; }
        public double Amount { get; set; }
        public double OriginalFeeAmount { get; set; }
        public double FeeAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int State { get; set; }
        public int TerminalType { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionIdentification { get; set; }
        public string OrigTransactionIdentification { get; set; }
        public int TransactionType { get; set; }
        public string Description { get; set; }        
    }

    //---------------------------------------------------------------------------SAMAT--------------------------------------------------------------------//

    public class SamatResultData
    {        
        public List<NewResultEstelamAsli> EstelamAsliRows { get; set; }
    }

    public abstract class BaseResultEstelamAsli
    {
        public string AmBedehiKol { get; set; }

        public string AmBenefit { get; set; }

        public string AmDirkard { get; set; }

        public string AmEltezam { get; set; }

        public string AmMashkuk { get; set; }

        public string AmMoavagh { get; set; }

        public string AmOriginal { get; set; }

        public string AmSarResid { get; set; }

        public string AmSukht { get; set; }

        public string AmTahod { get; set; }

        public string ArzCode { get; set; }

        public string BankCode { get; set; }

        public string DasteBandi { get; set; }

        public string Date { get; set; }

        public string DateEstehal { get; set; }

        public string DateSarResid { get; set; }

        public string Estehal { get; set; }

        public string HadafAzDaryaft { get; set; }

        public string MainIdNo { get; set; }

        public string MainLName { get; set; }

        public string MainLgId { get; set; }

        public string MainName { get; set; }

        public string PlaceCdMasraf { get; set; }

        public string RequestNum { get; set; }

        public string RequstType { get; set; }

        public string RsrcTamin { get; set; }

        public string ShobeCode { get; set; }

        public string ShobeName { get; set; }

        public string Type { get; set; }

    }

    public class NewResultEstelamAsli : BaseResultEstelamAsli
    {
        public string AmPeigiri { get; set; }

        public string EmhalBase { get; set; }

        public string EmhalType { get; set; }

        public string EmhalStatus { get; set; }

        public string EmhalDate { get; set; }

        public string GrpType { get; set; }

        public string LastVarizDate { get; set; }

        public string Status { get; set; }       
    }

    //----------------------------------------------------------------------------------------------------------------------------------------------------//
}
