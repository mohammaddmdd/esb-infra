using Mediator.Ex.In.Core.GetAccountInfoLight.Shared;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels
{
    public class Customer
    {
        public CustomerType CustomerType { get; set; }

        public string CustomerId { get; set; }

        public string Cid { get; set; }

        public string State { get; set; }

        public string NationalCode { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string IsSecondary { get; set; }

        public string NationalId { get; set; }

        public string Name { get; set; }

        // Check
        public string NameDescPe { get; set; }

        public string UniversalId { get; set; }

        public ActivityStatus ActivityStatus { get; set; }
    }
}
