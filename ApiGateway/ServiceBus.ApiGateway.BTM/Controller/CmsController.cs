using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ServiceBus.ApiGateway.BTM.Controller
{
    [Route("BTM")]
    [ApiController]
    public class CmsController : ControllerBase
    {
        [Route("generateOTP")]
        [HttpPost,HttpGet]
        public async Task<string> generateOTP(string serviceName, string userName, string password, string cardPAN, string trace, string amount)
        {
            return await Task.FromResult($@"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>
                                              <rsCode>Success</rsCode>
                                              <message>عمليات با موفقيت انجام شد</message>
                                              <inputData>General</inputData>
                                              <coreRSCode></coreRSCode>
                                              <mobileNumber>09134934698</mobileNumber>
                                              <dataValidUntilTimestamp>2020-04-30T23:11:58+0000</dataValidUntilTimestamp>
                                            </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>");
        }
    }
}