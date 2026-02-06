namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Models.SubModels
{
    public class ResultData
    {
        public string TraceId { get; set; }

        public static ResultData Create(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData 
            {
                TraceId = traceId
            };
        }
    }
}
