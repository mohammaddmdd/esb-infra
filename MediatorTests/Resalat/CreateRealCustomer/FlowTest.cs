using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.CreateRealCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.CreateRealCustomer.Mediator>
    {
        [Fact]
        public async Task CreateRealCustomer_WhenInputIsValid_ReturnSuccessResponse()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'faName': 'عسل',
    'faLastName': 'سعادت',
    'fatherName': 'امیر',
    'birthCertificateNumber': '3860629824',
    'birthPlace': 'تهران',
    'birthDate': '1395/05/14',
    'nationalCode': '0759488010',
    'registerLocation': 'تهران',
    'hozehShenasnameh': 'تهران',
    'nationality': 'ايران',
    'religion': 'Shye',
    'isWoman': 'true',
    'isMarried': 'false',
    'isMoghim': 'false',
    'education': 'کارشناسي',
    'hamyarCode': '55',
    'enName': 'asal',
    'enLastName': 'saadat',
    'serialShenasnameh': {
        'noeShensname': 'AlmosannaGhadim',
        'serialNumber': '1',
        'textSerial': '712345'
    },
    'serialNationalCard': '222222',
    'occupation': 'فرهنگي',
    'mobile': '09123526326',
    'email': 'dfsd@sdgfvg.com',
    'homeAddress': {
        'cityId': '16',
        'provinceId': '8',
        'street': 'آبی',
        'unit': '3',
        'postalCode': '1234569870',
        'phone1': '33333333',
        'alley': 'سی',
        'number': '6',
        'floor': '2',
        'fax': '777'
    } ,
    'workAddress': {
         'cityId': '16',
        'provinceId': '8',
        'street': 'سیب',
        'unit': 'سی',
        'postalCode': '1234567890',
        'phone1': '222222222',
        'alley': '2',
        'number': '2222222',
        'floor': '22'
    },
'jobDescription': 'ندارد',
}");

            //Act
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"{""requestVersion"":309669,""serialNumber"":""2007/25693""}";

            //Assert
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("RequestVersion", response);
        }

        [Fact]
        public async Task CreateRealCustomer_WhenInputIsInvalid_ReturnUnSuccessResult()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'faName': 'عسل',
    'faLastName': 'سعادت',
    'fatherName': 'امیر',
    'birthCertificateNumber': '3860629824',
    'birthPlace': 'تهران',
    'birthDate': '1395/05/14',
    'nationalCode': '0759488010',
    'registerLocation': 'تهران',
    'hozehShenasnameh': 'تهران',
    'nationality': 'ايران',
    'religion': 'Shye',
    'isWoman': 'true',
    'isMarried': 'false',
    'isMoghim': 'false',
    'education': 'کارشناسي',
    'hamyarCode': '55',
    'enName': 'asal',
    'enLastName': 'saadat',
    'serialShenasnameh': {
        'noeShensname': 'AlmosannaGhadim',
        'serialNumber': '1',
        'textSerial': '712345'
    },
    'serialNationalCard': '222222',
    'occupation': 'فرهنگي',
    'mobile': '09123526326',
    'email': 'dfsd@sdgfvg.com',
    'homeAddress': {
        'cityId': '16',
        'provinceId': '8',
        'street': 'آبی',
        'unit': '3',
        'postalCode': '1234569870',
        'phone1': '33333333',
        'alley': 'سی',
        'number': '6',
        'floor': '2',
        'fax': '777'
    } ,
    'workAddress': {
        'cityId': '16',
        'provinceId': '8',
        'street': 'سیب',
        'unit': 'سی',
        'postalCode': '1234567890',
        'phone1': '222222222',
        'alley': '2',
        'number': '2222222',
        'floor': '22'
    },
'jobDescription': 'ندارد',
}");

            //Act
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{""errorCode"":13000,""message"":""کد ملی مورد نظر قبلاً ثبت شده است.""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            //Assert
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:false", response);
            Assert.Contains("RsCode:1929", response);
        }

        [Fact]
        public async Task CreateRealCustomer_WhenWorkAddresIsNull_ReturnSuccessResult()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'faName': 'عسل',
                                                                          'faLastName': 'سعادت',
                                                                          'fatherName': 'امیر',
                                                                          'BirthCertificateNumber': '4444',
                                                                          'birthPlace': 'تهران',
                                                                          'birthDate': '1395/05/14',
                                                                          'nationalCode': '0238990109',
                                                                          'RegisterLocation': 'تهران',
                                                                          'hozehShenasnameh': 'تهران',
                                                                          'nationality': 'ايران',
                                                                          'religion': 'Shye',
                                                                          'isWoman': 'true',
                                                                          'isMarried': 'false',
                                                                          'isMoghim': 'false',
                                                                          'education': 'کارشناسي',
                                                                          'hamyarCode': '55',
                                                                          'enName': 'asal',
                                                                          'enLastName': 'saadat',
                                                                          'serialShenasnameh': {
                                                                                         'noeShensname': 'AlmosannaGhadim',
                                                                          'SerialNumber': '1',
                                                                          'textSerial': '712345','alphabetSerial': '',
                                                                          'serialSection1': '',
                                                                          'serialSection2': ''
                                                                          },
                                                                          'serialNationalCard': '222222',
                                                                          'occupation': 'فرهنگي',
                                                                          'mobile': '09123526326',
                                                                          'email': 'dfsd@sdgfvg.com',
                                                                          'homeAddress': {
                                                                                          'cityId': '16',
                                                                          'provinceId': '8',
                                                                          'street': 'آبی',
                                                                          'unit': '3',
                                                                          'postalCode': '1234569870',
                                                                          'phone1': '33333333',
                                                                          'alley': 'سی',
                                                                          'number': '6',
                                                                          'floor': '2',
                                                                          'fax': '777'
                                                                          },
                                                                          'JobDescription':'ff'
                                                                          }");
            //Act
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.DoesNotContain("workAddress", DispatcherMessage.EndPointResponse);
            DispatcherMessage.EndPointResponse = @"{""requestVersion"":309669,""serialNumber"":""2007/25693""}";

            //Assert
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("RequestVersion", response);
        }
        [Fact]
        public async Task CreateRealCustomer_WhenWorkAddressIsNotNullButSomePropertiesHaveValueAndDontMeetTheRules_ReturnUnSuccessResult()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'faName': 'عسل',
                                                                          'faLastName': 'سعادت',
                                                                          'fatherName': 'امیر',
                                                                          'BirthCertificateNumber': '4444',
                                                                          'birthPlace': 'تهران',
                                                                          'birthDate': '1395/05/14',
                                                                          'nationalCode': '0238990109',
                                                                          'RegisterLocation': 'تهران',
                                                                          'hozehShenasnameh': 'تهران',
                                                                          'nationality': 'ايران',
                                                                          'religion': 'Shye',
                                                                          'isWoman': 'true',
                                                                          'isMarried': 'false',
                                                                          'isMoghim': 'false',
                                                                          'education': 'کارشناسي',
                                                                          'hamyarCode': '55',
                                                                          'enName': 'asal',
                                                                          'enLastName': 'saadat',
                                                                          'serialShenasnameh': {
                                                                                         'noeShensname': 'AlmosannaGhadim',
                                                                          'SerialNumber': '1',
                                                                          'textSerial': '712345','alphabetSerial': '',
                                                                          'serialSection1': '',
                                                                          'serialSection2': ''
                                                                          },
                                                                          'serialNationalCard': '222222',
                                                                          'occupation': 'فرهنگي',
                                                                          'mobile': '09123526326',
                                                                          'email': 'dfsd@sdgfvg.com',
                                                                          'homeAddress': {
                                                                                          'cityId': '16',
                                                                          'provinceId': '8',
                                                                          'street': 'آبی',
                                                                          'unit': '3',
                                                                          'postalCode': '1234569870',
                                                                          'phone1': '33333333',
                                                                          'alley': 'سی',
                                                                          'number': '6',
                                                                          'floor': '2',
                                                                          'fax': '777'
                                                                           
                                                                          },
                                                                            'workAddress': {
                                                                            'cityId': '',
                                                                            'provinceId': '8',
                                                                            'street': '',
                                                                            'postalCode': '1',
                                                                            'phone1': '222222222',
                                                                            'number': '2222222',
                                                                                            },
                                                                           'JobDescription':'ff'
                                                                          }");
            //Assert
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task CreateRealCustomer_WhenInputIsValidAndWorkAddressIsEmpty_ReturnSuccessResponse()
        {
            //Arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    'faName': 'عسل',
    'faLastName': 'سعادت',
    'fatherName': 'امیر',
    'birthCertificateNumber': '3860629824',
    'birthPlace': 'تهران',
    'birthDate': '1395/05/14',
    'nationalCode': '0759488010',
    'registerLocation': 'تهران',
    'hozehShenasnameh': 'تهران',
    'nationality': 'ايران',
    'religion': 'Shye',
    'isWoman': 'true',
    'isMarried': 'false',
    'isMoghim': 'false',
    'education': 'کارشناسي',
    'hamyarCode': '55',
    'enName': 'asal',
    'enLastName': 'saadat',
    'serialShenasnameh': {
        'noeShensname': 'AlmosannaGhadim',
        'serialNumber': '1',
        'textSerial': '712345'
    },
    'serialNationalCard': '222222',
    'occupation': 'فرهنگي',
    'mobile': '09123526326',
    'email': 'dfsd@sdgfvg.com',
    'homeAddress': {
        'cityId': '16',
        'provinceId': '8',
        'street': 'آبی',
        'unit': '3',
        'postalCode': '1234569870',
        'phone1': '33333333',
        'alley': 'سی',
        'number': '6',
        'floor': '2',
        'fax': '777'
    } ,
    'workAddress': {
        'cityId': '',
        'provinceId': '',
        'street': '',
        'unit': '',
        'postalCode': '',
        'phone1': '',
        'alley': '',
        'number': '',
        'floor': ''
    },
'jobDescription': 'ندارد',
}");

            //Act
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.DoesNotContain("workAddress", DispatcherMessage.EndPointResponse);

            DispatcherMessage.EndPointResponse = @"{""requestVersion"":309669,""serialNumber"":""2007/25693""}";

            //Assert
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("RequestVersion", response);
        }
    }
}
