using System;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using static Test.Unit.Shared.Generators.RandomGenerator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                     {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_InvalidValidShahabCd(),
                        ErrorLists=new List<ErrorItem>{ new ErrorItem { ParamPath= "Customer.ShahabCd" ,ParamName= "ShahabCd",Code= RsCodeResource.InvalidValueFormat.ToInt(),Desc= RsCodeResource.InvalidValueFormat } }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_NotSetReturnValue()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_NotSetHasError()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_HasErrorFalse_ReturnValueFalse()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_HasErrorTrue_ReturnValueFalse()
                    }
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutFlowBadData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = Build_InvalidResponse()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = string.Empty
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = null
                    }
                };

                return theoryData;
            }
        }

        #region PrivateMethods

        private static string Build_InvalidValidShahabCd()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <SendTashilatGroupResponse xmlns=""http://tempuri.org/"">
                         <SendTashilatGroupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                         <a:Errors>
                         <a:Error>
                         <a:ErrorCd>11</a:ErrorCd>
                         <a:ErrorDsc>ShahabCd</a:ErrorDsc>
                         </a:Error>
                         </a:Errors>
                         <a:HasError>true</a:HasError>
                         <a:ReturnValue>false</a:ReturnValue>
                         </SendTashilatGroupResult>
                         </SendTashilatGroupResponse>
                         </s:Body>
                       </s:Envelope>";
        }

        private static string Build_NotSetReturnValue()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <SendTashilatGroupResponse xmlns=""http://tempuri.org/"">
                         <SendTashilatGroupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                         <a:Errors>
                         <a:Error>
                         <a:ErrorCd>11</a:ErrorCd>
                         <a:ErrorDsc>ShahabCd</a:ErrorDsc>
                         </a:Error>
                         </a:Errors>
                         <a:HasError>true</a:HasError>                       
                         </SendTashilatGroupResult>
                         </SendTashilatGroupResponse>
                         </s:Body>
                       </s:Envelope>";
        }

        private static string Build_NotSetHasError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <SendTashilatGroupResponse xmlns=""http://tempuri.org/"">
                         <SendTashilatGroupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">                                                
                         <a:ReturnValue>true</a:ReturnValue>
                         </SendTashilatGroupResult>
                         </SendTashilatGroupResponse>
                         </s:Body>
                       </s:Envelope>";
        }

        private static string Build_HasErrorFalse_ReturnValueFalse()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <SendTashilatGroupResponse xmlns=""http://tempuri.org/"">
                         <SendTashilatGroupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">                         
                         <a:HasError>false</a:HasError>
                         <a:ReturnValue>false</a:ReturnValue>
                         </SendTashilatGroupResult>
                         </SendTashilatGroupResponse>
                         </s:Body>
                       </s:Envelope>";
        }

        private static string Build_HasErrorTrue_ReturnValueFalse()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <SendTashilatGroupResponse xmlns=""http://tempuri.org/"">
                         <SendTashilatGroupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">                         
                         <a:HasError>true</a:HasError>
                         <a:ReturnValue>true</a:ReturnValue>
                         </SendTashilatGroupResult>
                         </SendTashilatGroupResponse>
                         </s:Body>
                       </s:Envelope>";
        }

        private static string Build_InvalidResponse()
        {
            return StringMaker.Get();
        }

        #endregion
    }
}
