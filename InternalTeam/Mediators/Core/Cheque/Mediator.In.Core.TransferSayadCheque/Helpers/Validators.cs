using Mediator.In.Core.TransferSayadCheque.Models;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.TransferSayadCheque.Helpers
{
    internal class Validators
    {
        public static void ValidateRequest(InputRequestModel requestModel)
        {
            if (requestModel.Acquires == null || !requestModel.Acquires.Any())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Acquires" } });
        }

        public static bool IsPodIban(string iban, string ibanPattern)
        {
            if (string.IsNullOrEmpty(iban))
                return false;

            else
                return iban.ToLower().Replace("ir", "").Substring(2, 8) == ibanPattern;

        }

        public static string MakeAcquireInfos(List<Acquire> acquires)
        {
            return acquires.Select(x => new
            {
                real = x?.RealCustomer,
                title = x?.Name,
                nationalityCode = x?.NationalityCode,
                identifier = x?.NationalCode,
                shahabServiceCode = x?.ShahabCode
            }).ToList().ToJson().Replace('"', '\'');
        }
    }
}
