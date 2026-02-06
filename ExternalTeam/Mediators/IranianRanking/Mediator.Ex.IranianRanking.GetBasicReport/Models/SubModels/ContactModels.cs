namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContactResponse
    {
        public string Title { get; set; }

        public string Value { get; set; }
    }

    public class ContactResult
    {
        public string Title { get; set; }

        public string Value { get; set; }

        public static ContactResult Create(ContactResponse contact)
        {
            if (contact == null) return null;
            return new ContactResult { Title = contact.Title, Value = contact.Value };
        }
    }
}
