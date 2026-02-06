using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
    public class GetAccountInfoResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public AccountInfoResultData ResultData { get; set; }
    }
    public class AccountInfoResultData
    {
        public string Iban { get; set; }
        public IList<Customer> CustomerList { get; set; }
        public List<CustomerPortion> CustomerPortions { get; set; }

    }

    public class Customer
    {
        public CustomerType CustomerType { get; set; }
        public string Shahab { get; set; }
        public string CustomerId { get; set; }

        #region LegalCustomer
        public string NameDescPe { get; set; }
        public string NationalId { get; set; }
        #endregion

        #region RealCustomer
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        #endregion
    }

    public class CustomerPortion
    {
        public string CustomerNumber { get; set; }
        public int Portion { get; set; }
    }

    public enum CustomerType
    {
        LegalCustomer,
        RealCustomer,
        ForeignLegalCustomer ,
        ForeignRealCustomer 
        
    }
}
