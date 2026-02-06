using Newtonsoft.Json;

namespace Mediator.Cms.GetCardGroups
{
    public class RequestModel
    {
        public const int ExtendingCardType_ValidMinValue = 1;
        public const int ExtendingCardType_ValidMaxValue = 2;

        public const int DefPinValidationType_ValidMinValue = 1;
        public const int DefPinValidationType_ValidMaxValue = 3;

        public string Name { get; set; }
        public long? Code { get; set; }
        public long? ProductTypeCode { get; set; }
        public long? CardServiceProfileCode { get; set; }
        public long? ParentCode { get; set; }
        public long? FeeProfileCode { get; set; }
        public string DepositType { get; set; }
        public int? DefPin1ValidationType { get; set; }
        public int? ExtendingCardType { get; set; }
        public int? DefPin2ValidationType { get; set; }
        public bool? IsActive { get; set; }
        public bool? ChangeCVV2InExtend { get; set; }
        public bool? IsPassShouldBeChanged { get; set; }
        public int? ValidIntervalForExtendExpireDateFrom { get; set; }
        public int? ValidIntervalForExtendExpireDateTo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }

        public bool IsValid()
        {
            if (ExtendingCardType != null &&
                (ExtendingCardType < ExtendingCardType_ValidMinValue ||
                 ExtendingCardType > ExtendingCardType_ValidMaxValue))
                return false;

            if (DefPin1ValidationType != null &&
                (DefPin1ValidationType < DefPinValidationType_ValidMinValue ||
                 DefPin1ValidationType > DefPinValidationType_ValidMaxValue))
                return false;

            if (DefPin2ValidationType != null &&
                (DefPin2ValidationType < DefPinValidationType_ValidMinValue ||
                 DefPin2ValidationType > DefPinValidationType_ValidMaxValue))
                return false;

            return true;
        }
    }
}
