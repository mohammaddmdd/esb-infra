
namespace Mediator.Ex.SmartTurn.AddBooking.Models.SubModels
{
    public class ResultData
    {
        public string Commingtime { get; set; }
        public string Date { get; set; }
        public long? DateId { get; set; }
        public string Mobile { get; set; }
        public string QCode { get; set; }
        public string CenterId { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Data is null)
                return null;
            return new ResultData
            {
                Commingtime = response.Data.Commingtime,
                Date = response.Data.Date,
                DateId = response.Data.DateId,
                Mobile = response.Data.Mobile,
                QCode = response.Data.QCode,
                CenterId = response.Data.CenterId,
            };
        }
    }
}
