namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class Person
    {
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OwnerPercent { get; set; }
        internal static Person Create(PodResultOwner owner)
        {
            if (owner == null) return null;
            return new Person
            {
                FirstName = owner.FirstName ?? string.Empty,
                LastName = owner.LastName ?? string.Empty,
                PersonType = (int)owner.PersonType,
                PersonCode = owner.PersonCode,
                OwnerPercent = (int)owner.OwnerPercent
            };
        }
    }
}
