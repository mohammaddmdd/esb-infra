
namespace Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases  username=""{username}"" password=""{password}"" ip=""{ip}""  currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
        <usecase pattern=""search-customer-image-inquiryInfo-by-customerNumber.txt"" subsystem=""customer"" name=""search-customer-image-inquiryInfo-by-customerNumber"">
            <request no=""1"">
                <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
