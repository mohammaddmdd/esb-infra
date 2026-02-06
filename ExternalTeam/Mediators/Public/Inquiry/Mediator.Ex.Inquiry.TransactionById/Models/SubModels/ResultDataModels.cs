using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class ResultDataTranList
    {
        public List<object> Transactions { get; set; }

        public static ResultDataTranList Set(List<object> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataTranList
            {
                Transactions = response
            };
        }
    }

    public class ResultDataOriginalTran
    {
        //public OriginalTransResponse Transaction { get; set; }
        public List<OriginalTransResponse> Transactions { get; set; }

        //public static ResultDataOriginalTran Set(OriginalTransResponse response)
        //{
        //    if (response == null)
        //        return null;

        //    return new ResultDataOriginalTran
        //    {
        //        Transactions = new List<OriginalTransResponse>() { response }
        //    };
        //}
        public static ResultDataOriginalTran Set(List<OriginalTransResponse> response)
        {
            if (response == null)
                return null;

            return new ResultDataOriginalTran
            {
                Transactions = response
            };
        }
    }

    public class ResultDataSayahFollowCode
    {
        public List<SayahFollowCodeResponse> Transactions { get; set; }

        public static ResultDataSayahFollowCode Set(List<SayahFollowCodeResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataSayahFollowCode
            {
                Transactions = response
            };
        }
    }

    public class ResultDataBillPayment
    {
        public List<BillPayment> Transactions { get; set; }

        public static ResultDataBillPayment Set(List<BillPaymentResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataBillPayment
            {
                Transactions = response != null && response.Any() ? response.Select(BillPayment.Set).ToList() : null
            };
        }
    }

    public class ResultDataThirdPartyPayment
    {
        public List<ThirdPartyPayment> Transactions { get; set; }

        public static ResultDataThirdPartyPayment Set(List<ThirdPartyPaymentResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataThirdPartyPayment
            {
                Transactions = response != null && response.Any() ? response.Select(ThirdPartyPayment.Set).ToList() : null
            };
        }
    }

    public class ResultDataChargeTopupPayment
    {
        public List<ChargeTopupPayment> Transactions { get; set; }

        public static ResultDataChargeTopupPayment Set(List<ChargeTopupPaymentResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataChargeTopupPayment
            {
                Transactions = response != null && response.Any() ? response.Select(ChargeTopupPayment.Set).ToList() : null
            };
        }
    }

    public class ResultDataFinalizePromissory
    {
        public List<FinalizePromissory> Transactions { get; set; }

        public static ResultDataFinalizePromissory Set(List<FinalizePromissoryResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataFinalizePromissory
            {
                Transactions = response != null && response.Any() ? response.Select(FinalizePromissory.Set).ToList() : null
            };
        }
    }

    public class ResultDataCharging
    {
        public List<Charging> Transactions { get; set; }

        public static ResultDataCharging Set(List<ChargingResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataCharging
            {
                Transactions = response != null && response.Any() ? response.Select(Charging.Set).ToList() : null
            };
        }
    }

    public class ResultDataBillCharge
    {
        public List<BillCharge> Transactions { get; set; }

        public static ResultDataBillCharge Set(List<BillChargeResponse> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultDataBillCharge
            {
                Transactions = response != null && response.Any() ? response.Select(BillCharge.Set).ToList() : null
            };
        }
    }
}
