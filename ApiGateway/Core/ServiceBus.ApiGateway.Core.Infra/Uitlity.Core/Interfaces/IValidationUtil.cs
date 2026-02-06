
namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IValidationUtil
    {
        bool IsNationalCodeValid(string nationalCode);
        bool IsValidCardNumber(string value);
        bool IsValidCVV2(string value);
        bool IsValidEmail(string value);
        bool IsValidDateMonth(string value);
        bool IsValidDateYear(string value);
        bool IsValidAmount(decimal amount);
        bool IsValidPinCode(string value);
        bool IsPasargadCustomerIdValid(string customerId);
    }
}