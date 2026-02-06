using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.CustomMocks
{
    public class CustomMockRequestManager : MockRequestManager
    {
        public override async Task<GetExistsTranasctionModel> CheckTransactionIdExistanse(string tid, ClientModel client, string requestId)
        {
            var result = new GetExistsTranasctionModel { TransactionId = tid };

            if (client == null)
                result.RsCode = 1644;

            if (string.IsNullOrWhiteSpace(tid))
                result.RsCode = 1635;            

            if (result.RsCode == 0)
            {
                result.RsCode = 1;
                result.IsSuccess = result.RsCode == 1;
                result.IsExists = result.RsCode != 1055 && (tid == "4321-11457a6d846c512142a7bb647c012b6f2201-2481" || tid == "C3111-E643987977112121lsdfsdfs-1979");
                result.Response = new TransactionSmallViewModel()
                {
                    Body = tid == "4321-11457a6d846c512142a7bb647c012b6f2201-2481" ? "{\"RsCode\":1,\"IsSuccess\":true,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"TransactionId\":\"4321-11457a6d846c512142a7bb647c012b6f2201-2481\",\"ShaparakTID\":\"20220830111727:1014063789873606656\",\"RegistrationDate\":\"1401/06/08 11:17:27.000\",\"TransactionDate\":\"1401/06/08 11:17:28.000\",\"SeqNumber\":152,\"ReferenceNumber\":\"20052\",\"AdditionalResponseData\":null,\"Amount\":10000,\"SecurityFactor\":null}}" :
                    "{\"trackingNumber\":\"643987977112121lsdfsdfs\",\"registrationDate\":1643607171571,\"transactionDate\":0,\"stan\":0,\"amount\":10000,\"rrn\":null,\"additionalResponseData\":null,\"status\":2,\"errors\":[{\"errorCode\":4,\"errorDescription\":\"Invalid parameter\",\"referenceName\":\"amount\",\"originalValue\":\"\",\"extraData\":\"\"}]}",
                    State = tid == "4321-11457a6d846c512142a7bb647c012b6f2201-2481" ? TransactionState.Success : TransactionState.Failed,
                    ReqBody = tid == "4321-11457a6d846c512142a7bb647c012b6f2201-2481" ? "{  \"TransactionId\" : \"4321-11457a6d846c512142a7bb647c012b6f2201-2481\",  \"CardId\" : \"4024351300118468466\",  \"DestinationPAN\" : \"5022291309503108\",  \"Amount\" : 10000,  \"Pin\" : \"11038217\",  \"Cvv2\" : \"319\",  \"ExpierDate\" : \"0603\",  \"SecurityControl\" : 0,  \"ApprovalCode\" : \"FF69216BE0FE418B8DE6D20A811351C9\",  \"SourceAddress\" : \"1.1.1.1\",  \"Localization\" : 0,  \"AcceptorCode\" : \"123456789012345\",  \"SpecialNumber\" : \"55555333\",  \"TerminalNumber\" : \"12345678\",  \"TerminalType\" : 7,  \"AutoVerify\" : true,  \"ClientMobileNumber\" : \"09125484536\"}" :
                    "{ \"trackingNumber\":\"643987977112121lsdfsdfs\", \"sourcePAN\":\"5022291012341234\", \"destinationPAN\":\"6362141057595218\", \"pin\":\"12345678\", \"cvv2\":\"1234\", \"expiryDate\":\"9901\", \"approvalCode\":\"01218719\", \"securityControl\":0, \"amount\":10000, \"referenceNumber\":\"229819753\", \"sourceAddress\":\"127.0.0.1\", \"localization\":0, \"acceptorCode\":\"000000000000005\", \"terminalNumber\":\"00000120\", \"terminalType\":1 }"
                };
            }

            return await Task.FromResult<GetExistsTranasctionModel>(result);
        }
    }
}
