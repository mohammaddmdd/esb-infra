using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class PersonInfo
    {
        public string NationalId { get; set; }
        public int PersonType { get; set; }
        public static PersonInfo Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new PersonInfo { NationalId = inputRequest.IdentificationNumber, PersonType = inputRequest.CustomerType.ToSafeInt() };
        }
    }
}
