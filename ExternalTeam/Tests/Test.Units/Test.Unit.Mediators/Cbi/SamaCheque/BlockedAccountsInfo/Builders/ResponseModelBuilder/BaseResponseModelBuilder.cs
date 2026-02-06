using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.BlockedAccountsInfo.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static string StringValidModel { get; }

        public static GetBlockedAccountsByIdChequeResult FailedModel { get; }

        public static string StringFailedModel { get; }

        public static string StringFailedModelMultiError { get; }

        static BaseResponseModelBuilder()
        {
            StringValidModel = BuildStringSuccessfulModel();
            StringFailedModel = BuildStringUnSuccessfulModel();
            StringFailedModelMultiError = BuildStringUnSuccessfulModelMultiError();
        }

        public static TheoryData<InputTest> StringSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, StringValidModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.ChequeNotFound.ToSafeInt() }, StringFailedModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnSuccessfulModelMultiError
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { 1651 }, StringFailedModelMultiError),
                };

                return theoryData;
            }
        }

        private static string BuildStringSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <s:Body> 
                         <GetBlockedAccountsByIdChequeResponse xmlns =""http://tempuri.org/"">  
                              <GetBlockedAccountsByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                       <a:ErrorList/>
                                        <a:IsValid>true</a:IsValid>
                                             <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>
                                                         <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>
                                                              <a:ReturnValue>true</a:ReturnValue>
                                                                   <a:BlockedAccounts xmlns:b=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models"">                                    
                                                                        <HokmByIdCheque>
                                                                            <a:Amount>{RandomGenerator.LongMaker.Get()}</a:Amount>
                                                                               <a:MaskedIBAN>{RandomGenerator.StringMaker.Get()}</a:MaskedIBAN>                                          
                                                                                  <a:Bankcode>{RandomGenerator.IntegerMaker.Get()}</a:Bankcode>
                                                                                     <a:BankName>{RandomGenerator.StringMaker.Get()}</a:BankName>
                                                                                        <a:HokmStatusName>{RandomGenerator.StringMaker.Get()}</a:HokmStatusName>                                                   
                                                                                       </HokmByIdCheque>
                                                                                       <HokmByIdCheque>
                                                                                           <a:Amount>{RandomGenerator.LongMaker.Get()}</a:Amount>                                                      
                                                                                              <a:MaskedIBAN>{RandomGenerator.StringMaker.Get()}</a:MaskedIBAN>                                                         
                                                                                                 <a:Bankcode>{RandomGenerator.IntegerMaker.Get()}</a:Bankcode>                                                            
                                                                                                    <a:BankName>{RandomGenerator.StringMaker.Get()}</a:BankName>                                                               
                                                                                                       <a:HokmStatusName>{RandomGenerator.StringMaker.Get()}</a:HokmStatusName>                                                                  
                                                                                                      </HokmByIdCheque>                                                                  
                                                                                                  </a:BlockedAccounts>                                                                   
                                                                                               </GetBlockedAccountsByIdChequeResult>                                                                   
                                                                                           </GetBlockedAccountsByIdChequeResponse>                                                                   
                                                                                       </s:Body>
                                                                                    </s:Envelope>";
        }

        private static string BuildStringUnSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <s:Body> 
                        <GetBlockedAccountsByIdChequeResponse xmlns=""http://tempuri.org/"">  
                            <GetBlockedAccountsByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                <a:ErrorList>        
                                    <a:Error>         
                                        <a:ErrorCode>chq451</a:ErrorCode>              
                                        <a:Field/>               
                                    </a:Error>                
                                </a:ErrorList>                 
                                <a:IsValid>false</a:IsValid>                      
                                <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>                                  
                                <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>                                                                                                                                                                             
                            </GetBlockedAccountsByIdChequeResult>                                                                                                  
                        </GetBlockedAccountsByIdChequeResponse>                                                                                                  
                    </s:Body>
                </s:Envelope> ";
        }

        private static string BuildStringUnSuccessfulModelMultiError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <s:Body> 
                        <GetBlockedAccountsByIdChequeResponse xmlns=""http://tempuri.org/"">  
                            <GetBlockedAccountsByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                <a:ErrorList>        
                                    <a:Error>         
                                        <a:ErrorCode>chq451</a:ErrorCode>       
                                        <a:Field>IdCheque</a:Field>
                                    </a:Error> 
                                    <a:Error>         
                                        <a:ErrorCode>chq405</a:ErrorCode>
                                        <a:Field>IBAN</a:Field>
                                    </a:Error>
                                </a:ErrorList>                 
                                <a:IsValid>false</a:IsValid>                      
                                <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>                                  
                                <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>                                                                                                                                                                             
                            </GetBlockedAccountsByIdChequeResult>                                                                                                  
                        </GetBlockedAccountsByIdChequeResponse>                                                                                                  
                    </s:Body>
                </s:Envelope> ";
        }
    }
}
