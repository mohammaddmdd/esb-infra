using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pichak.IssueCheque.Mock
{
    public class IssueChequeRequest
    {
        public string BankCode { get; set; }
        public string IdentificationNumber { get; set; }
        public List<Iteam> Receivers { get; set; }
        public List<string> IdentificationNumbersigners { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string ToIban { get; set; }
        public string Reason { get; set; }
    }

    public class Iteam
    {
        public string name { get; set; }
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        public static Iteam Set(Customer customer)
        {
            if (customer == null)
                return null;
            switch (customer.CustomerType)
            {
                case CustomerType.ForeignLegalCustomer:
                case CustomerType.LegalCustomer:
                    return SetLegal(customer);
                case CustomerType.ForeignRealCustomer:
                case CustomerType.RealCustomer:
                    return SetReal(customer);
                default:
                    return null;
            }
        }

        public static Iteam SetReal(Customer customer)
        {
            if (customer == null)
                return null;
            return new Iteam
            {
                name = $"{customer.FirstName} {customer.LastName}",
                shahabId = customer.Shahab,
                idCode = customer.NationalCode,
                idType = PichakCustomerType.GetValue(customer.CustomerType.ToString())
            };
        }

        public static Iteam SetLegal(Customer customer)
        {
            if (customer == null)
                return null;
            return new Iteam
            {
                name = customer.NameDescPe,
                shahabId = customer.Shahab,
                idCode = customer.NationalId,
                idType = PichakCustomerType.GetValue(customer.CustomerType.ToString())
            };
        }


        private static readonly Dictionary<string, int> PichakCustomerType = new Dictionary<string, int>()
        {
            {CustomerType.RealCustomer.ToString() ,1},
            {CustomerType.LegalCustomer.ToString() ,2},
            {CustomerType.ForeignRealCustomer.ToString() ,3},
            {CustomerType.ForeignLegalCustomer.ToString(),4}
        };
    }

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
    public class CustomerPortion
    {
        public string CustomerNumber { get; set; }
        public int Portion { get; set; }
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

    public enum CustomerType
    {
        LegalCustomer,
        RealCustomer,
        ForeignLegalCustomer,
        ForeignRealCustomer

    }
}
