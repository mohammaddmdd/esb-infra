using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models
{
    public class PersonTest
    {
        public int? PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? OwnerPercent { get; set; }
        public static List<PersonTest> CreateList(List<InternalPersonTest> people)
        {
            if (people == null || !people.Any())
                return null;
            var result = new List<PersonTest>();
            for (int i = 0; i < people.Count; i++)
            {
                var person =Create(people[i]);
                if (person != null) result.Add(person);
            }
            return result;
        }
        private static PersonTest Create(InternalPersonTest person)
        {
            if (person == null)
            {
                return null;
            }
            return new PersonTest()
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
