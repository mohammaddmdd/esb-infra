using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models
{
    public class PersonResult
    {
        [Description("نوع فرد")]
        public int? PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("نام")]
        public string FirstName { get; set; }

        [Description("نام خانوادگی")]
        public string LastName { get; set; }

        [Description("درصد مالکیت")]
        public int? OwnerPercent { get; set; }
        public static PersonResult Create(InternalPerson person)
        {
            if (person == null)
                return null;
            return new PersonResult
            {
                PersonType = person.PersonType,
                PersonCode = person.PersonCode,
                FirstName = person.FirstName,
                LastName = person.LastName,
                OwnerPercent = person.OwnerPercent
            };
        }
    }
}
