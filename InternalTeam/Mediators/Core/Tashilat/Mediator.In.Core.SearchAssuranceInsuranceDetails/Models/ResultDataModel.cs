using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchAssuranceInsuranceDetails.Models
{
    public class ResultDataModel
    {
        public List<InsuranceDetailsService> Result { get; set; }


        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.InsuranceDetailsServiceVOList?.InsuranceDetailsServiceVO?.Select(x => new InsuranceDetailsService
                {
                    CustomerType = x.CustomerType,
                    Name = x.Name,
                    LastName = x.LastName,
                    Title = x.Title,
                    Nationality = x.Nationality,
                    NationalCode = x.NationalCode,
                    CertificateSerialOrRegistrationSerial = x.CertificateSerialOrRegistrationSerial,
                    PlaceOfIssue = x.PlaceOfIssue,
                    GenderType = x.GenderType,
                    BirthDate = x.BirthDate,
                    TelephoneNumber = x.TelephoneNumber,
                    MobileNumber = x.MobileNumber,
                    Address = x.Address,
                    PostalCode = x.PostalCode,
                    BirthCertificateId = x.BirthCertificateId,
                    FatherName = x.FatherName,
                    NationalsIdentity = x.NationalsIdentity,
                    PropertyPostalCode = x.PropertyPostalCode,
                    InsuranceEndDate = x.InsuranceEndDate,
                    ReceiptDate = x.ReceiptDate,
                    InsuranceFee = x.InsuranceFee,
                    Capital = x.Capital,
                    BranchCode = x.BranchCode,
                    ReceiptNumber = x.ReceiptNumber,
                    InsuranceCity = x.InsuranceCity,
                    PropertyAddress = x.PropertyAddress,
                    InsuranceStartDate = x.InsuranceStartDate,
                    TypeAttributeList = x.TypeAttributeVOList?.TypeAttributeVO?.Select(c => new TypeAttribute
                    {
                        Value = c.Value,    
                        Name = c.Name
                    }).ToList(),
                    BusinessCode = x.BusinessCode
                }).ToList()
            };
        }
    }

    public class InsuranceDetailsService
    {
        public string CustomerType { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public bool Nationality { get; set; }
        public string NationalCode { get; set; }
        public string CertificateSerialOrRegistrationSerial { get; set; }
        public string PlaceOfIssue { get; set; }
        public string GenderType { get; set; }
        public string BirthDate { get; set; }
        public string TelephoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string BirthCertificateId { get; set; }
        public string FatherName { get; set; }
        public string NationalsIdentity { get; set; }
        public string PropertyPostalCode { get; set; }
        public string InsuranceEndDate { get; set; }
        public string ReceiptDate { get; set; }
        public string InsuranceFee { get; set; }
        public string Capital { get; set; }
        public string BranchCode { get; set; }
        public string ReceiptNumber { get; set; }
        public string InsuranceCity { get; set; }
        public string PropertyAddress { get; set; }
        public List<TypeAttribute> TypeAttributeList { get; set; }
        public string InsuranceStartDate { get; set; }
        public string BusinessCode { get; set; }
    }
    public class TypeAttribute
    {
        public string Value { get; set; }
        public string Name { get; set; }
    }
}
