using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Edgham.BilanAggregator.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static ResultModel Set(Message message, List<Bilan> bilans, List<int> errorOccuredBanks, string uid)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(bilans, errorOccuredBanks, uid)
            };
        }
    }

    public class ResultData
    {
        public List<Bilan> Bilans { get; set; }
        public List<int> ErrorOccurredBank { get; set; }
        public string Uid { get; set; }

        internal static ResultData Set(List<Bilan> bilans, List<int> errorOccuredBanks, string uid)
        {
            return new ResultData()
            {
                Bilans = bilans == null || !bilans.Any() ? null : bilans,
                ErrorOccurredBank = errorOccuredBanks == null || !errorOccuredBanks.Any() ? null : errorOccuredBanks,
                Uid = uid
            };
        }
    }
}
