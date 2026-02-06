using System.Collections.Generic;
using System.Text;
using Mediator.Charging.TopUpChargeReverse;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse.Builders
{

    internal class RequestBuilder
    {
        #region defult values
        private const string ValidProductId = "03";

        private string _productId = ValidProductId;
        private string _guid = ReverseTopUpChargeReverseSharedData.Guid;
        private string _traceNo = "569823";
        private string _referenceNo = "895623458658";
        #endregion

        internal RequestBuilder WithProductId(string productId)
        {
            _productId = productId;
            return this;
        }
        internal RequestBuilder WithGuid(string guid)
        {
            _guid = guid;
            return this;
        }
        internal RequestBuilder WithTraceNo(string traceNo)
        {
            _traceNo = traceNo;
            return this;
        }
        internal RequestBuilder WithReferenceNo(string referenceNo)
        {
            _referenceNo = referenceNo;
            return this;
        }

        internal RequestModel Build()
        {
            return new RequestModel
            {
                ClientGuid = _guid,
                ReferenceNo = _referenceNo,
                TraceNo = _traceNo,
                TopupType = 1
            };
        }

        internal byte[] BuildSecondaryByte()
        {
            return Encoding.UTF8.GetBytes(new BcpRequestModel()
            {
                ProductId = _productId,
                Guid = "139901012050453334445555555555",
                TraceNo = "569823",
                ReferenceNo = "895623458658",
                Sender = "sender"
            }.ToJson());
        }

        internal byte[] BuildAsBytes(object obj)
        {
            return Encoding.UTF8.GetBytes(obj.ToJson());
        }

        internal byte[] BuildAsBytes()
        {
            return BuildAsBytes(Build());
        }

        internal BcpRequestModel BuildBcpModelUponRequestModel()
        {
            return new BcpRequestModel
            {
                ProductId = _productId,
                ReferenceNo = _referenceNo,
                TraceNo = _traceNo,
                TopupType = "1"
            };
        }

        internal IEnumerable<object[]> GetInvalidInputs()
        {
            var list = new List<object[]>();
            var invalids = BuildAnInvalidSutCollection();

            invalids.ForEach(item => list.Add(new object[] { item }));

            return list;
        }

        public List<RequestModel> BuildAnInvalidSutCollection()
        {
            //var validSut = GetAValidInstanceOfSut();

            //var rccc = validSut.GetType().GetProperties();
            var invalidSutCollection = new List<RequestModel>();

            var sutProperties = typeof(RequestModel).GetProperties();

            foreach (var property in sutProperties)
            {
                var jsonProperty = (JsonPropertyAttribute[])property.GetCustomAttributes(typeof(JsonPropertyAttribute), false);
                if (jsonProperty.Length == 0)
                    continue;

                if (jsonProperty[0].Required != Required.Always)
                    continue;

                var validSut = Build();
                property.SetValue(validSut, null);
                invalidSutCollection.Add(validSut);
            }

            return invalidSutCollection;
        }

    }
}
