using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;

namespace MediatorTests.Public.Pichak.TransferCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.TransferCheque.Mediator>
    {
        
        public Mediator.Pichak.TransferCheque.Start.Mediator Starter =>
          (Mediator.Pichak.TransferCheque.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.TransferCheque.Start.Mediator));

        private readonly RequestModelBuilder _requestModelBuilder;
        private readonly ResponseBuilder _responseBuilder;

        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenHolderIsEmpty()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": """",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSayadIdIsEmpty()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": """",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenBankCodeIsEmpty()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":"""",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenReceiversIsNull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSignersIsNull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenAcceptTransferIsNull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenDescriptionIsNull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": """",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSayadIdLenghtIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""123456789123456789123456789"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenBankCodeLenghtIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""12"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenReceiversIdTypeValueIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
 ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""5""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenReceiversNameLenghtIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
 ""receivers"": [
        {
            ""name"": """",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenReceiversIdTypeAndIdCodeIsMissmatched()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
 ""receivers"": [
        {
            ""name"": ""اشکان رحیمی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""12345678"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSignersLenghtIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSignersIdTypeValueIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
 ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""5""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenSignersIdTypeAndIdCodeIsMissmatched()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": ""انتقال جهت خرید"",
 ""receivers"": [
        {
            ""name"": ""اشکان رحیمی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1234567891"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1234"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenAcceptTransferValueIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""description"": ""انتقال جهت خرید"",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task TransferCheque_ReturnUnsuccessResult_WhenDescriptionLenghtIsInvalid()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
{
    ""sayadId"": ""8370980000000686"",
    ""holder"": ""10010"",
    ""bankCode"":""051"",
    ""AcceptTransfer"": 1,
    ""description"": """",
    ""receivers"": [
        {
            ""name"": ""اشکان رحمانی"",
            ""idCode"": ""0337733337"",
            ""shahabId"": ""1000000337733337"",
            ""idType"": ""1""
        }
    ],
    ""signers"": [
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0076721108"",
                ""shahabId"": ""1210000076721108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 0
        },
        {
            ""signer"": {
            	""name"":""علی"",
                ""idCode"": ""0079991108"",
                ""shahabId"": ""1210000079991108"",
                ""idType"": ""1""
            },
            ""legalStamp"": 1
        }
    ],
    ""toIban"": ""920160000000000717891492""
}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
