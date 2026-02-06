using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultTransferToFollowerSrv
    {
        public long? Id { get; set; }
        public decimal? Amount { get; set; }
        public string Date { get; set; }
        public ResultCurrency Currency { get; set; }
        public string Wallet { get; set; }
        public string Description { get; set; }
        public string UniqueId { get; set; }
        public ResultWalletSrv WalletSrv { get; set; }
        public string CauseType { get; set; }
        public string CauseId { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        public ResultDestUser DestUser { get; set; }
    }
}
