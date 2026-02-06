using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Core.SearchCustomerByNumber
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO", Namespace = "", IsNullable = false)]
    public partial class ForeignLegalCustomerResultVO : GeneralVO
    {
        public ForeignLegalCustomerVOs searchCustomerVOs { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class ForeignLegalCustomerVOs : Person
    {
        private string _breakupDate;
        private string _breakupPaperDate;
        private string _fullNamePaperDate;
        private string _lastSettleDate;
        private string _legalPersonTypePaperDate;
        private string _nationalIdPaperDate;
        private string _registerDate;
        private string _registerNumberPaperDate;
        private string _registerUnitPaperDate;
        private string _residencyPaperDate;
        private string _settleDate;
        private string _settlePaperDate;
        private string _umlautDate;
        private string _umlautPaperDate;
        private string _eparchyCode;
        private string _provinceCode;

        public string address { get; set; }
        public string approveType { get; set; }
        public string cellphoneNumber { get; set; }
        public string customerType { get; set; }
        public string nameDescPe { get; set; }
        public string nationalId { get; set; }
        public string postCode { get; set; }
        public string registerDate { get => _registerDate.ToSafeDigit(); set => _registerDate = value; }
        public string registerLocation { get; set; }
        public string registerNumber { get; set; }
        public string requestId { get; set; }
        public string state { get; set; }
        public string validateCustomer { get; set; }
        public string breakupDate { get => _breakupDate.ToSafeDigit(); set => _breakupDate = value; }
        public string breakupPaperDate { get => _breakupPaperDate.ToSafeDigit(); set => _breakupPaperDate = value; }
        public string fullNamePaperDate { get => _fullNamePaperDate.ToSafeDigit(); set => _fullNamePaperDate = value; }
        public string lastSettleDate { get => _lastSettleDate.ToSafeDigit(); set => _lastSettleDate = value; }
        public string legalPersonTypePaperDate { get => _legalPersonTypePaperDate.ToSafeDigit(); set => _legalPersonTypePaperDate = value; }
        public string nationalIdPaperDate { get => _nationalIdPaperDate.ToSafeDigit(); set => _nationalIdPaperDate = value; }
        public string registerNumberPaperDate { get => _registerNumberPaperDate.ToSafeDigit(); set => _registerNumberPaperDate = value; }
        public string registerUnitPaperDate { get => _registerUnitPaperDate.ToSafeDigit(); set => _registerUnitPaperDate = value; }
        public string residencyPaperDate { get => _residencyPaperDate.ToSafeDigit(); set => _residencyPaperDate = value; }
        public string settleDate { get => _settleDate.ToSafeDigit(); set => _settleDate = value; }
        public string settlePaperDate { get => _settlePaperDate.ToSafeDigit(); set => _settlePaperDate = value; }
        public string umlautDate { get => _umlautDate.ToSafeDigit(); set => _umlautDate = value; }
        public string umlautPaperDate { get => _umlautPaperDate.ToSafeDigit(); set => _umlautPaperDate = value; }
        public string email { get; set; }
        public string addressType { get; set; }
        public string provinceCode { get => _provinceCode.ToSafeDigit(); set => _provinceCode = value; }
        public string cityName { get; set; }
        public string eparchyCode { get => _eparchyCode.ToSafeDigit(); set => _eparchyCode = value; }
        public string cellphoneNo { get; set; }
        public string ibanNumber { get; set; }
        public string universalId { get; set; }
        public string registerCountry { get; set; }
        public string nationality { get; set; }
        public string name { get; set; }
    }
}
