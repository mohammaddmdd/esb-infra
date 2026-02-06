namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInBlacklistByCustomerNumber.Models
{
    public class CheckIsInBlacklistResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CertificateNumber { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }
        public string FatherName { get; set; }
        public List<string> Reasons { get; set; }
        public string ReferenceReporter { get; set; }
        public string Nationality { get; set; }
        public List<string> Restrictions { get; set; }
        public List<BlackListRestriction> RestrictionsType { get; set; }
        public string MailDate { get; set; }
        public string Number { get; set; }
        public string Id { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string RegisterLocation { get; set; }
        public List<MailShared> Mails { get; set; }
        public bool? IsInList { get; set; }
    }

    public class BlackListRestriction
    {
        public string RestrictionValue { get; set; }
        public string RestrictionCode { get; set; }
    }

    public class MailShared
    {
        public string Id { get; set; }
        public string MailDate { get; set; }
        public string Number { get; set; }
    }
}
