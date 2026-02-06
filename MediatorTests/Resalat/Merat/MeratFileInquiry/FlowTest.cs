//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Resalat.Merat.MeratFileInquiry
//{
//    public class FlowTest : MediatorInitializer<Mediator.Merat.MeratFileInquiry.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidData_SuccessResult()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""1234567890""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{
//    ""data"": {
//        ""message"": ""سرویس با موفقیت فراخوانی شد"",
//        ""result"": {
//            ""merat"": {
//                ""NAME"": ""محمدحسين"",
//                ""FAMILY_NAME"": ""سدني"",
//                ""DEBT_CEILING"": 600000000,
//                ""NATIONAL_CODE"": ""2122490500"",
//                ""COMMITMENT_CEILING"": 1560000000,
//                ""NEW_SHOMARE_PARVANDE"": 10002,
//                ""EXPIRE_DATE"": 14000119084821500,
//                ""REMAIN_DEBT_CEILING"": 1560000000,
//                ""REPAY_MONTHLY_INSTALLMENT"": 24000000
//            },
//            ""tas"": {
//                ""totalRemainedSarResid"": 0,
//                ""totalRemainedMoavagh"": 0,
//                ""totalRemainedMashkuk"": 0
//            },
//            ""cheque"": {
//                ""chequeList"": [
//                    {
//                        ""chequeId"": ""121306617"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910320"",
//                        ""amountCheque"": 20000000,
//                        ""dateCheque"": ""13981202"",
//                        ""dateBackCheque"": ""13990206""
//                    },
//                    {
//                        ""chequeId"": ""123638530"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910326"",
//                        ""amountCheque"": 25000000,
//                        ""dateCheque"": ""13990125"",
//                        ""dateBackCheque"": ""13990127""
//                    },
//                    {
//                        ""chequeId"": ""121033669"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910327"",
//                        ""amountCheque"": 30000000,
//                        ""dateCheque"": ""13990131"",
//                        ""dateBackCheque"": ""13990131""
//                    },
//                    {
//                        ""chequeId"": ""121374225"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910348"",
//                        ""amountCheque"": 30000000,
//                        ""dateCheque"": ""13990202"",
//                        ""dateBackCheque"": ""13990207""
//                    },
//                    {
//                        ""chequeId"": ""121958697"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910328"",
//                        ""amountCheque"": 30000000,
//                        ""dateCheque"": ""13990225"",
//                        ""dateBackCheque"": ""13990225""
//                    },
//                    {
//                        ""chequeId"": ""122523007"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910329"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990231"",
//                        ""dateBackCheque"": ""13990311""
//                    },
//                    {
//                        ""chequeId"": ""122987947"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304091"",
//                        ""amountCheque"": 50000000,
//                        ""dateCheque"": ""13990325"",
//                        ""dateBackCheque"": ""13990326""
//                    },
//                    {
//                        ""chequeId"": ""123523381"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304092"",
//                        ""amountCheque"": 50000000,
//                        ""dateCheque"": ""13990325"",
//                        ""dateBackCheque"": ""13990407""
//                    },
//                    {
//                        ""chequeId"": ""123485163"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304093"",
//                        ""amountCheque"": 60000000,
//                        ""dateCheque"": ""13990331"",
//                        ""dateBackCheque"": ""13990331""
//                    },
//                    {
//                        ""chequeId"": ""123189535"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304103"",
//                        ""amountCheque"": 20000000,
//                        ""dateCheque"": ""13990331"",
//                        ""dateBackCheque"": ""13990331""
//                    },
//                    {
//                        ""chequeId"": ""123304387"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910330"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990401"",
//                        ""dateBackCheque"": ""13990401""
//                    },
//                    {
//                        ""chequeId"": ""124076328"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304096"",
//                        ""amountCheque"": 36000000,
//                        ""dateCheque"": ""13990425"",
//                        ""dateBackCheque"": ""13990425""
//                    },
//                    {
//                        ""chequeId"": ""124121685"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304098"",
//                        ""amountCheque"": 45000000,
//                        ""dateCheque"": ""13990425"",
//                        ""dateBackCheque"": ""13990425""
//                    },
//                    {
//                        ""chequeId"": ""124184422"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910341"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990425"",
//                        ""dateBackCheque"": ""13990428""
//                    },
//                    {
//                        ""chequeId"": ""124305643"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304099"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990431"",
//                        ""dateBackCheque"": ""13990431""
//                    },
//                    {
//                        ""chequeId"": ""124305600"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910344"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990431"",
//                        ""dateBackCheque"": ""13990431""
//                    },
//                    {
//                        ""chequeId"": ""124305599"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304097"",
//                        ""amountCheque"": 35000000,
//                        ""dateCheque"": ""13990431"",
//                        ""dateBackCheque"": ""13990431""
//                    },
//                    {
//                        ""chequeId"": ""125164976"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910342"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990525"",
//                        ""dateBackCheque"": ""13990525""
//                    },
//                    {
//                        ""chequeId"": ""125378177"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0137910343"",
//                        ""amountCheque"": 40000000,
//                        ""dateCheque"": ""13990531"",
//                        ""dateBackCheque"": ""13990601""
//                    },
//                    {
//                        ""chequeId"": ""125378182"",
//                        ""bankCode"": ""70"",
//                        ""branchCode"": ""00109"",
//                        ""bankBranch"": ""بانک قرض‌الحسنه رسالت - بانکداری اجتماعی متمرکز(بام)"",
//                        ""accountNumber"": ""000000001029604982"",
//                        ""chequeNumber"": ""0141304106"",
//                        ""amountCheque"": 30000000,
//                        ""dateCheque"": ""13990531"",
//                        ""dateBackCheque"": ""13990601""
//                    }
//                ]
//            }
//        }
//    },
//    ""meta"": {
//        ""shamsiDate"": ""13990623095654091""
//    }
//}";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//            Assert.Contains("ResultData :{ MeratFileInformation :{ Name :", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }
//        [Fact]
//        public async Task Mediator_validData_hasNoResultDataButSuccess()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""1234567890""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{""data"":{
//                               ""message"": "" سرویس با موفقیت فراخوانی شد "", 
//                               ""result"": {
//                                            ""message"": {
//                                                ""en"": ""This document does not exist"",          
//                                                ""fa"": "" این پرونده یافت نشد .""            
//                                    }
//                                        }
//                                    }, 
//                             ""meta"": { ""shamsiDate"": 13980404153455368 
//	                             }
//                            }";

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//            Assert.Contains("موردي يافت نشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));

//        }

//        [Fact]
//        public async Task Mediator_invalidData_UnsuccessResult()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0987654321""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{
//                                    ""status"": ""error"",
//                                    ""error"": {
//                                                    ""code"": ""autheticateFailed"",
//                                    ""message"": {
//                                                        ""fa"": "" نام کاربری یا رمز عبور اشتباه است !"",
//	                                    ""en"": ""Wrong username or password!""
//                                            }
//                                                }
//                                            }";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));

//        }
//        [Fact]
//        public async Task Mdiator_invalidInput_ThrowsError()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""98765432""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            });
//        }

//        [Fact]
//        public async Task Mediator_ChequeListEmpty_SuccessResult()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalId"":""0987654321""}");
//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = @"{
//                                        ""data"": {
//                                            ""message"": ""سرویس با موفقیت فراخوانی شد"",
//                                            ""result"": {
//                                                    ""merat"": {
//                                                        ""NAME"": """",
//                                                    ""FAMILY_NAME"": """",
//                                                    ""DEBT_CEILING"": 400000000,
//                                                    ""NATIONAL_CODE"": """",
//                                                    ""COMMITMENT_CEILING"": 2400000000,
//                                                    ""NEW_SHOMARE_PARVANDE"": 10004,
//                                                    ""EXPIRE_DATE"": 14000324160041900,
//                                                    ""REMAIN_DEBT_CEILING"": 2400000000,
//                                                    ""REPAY_MONTHLY_INSTALLMENT"": 40000000
//                                                    },
//                                                ""tas"": {
//                                                        ""totalRemainedSarResid"": 0,
//                                                    ""totalRemainedMoavagh"": 0,
//                                                    ""totalRemainedMashkuk"": 0
//                                                },
//                                                ""cheque"":[]
//                                        }
//                                    },
//                                        ""meta"": {
//                                            ""shamsiDate"": ""13990514095044407""
//                                        }
//                                    }";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//            Assert.Contains("ChequeInformationList :null", DispatcherMessage.EndPointResponse.Replace('"', ' '));


//        }
//    }
//}
