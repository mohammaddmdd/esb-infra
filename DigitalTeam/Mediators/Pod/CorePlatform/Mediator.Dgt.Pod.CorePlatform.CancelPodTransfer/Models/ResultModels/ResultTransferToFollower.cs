using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultTransferToFollower
    {
        public long Id { get; set; }

        public long? Amount { get; set; }

        public long? Date { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Wallet { get; set; }

        public string Description { get; set; }

        public ResultWallet WalletSrv { get; set; }

        public ResultCaller Caller { get; set; }

        public ResultDestUser DestUser { get; set; }

        public static ResultTransferToFollower Create(ResponseTransferToFollower data)
        {
            if (data == null)
                return null;

            return new ResultTransferToFollower
            {
                Id = data.Id,
                Amount = data.Amount,
                Date = data.Date,
                Currency = ResultCurrency.Create(data.Currency),
                Wallet = data.Wallet,
                Description = data.Description,
                WalletSrv = ResultWallet.Create(data.WalletSrv),
                Caller = ResultCaller.Create(data.Caller),
                DestUser = ResultDestUser.Create(data.DestUser)

            };
        }

    }
}
