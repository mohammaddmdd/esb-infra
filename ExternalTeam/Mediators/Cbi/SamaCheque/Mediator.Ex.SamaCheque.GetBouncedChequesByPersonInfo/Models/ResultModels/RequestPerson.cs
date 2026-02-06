using System;
using System.ComponentModel;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
{
    public class RequestPerson
    {
        [Description("نام")]
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Description("کد ملی")]
        public string NationalId { get; set; }

        [Description("نوع شخص")]
        public int? PersonType { get; set; }

        public static RequestPerson Create(Person person)
        {
            if (person == null) return null;
            return new RequestPerson
            {
                FirstName = person.FirstName,
                LastName = person.LastName,
                NationalId = person.NationalId,
                PersonType = person.PersonType?.ToSafeInt() ?? null,
            };
        }
    }
}
