namespace WebApplication1.Entities
{
    public class PayaPaymentOrderDetails
    {
        public string FileName { get; set; }
        public string InstructionIdentification { get; set; }
        public string EndToEndIdentification { get; set; }
        public string TransactionIdentification { get; set; }
        public string Ccy { get; set; }
        public string InterBankSettlementAmount { get; set; }
        public string ChargeBearer { get; set; }
        public string DebtorFullName { get; set; }
        public string DebtorAddressLine { get; set; }
        public string DebtorCountry { get; set; }
        public string DebtorIdentification { get; set; }
        public string DebtorIdType { get; set; }
        public string DebtorIBAN { get; set; }
        public string DebtorBIC { get; set; }
        public string CreditorBIC { get; set; }
        public string CreditorFullName { get; set; }
        public string CreditorAddressLine { get; set; }
        public string CreditorCountry { get; set; }
        public string CreditorIdentification { get; set; }
        public string CreditorIdType { get; set; }
        public string CreditorIBAN { get; set; }
        public string RemittanceInformation { get; set; }

    }
}
