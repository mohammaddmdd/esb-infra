//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Sepah.Edgham.CreateVirtualCashAccountNumber
//{
//    public class FlowTest : MediatorInitializer<Mediator.CreateVirtualCashAccountNumber.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidData_Success()
//        {
//            string branchCode = "123", personalCode = "321";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""BranchCode"":"""+branchCode+@""", ""PersonalCode"":"""+personalCode+@"""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains($"1-{branchCode}-1010104001-IRR-{personalCode}", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }
//        [Fact]
//        public async Task Mediator_InvalidData_UnSuccess()
//        {
//            string branchCode = "123", personalCode = "";
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""BranchCode"":""" + branchCode + @""", ""PersonalCode"":""" + personalCode + @"""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            });
//        }
//    }
//}
