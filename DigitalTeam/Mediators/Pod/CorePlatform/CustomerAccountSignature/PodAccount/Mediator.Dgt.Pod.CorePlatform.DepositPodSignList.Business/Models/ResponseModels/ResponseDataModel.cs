namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models.ResponseModels
{
    public class ResponseData
    {

        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public ResponseDepositPodSignList Result { get; set; }
    }
}
