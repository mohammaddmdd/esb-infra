using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Internal.Core.SearchBlockAndUnblock.Siagh.BlockResult
{
    public class MediateInflow:MediatorInitializer<Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Block.Result.Mediator>
    {
        public MediateInflow()
        {
            DispatcherMessage.MediatorNamespaces.Clear();
            DispatcherMessage.MediatorNamespaces.Add("MEDIATOR.EX.AHKAM.SEARCHBLOCKANDUNBLOCK.BLOCK.RESULT");
        }
       
        [Fact]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException()
        {
            try
            {                
                var response = "{\"AccountNumber\":\"5305700001020000020100044\",\"Password\":\"-\",\"Organization\":0,\"LetterNumber\":\"01234567891888388\",\"DepositNumber\":\"10.2010.248\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/31\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/31\",\"LetterReceiptDate\":\"1401/01/31\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";                
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.SEARCHBLOCKANDUNBLOCK.BLOCK.RESULT", response);
                
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
