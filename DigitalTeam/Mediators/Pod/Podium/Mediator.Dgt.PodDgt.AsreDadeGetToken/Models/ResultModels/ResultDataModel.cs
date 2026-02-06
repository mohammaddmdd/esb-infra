namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public string Result { get; set; }

        internal static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Count = data.Count,
                Ott = string.IsNullOrWhiteSpace(data.Ott) ? null : data.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(data.ReferenceNumber) ? null : data.ReferenceNumber,
                Result = data.Result?.Result
            };
        }
    }
}
