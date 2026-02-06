using System.Text;
using Mediator.Charging.TopUpChargePurchase;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.TopUpChargePurchase
{
    internal class RequestBuilder
    {
        private int _topupType = 1;

        internal RequestBuilder WithTopupType(int topupType)
        {
            _topupType = topupType;
            return this;
        }

        internal byte[] BuildSecondaryByte()
        {
            return Encoding.UTF8.GetBytes(new BcpRequestModel()
            {
                TopupType = _topupType.ToString(),
                ChargeType = "3",
                Amount = "1000",
                PAN = "5022291022517668",
                Guid = "139901012050453334445555555555",
                MobileNumber = "09121236645",
                NationalCode = "0078987987",
                CompanyCode = "935",
                TraceNo = "569823",
                ReferenceNo = "895623458658",
                BranchIndex = "1426",
                RegionIndex = "693",
                RequestDate = "13980825",
                RequestTime = "235025",
                TerminalType = "59",
                Desc = "test",
                Sender = "sender"
            }.ToJson());
        }

        internal byte[] Build()
        {
            return Encoding.UTF8.GetBytes(new RequestModel()
            {
                TransactionId = "C5163-E80db8c36030d4c9384f26bb9e8806fc4-20201107151409156-3407",
                TopUpType = _topupType,
                ChargeType = 3,
                Amount = 1000,
                PAN = "5022291022517668",
                ClientGuid = "139901012050453334445555555555",
                MobileNumber = "09121236645",
                NationalCode = "0078987987",
                CompanyCode = 935,
                TraceNo = "569823",
                ReferenceNo = "895623458658",
                BranchIndex = "1426",
                RegionIndex = "693",
                RequestDate = "13980825",
                RequestTime = "235025",
                TerminalType = "59",
                Desc = "test"
            }.ToJson());
        }

        internal byte[] BuildInvalidInstance()
        {
            return Encoding.UTF8.GetBytes(new RequestModel()
            {
                TopUpType = _topupType,
                ChargeType = 3,
                Amount = 1000,
                ClientGuid = "139901012050453334445555555555",
                MobileNumber = "09121236645",
                CompanyCode = 935,
                TraceNo = "569823",
                ReferenceNo = "895623458658",
                BranchIndex = "1426",
                RegionIndex = "693",
                RequestDate = "13980825",
                RequestTime = "235025",
                TerminalType = "59",
                Desc = "test"
            }.ToJson());
        }

    }
}