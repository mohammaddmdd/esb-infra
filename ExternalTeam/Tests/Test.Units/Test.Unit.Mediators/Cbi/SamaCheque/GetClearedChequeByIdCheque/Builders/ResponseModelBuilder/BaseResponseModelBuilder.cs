using Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequeByIdCheque.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static string StringValidModel { get; }

        public static GetClearedChequeByIdChequeResult FailedModel { get; }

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
                            <GetClearedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">  
                                <GetClearedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                    <a:ErrorList/>        
                                    <a:IsValid>true</a:IsValid>             
                                    <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>                         
                                    <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>                            
                                    <a:Cheque>                             
                                        <a:Amount>{RandomGenerator.DecimalMaker.Get()}</a:Amount>                                 
                                        <a:BankCode>{RandomGenerator.IntegerMaker.Get()}</a:BankCode>                                      
                                        <a:BouncedAmount>{RandomGenerator.DecimalMaker.Get()}</a:BouncedAmount>                                           
                                        <a:BouncedDate>{RandomGenerator.StringMaker.Get()}</a:BouncedDate>                                                
                                        <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">                                                 
                                            <b:int>{RandomGenerator.IntegerMaker.Get()}</b:int>                                                     
                                        </a:BouncedReason>                                                      
                                        <a:BranchBounced>{RandomGenerator.StringMaker.Get()}</a:BranchBounced>                                                           
                                        <a:BranchOrigin>{RandomGenerator.StringMaker.Get()}</a:BranchOrigin>                                                                
                                        <a:ChannelKind>{RandomGenerator.IntegerMaker.Get()}</a:ChannelKind>                                                                     
                                        <a:CurrencyCode>{RandomGenerator.StringMaker.Get()}</a:CurrencyCode>                                                                          
                                        <a:CurrencyRate>{RandomGenerator.DecimalMaker.Get()}</a:CurrencyRate>                                                                                
                                        <a:DeadlineDate> {RandomGenerator.StringMaker.Get()}</a:DeadlineDate>                                                                                     
                                        <a:IBAN>{RandomGenerator.StringMaker.Get()}</a:IBAN>                                                                                          
                                        <a:Serial>{RandomGenerator.StringMaker.Get()}</a:Serial>                                                                                         
                                        <a:LetterDate>{RandomGenerator.StringMaker.Get()}</a:LetterDate>                                                                                              
                                        <a:LetterNumber/>                                                                                               
                                        <a:BouncedBranchName>{RandomGenerator.StringMaker.Get()}</a:BouncedBranchName>                                                                                                    
                                        <a:IdCheque>{RandomGenerator.LongMaker.Get()}</a:IdCheque>                                                                                                         
                                        <a:OriginBranchName>{RandomGenerator.StringMaker.Get()}</a:OriginBranchName>                                                                                                             
                                        <a:ClearedBank>{RandomGenerator.IntegerMaker.Get()}</a:ClearedBank>                                                                                                                  
                                        <a:ClearedBranch>{RandomGenerator.StringMaker.Get()}</a:ClearedBranch>                                                                                                                       
                                        <a:ClearedBranchName>{RandomGenerator.StringMaker.Get()}</a:ClearedBranchName>                                                                                                                            
                                        <a:ClearedDate>{RandomGenerator.StringMaker.Get()}</a:ClearedDate>                                                                                                                                 
                                        <a:ClearedType>{RandomGenerator.IntegerMaker.Get()}</a:ClearedType>                                                                                                                                      
                                    </a:Cheque>                                                                                                                                       
                                    <a:Customers>                                                                                                                                        
                                        <a:CustomerModel>                                                                                                                                         
                                            <a:FirstName>{RandomGenerator.StringMaker.Get()}</a:FirstName>                                                                                                                                              
                                            <a:LastName>{RandomGenerator.StringMaker.Get()}</a:LastName>                                                                                                                                                   
                                            <a:NationalId>5399896011</a:NationalId>                                                                                                                                                        
                                            <a:PersonType>{RandomGenerator.IntegerMaker.Get()}</a:PersonType>                                                                                                                                                             
                                            <a:CustomerType>{RandomGenerator.IntegerMaker.Get()}</a:CustomerType>                                                                                                                                                                  
                                        </a:CustomerModel>                                                                                                                                                                   
                                        <a:CustomerModel>                                                                                                                                                                    
                                            <a:FirstName>{RandomGenerator.StringMaker.Get()}</a:FirstName>                                                                                                                                                                         
                                            <a:LastName>{RandomGenerator.StringMaker.Get()}</a:LastName>                                                                                                                                                                              
                                            <a:NationalId>5499914990</a:NationalId>                                                                                                                                                                                   
                                            <a:PersonType>{RandomGenerator.IntegerMaker.Get()}</a:PersonType>                                                                                                                                                                                        
                                            <a:CustomerType>{RandomGenerator.IntegerMaker.Get()}</a:CustomerType>                                                                                                                                                                                             
                                        </a:CustomerModel>                                                                                                                                                                                              
                                    </a:Customers>                                                                                                                                                                                               
                                </GetClearedChequeByIdChequeResult>                                                                                                                                                                                               
                            </GetClearedChequeByIdChequeResponse>                                                                                                                                                                                               
                        </s:Body>
                    </s:Envelope> ";
        }

        private static string BuildStringUnSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <s:Body> 
                        <GetClearedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">  
                            <GetClearedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                <a:ErrorList>        
                                    <a:Error>         
                                        <a:ErrorCode>chq451</a:ErrorCode>              
                                        <a:Field/>               
                                    </a:Error>                
                                </a:ErrorList>                 
                                <a:IsValid>false</a:IsValid>                      
                                <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>                                  
                                <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>                                                                                                                                                                             
                            </GetClearedChequeByIdChequeResult>                                                                                                  
                        </GetClearedChequeByIdChequeResponse>                                                                                                  
                    </s:Body>
                </s:Envelope> ";
        }

        private static string BuildStringUnSuccessfulModelMultiError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <s:Body> 
                        <GetClearedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">  
                            <GetClearedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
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
                            </GetClearedChequeByIdChequeResult>                                                                                                  
                        </GetClearedChequeByIdChequeResponse>                                                                                                  
                    </s:Body>
                </s:Envelope> ";
        }
    }
}
