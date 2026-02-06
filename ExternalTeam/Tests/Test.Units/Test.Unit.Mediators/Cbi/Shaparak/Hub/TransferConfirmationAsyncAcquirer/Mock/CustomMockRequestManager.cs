using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Mock
{
    public class CustomMockRequestManager : MockRequestManager
    {       
        public new async Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId)
        {

            var result = new GetExistsTranasctionModel { TransactionId = tid };

            if (client == null)
                result.RsCode = 1644;

            if (string.IsNullOrWhiteSpace(tid))
                result.RsCode = 1635;

            var tidParts = tid.Split('-');

            if (tidParts.Any(string.IsNullOrWhiteSpace))
                result.RsCode = 1644;

            if (tidParts.Length != 3 && tidParts.Length != 4)
                result.RsCode = 1644;

            if (!client.OrganizationCodes.Contains(tidParts[0]) && tidParts[0] != 'C' + client.Id.ToString() && tidParts[0] != client.Id.ToString())
                result.RsCode = 1644;

            if (tidParts.Length == 3)
            {
                if (tidParts[2].ToSafeInt() != (tidParts[0] + tidParts[1]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (tidParts.Length == 4)
            {
                if (tidParts[3].ToSafeInt() != (tidParts[0] + tidParts[1] + tidParts[2]).GetStringCheckSum())
                    result.RsCode = 1644;
            }

            if (result.RsCode == 0)
            {
                result.RsCode = 1;
                result.IsSuccess = result.RsCode == 1;
                result.IsExists = result.RsCode != 1055;
                result.Response = new TransactionSmallViewModel()
                { 
                    TransactionKindStep ="1"
                };
            }

            return await Task.FromResult<GetExistsTranasctionModel>(result);

        }
    }
}
