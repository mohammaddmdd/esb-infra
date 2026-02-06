
namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Models
{
    public class NotificationRequestTestModel
    {
        public string Id { get; set; }
        public int NotifKind { get; set; }
        public int RetryCount { get; set; }
        public int DataKind { get; set; }
        public string Body { get; set; }
    }
}
