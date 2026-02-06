namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContactResponseTest
    {
        public string Title { get; set; }
        public string Value { get; set; }
    }
    public class ContactResultTest
    {
        public string Title { get; set; }
        public string Value { get; set; }
        public static ContactResultTest Create(ContactResponseTest contact)
        {
            if (contact == null) return null;
            return new ContactResultTest { Title = contact.Title, Value = contact.Value };
        }
    }
}
