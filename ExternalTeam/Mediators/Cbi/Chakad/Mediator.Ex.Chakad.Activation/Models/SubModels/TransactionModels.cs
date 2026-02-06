using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.Activation.Models.SubModels
{
    [Serializable]
    public class ChakadActivationTransaction : TransactionObject
    {
        public ChakadActivationTransaction()
        {
            ChakadCustomerDetails = new List<ChakadCustomerDetail>();
        }
        public string MobileNumber { get; set; }

        public string ChallengeCode { get; set; }

        public string ActivationTicketId { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public List<ChakadCustomerDetail> ChakadCustomerDetails { get; set; }

        public static ChakadActivationTransaction Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            var chakadActivation = new ChakadActivationTransaction
            {
                MobileNumber = inputRequest.MobileNumber,
                ActivationTicketId = inputRequest.ActivationTicketId,
                ChallengeCode = inputRequest.ChallengeCode,
                ShahabId = inputRequest.Customer.ShahabId,
                IdCode = inputRequest.Customer.IdCode,
                IdType = inputRequest.Customer.IdType,
            };
            
            if (inputRequest.Organization != null)
                chakadActivation.ChakadCustomerDetails.Add(ChakadCustomerDetail.Set(inputRequest.Organization, "Legal", "Activation"));

            return chakadActivation;
        }
    }

    public class ChakadCustomerDetail : ICustomer
    {
        public string CustomerType { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ServiceName { get; set; }

        public static ChakadCustomerDetail Set(ICustomer customer, string customerType, string seriveName)
        {
            if (customer == null) return null;

            return new ChakadCustomerDetail
            {
                CustomerType = customerType,
                ShahabId = customer.ShahabId,
                IdCode = customer.IdCode,
                IdType = customer.IdType,
                ServiceName = seriveName
            };
        }
    }
}
