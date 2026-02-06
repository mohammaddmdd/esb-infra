using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.ResponseModelBuilder
{

    public class BaseResponseModelBuilder
    {
        public static string BuildSuccessModel()
        {
            return $@"
                <s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
   <s:Body>
      <GetFollowCDResponse xmlns=""http://tempuri.org/"">
         <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:Errors/>
            <a:HasError>$""{false}""</a:HasError>
            <a:ReturnValue>$""{RandomGenerator.StringMaker.GetNumeric(16)}""</a:ReturnValue>
         </GetFollowCDResult>
      </GetFollowCDResponse>
   </s:Body>
</s:Envelope>
";
        }
        public static string BuildUnsuccessModel()
        {
            return $@"
<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
   <s:Body>
      <GetFollowCDResponse xmlns=""http://tempuri.org/"">
         <GetFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:Errors>
               <a:Error>
                  <a:ErrorCd>11</a:ErrorCd>
                  <a:ErrorDsc>NationalCd</a:ErrorDsc>
               </a:Error>
            </a:Errors>
            <a:HasError>true</a:HasError>
            <a:ReturnValue i:nil=""true""/>
         </GetFollowCDResult>
      </GetFollowCDResponse>
   </s:Body>
</s:Envelope>
            ";
        }
    }
}
