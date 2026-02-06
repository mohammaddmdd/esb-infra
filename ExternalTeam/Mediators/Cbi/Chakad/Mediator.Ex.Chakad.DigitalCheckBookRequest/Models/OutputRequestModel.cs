using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.OutputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("bookRequest")]
        public ChakadBookRequest BookRequest { get; set; }

        [JsonProperty("sign")]
        public ChakadSign Sign { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                BookRequest = ChakadBookRequest.Set(inputRequest.BookRequest),
                Sign = ChakadSign.Set(inputRequest.Sign)
            };
        }

        internal static string CreateTBS(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return string.Join("|", inputRequest.BookRequest.BankCode, inputRequest.BookRequest.Iban, inputRequest.BookRequest.PageCount, SortAndConcat(inputRequest.BookRequest.AccountOwners), SortAndConcat(inputRequest.BookRequest.Signers));
        }

        private static string SortAndConcat(List<string> shahabList)
        {
            return string.Join("|", shahabList.Select(s => s.ToSafeLong()).OrderBy(s => s));
        }
    }
}
