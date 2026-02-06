using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Models.SubModels
{
    public class ResultDataTest
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public long Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest
            {
                TransactionId = response.TrackingNumber,
                ShaparakTID = response.TransactionId,
                Amount = response.Amount.ToSafeLong(),
                SecurityFactor = response.SecurityFactor
            };
        }
    }
}
