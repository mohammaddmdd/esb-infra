using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models.SubModels
{
    public class ResultData
    {
        public List<PersonChequeItemResult> PersonChequeItems { get; set; }

        public long? SumTotalAmount { get; set; }

        public long? SumCount { get; set; }

        public string NationalCode { get; set; }

        public static ResultData Create(ResponseData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                PersonChequeItems = data.PersonChequeItems != null && data.PersonChequeItems.Count > 0 ? data.PersonChequeItems.Select(PersonChequeItemResult.Set).ToList() : null,
                SumTotalAmount = data.SumTotalAmount,
                NationalCode = data.NationalCode,
                SumCount = data.SumCount    
            };
        }
    }

    public class PersonChequeItemResult
    {
        public string CheckStatusTitle { get; set; }

        public long? CheckStatusId { get; set; }

        public long? TotalAmount { get; set; }

        public long? Count { get; set; }

        public static PersonChequeItemResult Set(PersonChequeItem personCheque)
        {
            if (personCheque is null)
                return null;

            return new PersonChequeItemResult
            {
                CheckStatusTitle = personCheque.CheckStatusTitle,
                CheckStatusId = personCheque.CheckStatusId,
                TotalAmount = personCheque.TotalAmount,
                Count = personCheque.Count
            };
        }

    }
}
