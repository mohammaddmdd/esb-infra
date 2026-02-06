namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.GetBusinessInfoResponses
{
    public class ResponseAccountStatus
    {
        public long? Code { get; set; }
        /// <summary>
        /// 1=Block, 0=Normal , 8=Idle , 9=Deleted
        /// </summary>
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
