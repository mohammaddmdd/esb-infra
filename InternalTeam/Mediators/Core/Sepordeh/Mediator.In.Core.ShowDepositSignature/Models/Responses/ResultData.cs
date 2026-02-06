namespace Mediator.In.Core.ShowDepositSignature.Models.Responses
{
    public class ResultData
    {
        public string Identifier { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string Amount { get; set; }
        public DepositStateDTO[] DepositStateDTOs { get; set; }
        public string WithdrawDescription { get; set; }
        public bool CanChangeFormulaSignatureDate { get; set; }
        public string DefaultFormulaSignatureDate { get; set; }
        public DepositFormulaSignatureInfo[] DepositFormulaSignatureInfoList { get; set; }
        public CustomerRelationWithOtherCustomersInfo CustomerRelationWithOtherCustomersInfo { get; set; }
        public string DepositProvider { get; set; }
    }

    public class CustomerRelationWithOtherCustomersInfo
    {
        public string CustomerNumber { get; set; }
        public OtherCustomerInfoMap OtherCustomerInfoMap { get; set; }
    }

    public class OtherCustomerInfoMap
    {
    }

    public class DepositStateDTO
    {
        public string CurrencyValue { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string CurrencyIsoCode { get; set; }
        public string StateValue { get; set; }
        public string StateCode { get; set; }
    }

    public class DepositFormulaSignatureInfo
    {
        public bool Active { get; set; }
        public bool IsAccordingToDescription { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Description { get; set; }
        public bool HasExtraSignatureAmountInRang { get; set; }
        public CustomerFormulaSignaturesInfo[] CustomerFormulaSignaturesInfoList { get; set; }
    }

    public class CustomerFormulaSignaturesInfo
    {
        public SignatureDetailsInfo[] SignatureDetailsInfoList { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerFullName { get; set; }
        public string NationalCode { get; set; }
        public bool HasRelationExpired { get; set; }
        public bool HasSignatureExpired { get; set; }
        public bool IsLawyer { get; set; }
        public bool IsReal { get; set; }
        public string CustomerRelationWithDepositValue { get; set; }
        public string CustomerRelationWithDepositCode { get; set; }
        public bool IsExpired { get; set; }
        public string CustomerRelationStatus { get; set; }
    }

    public class SignatureDetailsInfo
    {
        public string SignatureId { get; set; }
        public string SignatureWithBase64Format { get; set; }
    }
}
