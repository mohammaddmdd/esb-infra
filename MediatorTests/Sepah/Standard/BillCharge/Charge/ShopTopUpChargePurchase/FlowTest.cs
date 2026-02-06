using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ShopTopUpChargePurchase
{
    public class FlowTest : MediatorInitializer<Mediator.Charging.ShopTopUpChargePurchase.Mediator>
    {
        public static IEnumerable<object[]> InvalidData = new List<object[]>
        {
            new object[]
            {
                @"{
                    'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
                    'ClientGuid': '92021011212073334445555555555',
                    'OperatorId': 1,
                    'PAN': '5022291012341234',
                    'ChargeType': 93,
                    'Amount': 10000,
                    'MobileNumber': '09352242703',
                    'ChargeMobileNumber': '09352242703',
                    'NationalCode': '0073553251',
                    'CompanyCode': 1935,
                    'TraceNo': '569823',
                    'ReferenceNo': '199883495712',
                    'BranchIndex': '1426',
                    'RegionIndex': '693',
                    'RequestDate': '13980825',
                    'RequestTime': '235025',
                    'TerminalType': '59',
                    'TerminalCode': '1'
                }"
            },
            new object[]
            {
                @"{
                    'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
                    'ClientGuid': '92021011212073334445555555555',
                    'OperatorId': 1,
                    'PAN': '5022291012341234',
                    'ChargeType': 93,
                    'Amount': 10000,
                    'MobileNumber': '09352242703',
                    'ChargeMobileNumber': '09352242703',
                    'NationalCode': '0073553251',
                    'CompanyCode': 1935,
                    'TopupType': 1,
                    'TraceNo': '569823',
                    'ReferenceNo': '199883495712',
                    'BranchIndex': '1426',
                    'RegionIndex': '693',
                    'RequestDate': '13980825',
                    'RequestTime': '235025',
                    'TerminalCode': '1'
                }"
            },
            new object[]
            {
                @"{
                    'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
                    'ClientGuid': '92021011212073334445555555555',
                    'OperatorId': 1,
                    'PAN': '5022291012341234',
                    'ChargeType': 93,
                    'Amount': 10000,
                    'MobileNumber': '09352242703',
                    'ChargeMobileNumber': '09352242703',
                    'NationalCode': '0073553251',
                    'CompanyCode': 1935,
                    'TopupType': 1,
                    'TraceNo': '569823',
                    'ReferenceNo': '199883495712',
                    'BranchIndex': '1426',
                    'RegionIndex': '693',
                    'RequestDate': '13980825',
                    'RequestTime': '235025',
                    'TerminalType': '59'
                }"
            }
        };

        public FlowTest()
        {
            DispatcherMessage.Client.CIFNickname = "abcdef";
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
            'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
            'ClientGuid': '92021011212073334445555555555',
            'OperatorId': 1,
            'PAN': '5022291012341234',
            'ChargeType': 93,
            'Amount': 10000,
            'MobileNumber': '09352242703',
            'ChargeMobileNumber': '09352242703',
            'NationalCode': '0073553251',
            'CompanyCode': 1935,
            'TopupType': 1,
            'TraceNo': '569823',
            'ReferenceNo': '199883495712',
            'BranchIndex': '1426',
            'RegionIndex': '693',
            'RequestDate': '13980825',
            'RequestTime': '235025',
            'TerminalType': '59',
            'TerminalCode': '1'
        }");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
            'Guid': 'esbfn92021011212073334445555555555',
            'RsCode': 0,
            'Error': null,
            'EChargeId': '895623458667',
            'TerminalType': '2',
            'MobileNumber': '09198194987',
            'ChargeType': '95',
            'Amount': '20000',
            'ReceivedDt': '2021‐04‐13 16:23:01',
            'PAN': '5022291023456543',
            'ReferenceNo': '895623458667',
            'TraceNo': '23458'
        }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_RsCode0()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
            'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
            'ClientGuid': '92021011212073334445555555555',
            'OperatorId': 1,
            'PAN': '5022291012341234',
            'ChargeType': 93,
            'Amount': 10000,
            'MobileNumber': '09352242703',
            'ChargeMobileNumber': '09352242703',
            'NationalCode': '0073553251',
            'CompanyCode': 1935,
            'TopupType': 1,
            'TraceNo': '569823',
            'ReferenceNo': '199883495712',
            'BranchIndex': '1426',
            'RegionIndex': '693',
            'RequestDate': '13980825',
            'RequestTime': '235025',
            'TerminalType': '59',
            'TerminalCode': '1'
        }");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
            'Guid':'esbfn92021011212073334445555555555',
            'RsCode':1,
            'Error':'اطلاعاتورودياشتباهميباشد.',
            'MobileNumber':'09198194987',
            'TerminalType':'2',
            'ChargeType':'95',
            'Amount':'100000',
            'NationalCode':'4065655456',
            'ReceivedDt':'2021‐04‐15  16:56:18',
            'PAN':'5022291023456543',
            'ReferenceNo':'896770455707',
            'TraceNo':'23458'
        }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_EmptyToken_BackToGetTokenMediator()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
            'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
            'ClientGuid': '92021011212073334445555555555',
            'OperatorId': 1,
            'PAN': '5022291012341234',
            'ChargeType': 93,
            'Amount': 10000,
            'MobileNumber': '09352242703',
            'ChargeMobileNumber': '09352242703',
            'NationalCode': '0073553251',
            'CompanyCode': 1935,
            'TopupType': 1,
            'TraceNo': '569823',
            'ReferenceNo': '199883495712',
            'BranchIndex': '1426',
            'RegionIndex': '693',
            'RequestDate': '13980825',
            'RequestTime': '235025',
            'TerminalType': '59',
            'TerminalCode': '1'
        }");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(0, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task Mediator_InvalidToken_BackToGetTokenMediator()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
            'TransactionId': 'C5163-Ecca9aa26b019445eb83b664db5089662-20210424094520262-3397',
            'ClientGuid': '92021011212073334445555555555',
            'OperatorId': 1,
            'PAN': '5022291012341234',
            'ChargeType': 93,
            'Amount': 10000,
            'MobileNumber': '09352242703',
            'ChargeMobileNumber': '09352242703',
            'NationalCode': '0073553251',
            'CompanyCode': 1935,
            'TopupType': 1,
            'TraceNo': '569823',
            'ReferenceNo': '199883495712',
            'BranchIndex': '1426',
            'RegionIndex': '693',
            'RequestDate': '13980825',
            'RequestTime': '235025',
            'TerminalType': '59',
            'TerminalCode': '1'
        }");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{'Guid':null,'RsCode':'01','Error':'Forbidden'}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(0, DispatcherMessage.MediatorIndex);
        }
    }
}
