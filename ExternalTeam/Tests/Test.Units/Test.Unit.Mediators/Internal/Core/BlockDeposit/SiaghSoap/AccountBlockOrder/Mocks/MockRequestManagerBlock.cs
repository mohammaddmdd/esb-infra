using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Mocks
{
    public class MockRequestManagerBlock: MockRequestManager
    {    
        public new Task<(bool IsSuccess, string TrxId)> GenerateTransactionIdBySpecialNumber(ClientModel client, string specialNumber, DateTime? dateTime = null)
        {
            (bool IsSuccess, string TrxId) result = (false, string.Empty);
            try
            {
                var code = 'C' + client?.Id.ToString();
                var randomPart = specialNumber.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");

                if (dateTime != null)
                {
                    var strDateTime = dateTime.GetValueOrDefault().ToString("yyyyMMddHHmmssfff");

                    result.TrxId = $"{code}-E{randomPart}-{strDateTime}-{("E" + code + randomPart + strDateTime).GetStringCheckSum()}";
                }
                else
                    result.TrxId = $"{code}-E{randomPart}-{("E" + code + randomPart).GetStringCheckSum()}";                

                result.IsSuccess = true;
            }
            catch (Exception ex)
            {                
            }
            return Task.FromResult(result);
        }
    }
}
