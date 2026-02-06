using Mediator.Pichak.ChequeRefund.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.ChequeRefund.Models
{
    public class OutputRequest
    {
        /// <summary>
        ///  مشخصات مشتری ذینفع چک )دارنده فعلی چک
        /// </summary>
        [JsonProperty("holders")]
        public List<OutputHolder> Holders { get; set; }

        /// <summary>
        /// کد شعبه ای که از آن درخواست استعلام شده است	
        /// </summary>
        [JsonProperty("refunder")]
        public OutputRefunder Refunder { get; set; }

        /// <summary>
        /// در صورتیکه مشتری عهده ، نماینده شخص حقوقی یا وکیل.	
        /// ابطال کننده چک باشد این داده اجباری خواهد بود.
        /// </summary>
        [JsonProperty("refunderAgent")]
        public OutputRefunderAgent RefunderAgent { get; set; }

        /// <summary>
        /// شناسه صیاد چک مورد نظر
        /// </summary>
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        /// <summary>
        /// شماره سریال چک
        /// </summary>       
        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        /// <summary>
        /// شماره سری چک
        /// </summary>        
        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        /// <summary>
        /// کد شبا حساب عهده،
        /// </summary>        
        [JsonProperty("fromIban")]
        public string FromIban { get; set; }

        /// <summary>
        /// مبلغ چک
        /// </summary>        
        [JsonProperty("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// تاریخ خورشیدی سررسید چک
        /// </summary>      
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        ///// <summary>
        ///// شماره شبا حساب مقصد
        ///// </summary>       
        //[JsonProperty("toIban")]
        //public string ToIban { get; set; }

        /// <summary>
        /// کد بانک عهده چک
        /// </summary>       
        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        /// <summary>
        /// کد شعبه عهده چک
        /// </summary>       
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>       
        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Holders = inputRequest.Holders != null && inputRequest.Holders.Any() ? inputRequest.Holders.Select(OutputHolder.Create).ToList() : null,
                Refunder = OutputRefunder.Create(inputRequest.Refunder),
                RefunderAgent = OutputRefunderAgent.Create(inputRequest.RefunderAgent),
                SayadId = inputRequest.SayadId,
                SerialNo = inputRequest.SerialNo,
                SeriesNo = inputRequest.SeriesNo,
                FromIban = inputRequest.FromIban,
                Amount = inputRequest.Amount,
                DueDate = inputRequest.DueDate,
                //ToIban = inputRequest.ToIban,
                BankCode = inputRequest.BankCode,
                BranchCode = inputRequest.BranchCode,
                ChequeType = inputRequest.ChequeType
            };
        }



    }
}
