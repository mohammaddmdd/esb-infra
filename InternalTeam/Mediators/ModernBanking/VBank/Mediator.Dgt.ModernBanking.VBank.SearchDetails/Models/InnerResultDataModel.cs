using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models
{
    public class InnerResultData
    {
        public ResultMaster Master { get; set; }

        public long? UniqueNumber { get; set; }

        public long? TrackingCode { get; set; }

        public long? BusinessId { get; set; }

        public string BusinessName { get; set; }

        public bool? IsPrimary { get; set; }

        public string ReturnUri { get; set; }

        public long? RecordVersion { get; set; }

        public long? Status { get; set; }

        public string Description { get; set; }

        public ResultPerson Person { get; set; }

        public List<ResultCheque> Cheques { get; set; }

        public List<ResultDocument> Documents { get; set; }

        public List<ResultPromissory> Promissories { get; set; }

        public static InnerResultData Create(SuccessResponse data)
        {
            if (data == null)
                return null;

            return new InnerResultData()
            {
                Master = ResultMaster.Create(data.Master),
                UniqueNumber = data.UniqueNumber,
                TrackingCode = data.TrackingCode,
                BusinessId = data.BusinessId,
                BusinessName = data.BusinessName,
                IsPrimary = data.IsPrimary,
                ReturnUri = data.ReturnUri,
                RecordVersion = data.RecordVersion,
                Status = data.Status,
                Description = data.Description,
                Person = ResultPerson.Create(data.Person),
                Cheques = data.Cheques?.Select(ResultCheque.Create).ToList(),
                Documents = data.Documents?.Select(ResultDocument.Create).ToList(),
                Promissories = data.Promissories?.Select(ResultPromissory.Create).ToList()
            };
        }
    }
}
