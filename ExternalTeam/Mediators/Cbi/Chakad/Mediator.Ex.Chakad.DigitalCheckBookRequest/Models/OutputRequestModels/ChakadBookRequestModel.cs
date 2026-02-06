using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.OutputRequestModels
{
    public class ChakadBookRequest
    {
        [JsonProperty("coreRequestId")]
        public string CoreRequestId { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("requestDateTime")]
        public string RequestDateTime { get; set; }

        [JsonProperty("pageCount")]
        public long PageCount { get; set; }

        [JsonProperty("signers")]
        public List<string> Signers { get; set; }

        [JsonProperty("accountOwners")]
        public List<string> AccountOwners { get; set; }

        internal static ChakadBookRequest Set(BookRequest bookRequest)
        {
            if (bookRequest == null)
                return null;

            return new ChakadBookRequest()
            {
                AccountOwners = bookRequest.AccountOwners,
                BankCode = bookRequest.BankCode,
                BranchCode = bookRequest.BranchCode,
                CoreRequestId = bookRequest.CoreRequestId,
                Iban = bookRequest.Iban,
                PageCount = bookRequest.PageCount,
                RequestDateTime = bookRequest.RequestDateTime,
                Signers = bookRequest.Signers
            };
        }
    }
}
