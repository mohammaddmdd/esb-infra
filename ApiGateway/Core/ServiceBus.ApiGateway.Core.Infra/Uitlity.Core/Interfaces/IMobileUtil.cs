
namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IMobileUtil
    {
        bool IsValidMobilNumber(string number, string countyCode);
        string FormatMobileNumber(string number, string countyCode);
        string GetRegionCode(string number);
        string GetMobileNumberWithStar(string number, int digitNumbersFromLeft, int digitNumbersFromRight);
    }
}
