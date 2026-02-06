using System;
using System.Text;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
{
    public class PersonResult
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public int? PersonType { get; set; }

        internal static PersonResult Set(Person response)
        {
            if (response == null)
                return null;

            return new PersonResult
            {
                FirstName = response.FirstName,
                LastName = response.LastName,
                NationalId = response.NationalId,
                PersonType = response.PersonType?.ToSafeInt() ?? null
            };
        }
    }
}
