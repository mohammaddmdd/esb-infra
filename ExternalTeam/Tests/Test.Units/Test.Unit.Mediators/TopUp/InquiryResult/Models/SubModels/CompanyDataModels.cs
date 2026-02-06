
namespace Test.Unit.Mediators.TopUp.InquiryResult.Models.SubModels
{
    public class EbtekarDataTest
    {
        public string TransactionID { get; set; }

        internal static EbtekarDataTest Create(QueueResultDataTest data)
        {
            if (data is null) return null;
            return new EbtekarDataTest
            {
                TransactionID = data.TransactionID,
            };
        }
    }
}
