using Xunit;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Models;
using System.Collections.Generic;

namespace MediatorTests.Public.Shaparak.CardHolderNumberVerification
{
    public class DataGenerator
    {
        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {                  
                   new InputRequest
                   {
                       TrackingNumber = "12345",
                       SourcePan = "1234567812345" ,
                       DestinationPan = "1234567812345",
                       CellphoneNumber = "09196887",
                       Amount =1000,
                       TerminalType = 388,
                       AcceptorCode = "123456789",
                       TerminalNumber ="12345678" ,
                       TransactionType = 1111,
                       AccessAddress = "asdf",                      
                       Rrn = "2" ,
                       Stan =3333337
                   }
                };
                return data;
            }
        }
        public static TheoryData<Response> ValidOutFlowData
        {
            get
            {
                var data = new TheoryData<Response>
                {
                     new Response
                    {
                        Errors = null,
                        RegistrationDate = "1570457495723",
                        RequestId = "23234234323",
                        Status = 1,
                        TrackingNumber = "3459034594"
                    }
            };
                return data;
            }
        }
        public static TheoryData<Response> InvalidOutFlowData
        {
            get
            {
                var data = new TheoryData<Response>
                {
                     new Response
                    {
                        Errors = new List<ResponseError>{ 
                            new ResponseError
                            {
                                ErrorCode=13,
                                ErrorDescription="عدم دریافت پاسخ از سرویس بیرونی",
                                ExtraData="notValid",
                                OriginalValue="TrackingNumber",
                                ReferenceName="TrackingNumber",
                            }
                        },
                        RegistrationDate = "1570457495723",
                        RequestId = "23234234323", 
                        Status = 2,
                        TrackingNumber = "3459034594"
                    }
                };
                return data;
            }
        }
    }
}
