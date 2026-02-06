using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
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


}
