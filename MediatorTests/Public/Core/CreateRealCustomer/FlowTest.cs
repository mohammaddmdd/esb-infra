using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CreateRealCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Core.CreateRealCustomer.Mediator>
    {
        [Fact]
        public async Task Mediator_CreateRealCustomer_Sucessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""Religion"": ""نامعلوم"",

                                            ""Title"": ""آقاي"",
                                            ""CustomerGroup"": ""عادي"",
                                            ""Sex"": ""مرد"",
                                            ""RegisterLocation"": ""تهران"",
                                            ""Country"": ""ایران"",
                                            ""Surname"": ""دکتر"",
                                            ""Marriage"": ""متأهل"",
                                            ""ContactNumber"": ""02144075923"",
                                            ""SerialType"": ""SERIAL_TYPE_PRIMARY"",
                                            ""BirthCertificateNo"": ""0015234800"",
                                            ""BirthCertificateSerialNo"": ""ا14445698"",
                                            ""BirthLocation"": ""تهران"",
                                            ""Education"": ""دکترا"",
                                            ""FirstName"": ""محسن"",
                                            ""LastName"": ""حاتمی کیا"",
                                            ""FatherName"": ""محمود"",
                                            ""BirthCountry"":""ایران"",
                                            ""BirthDate"": ""1361/06/30"",
                                            ""nationalCodeSerialNumber"":"""",
                                            ""registerZoneNumber"":"""",
                                            ""NationalCode"": ""0015234800"",
                                            ""CellphoneNumber"": ""09000000000"",
                                            ""VerifiedCellPhoneNumber"": ""true"",
                                            ""Addresses"": [

                                            {
                                                ""AddressHidden"":""ساری بلوار طالقانی خیابان دانش دانش 1"",
                                                ""State"":""تهران"",
                                                ""City"": ""تهران"",
                                                ""MainStreet"": ""باغ فیض"",
                                                ""Alley"": ""بن بست شهید مختاری"",
                                                ""Plaque"": ""36"",
                                                ""Floor"": ""پنجم"",
                                                ""Unit"": """",
                                                ""PostalCode"": ""1473138516"",
                                                ""Type"": ""محل سکونت"",
                                                ""Email"":"""",
                                                ""fax"":"""",
                                                ""phoneNo"":""02124597000"",
                                                ""telex"":"""",
                                                ""cellphoneNo"":""09000000000""
                                            }],
                                            ""jobs"":[
                                            {
                                                ""JobType"":""کارمند""  ,
                                                ""JobDescription"":""test-createrealcustomer""
                                            }
                                            ]
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                      <customerNumber>52107</customerNumber>
                                      <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                      <rsCode>CU_01</rsCode>
                                      <transactionCode>-1</transactionCode>
                                      <otherValues/>
                                      <errorMessage></errorMessage>
                                      <responseTimeMillis>30670</responseTimeMillis>
                                      <requestDateTime>1399/04/24-15:25.13.152</requestDateTime>
                                      <responseDateTime>1399/04/24-15:25.43.822</responseDateTime>
                                    </com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidAddress_Unsucess1673()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""Religion"": ""نامعلوم"",

                                            ""Title"": ""آقاي"",
                                            ""CustomerGroup"": ""عادي"",
                                            ""Sex"": ""مرد"",
                                            ""RegisterLocation"": ""تهران"",
                                            ""Country"": ""ایران"",
                                            ""Surname"": ""دکتر"",
                                            ""Marriage"": ""متأهل"",
                                            ""ContactNumber"": ""02144075923"",
                                            ""SerialType"": ""SERIAL_TYPE_PRIMARY"",
                                            ""BirthCertificateNo"": ""0015234800"",
                                            ""BirthCertificateSerialNo"": ""ا14445698"",
                                            ""BirthLocation"": ""تهران"",
                                            ""Education"": ""دکترا"",
                                            ""FirstName"": ""محسن"",
                                            ""LastName"": ""حاتمی کیا"",
                                            ""FatherName"": ""محمود"",
                                            ""BirthCountry"":""ایران"",
                                            ""BirthDate"": ""1361/06/30"",
                                            ""nationalCodeSerialNumber"":"""",
                                            ""registerZoneNumber"":"""",
                                            ""NationalCode"": ""0015234800"",
                                            ""CellphoneNumber"": ""09000000000"",
                                            ""VerifiedCellPhoneNumber"": ""true"",
                                            ""Addresses"": [

                                            {
                                                ""AddressHidden"":""ساری بلوار طالقانی خیابان دانش دانش 1"",
                                                ""State"":""تهران"",
                                                ""City"": ""تهران"",
                                                ""MainStreet"": ""باغ فیض"",
                                                ""Alley"": ""بن بست شهید مختاری"",
                                                ""Plaque"": ""36"",
                                                ""Floor"": ""پنجم"",
                                                ""Unit"": """",
                                                ""PostalCode"": ""1473138516"",
                                                ""Type"": ""محل سکونت"",
                                                ""Email"":"""",
                                                ""fax"":"""",
                                                ""phoneNo"":"""",
                                                ""telex"":"""",
                                                ""cellphoneNo"":""""
                                            }],
                                            ""jobs"":[
                                            {
                                                ""JobType"":""کارمند""  ,
                                                ""JobDescription"":""test-createrealcustomer""
                                            }
                                            ]
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                          <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                          <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                          <rsCode>CU_98</rsCode>
                                          <transactionCode>-1</transactionCode>
                                          <otherValues/>
                                          <errorMessage>تلفن در قسمت آدرس را وارد کنید.</errorMessage>
                                          <responseTimeMillis>11590</responseTimeMillis>
                                          <requestDateTime>1399/04/24-15:22.31.365</requestDateTime>
                                          <responseDateTime>1399/04/24-15:22.42.955</responseDateTime>
                                        </com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("آدرس را وارد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_DuplicateCustomer_Unsucess1673()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""Religion"": ""نامعلوم"",

                                            ""Title"": ""آقاي"",
                                            ""CustomerGroup"": ""عادي"",
                                            ""Sex"": ""مرد"",
                                            ""RegisterLocation"": ""تهران"",
                                            ""Country"": ""ایران"",
                                            ""Surname"": ""دکتر"",
                                            ""Marriage"": ""متأهل"",
                                            ""ContactNumber"": ""02144075923"",
                                            ""SerialType"": ""SERIAL_TYPE_PRIMARY"",
                                            ""BirthCertificateNo"": ""0015234800"",
                                            ""BirthCertificateSerialNo"": ""ا14445698"",
                                            ""BirthLocation"": ""تهران"",
                                            ""Education"": ""دکترا"",
                                            ""FirstName"": ""محسن"",
                                            ""LastName"": ""حاتمی کیا"",
                                            ""FatherName"": ""محمود"",
                                            ""BirthCountry"":""ایران"",
                                            ""BirthDate"": ""1361/06/30"",
                                            ""nationalCodeSerialNumber"":"""",
                                            ""registerZoneNumber"":"""",
                                            ""NationalCode"": ""0015234800"",
                                            ""CellphoneNumber"": ""09000000000"",
                                            ""VerifiedCellPhoneNumber"": ""true"",
                                            ""Addresses"": [

                                            {
                                                ""AddressHidden"":""ساری بلوار طالقانی خیابان دانش دانش 1"",
                                                ""State"":""تهران"",
                                                ""City"": ""تهران"",
                                                ""MainStreet"": ""باغ فیض"",
                                                ""Alley"": ""بن بست شهید مختاری"",
                                                ""Plaque"": ""36"",
                                                ""Floor"": ""پنجم"",
                                                ""Unit"": """",
                                                ""PostalCode"": ""1473138516"",
                                                ""Type"": ""محل سکونت"",
                                                ""Email"":"""",
                                                ""fax"":"""",
                                                ""phoneNo"":""02124597000"",
                                                ""telex"":"""",
                                                ""cellphoneNo"":""09000000000""
                                            }],
                                            ""jobs"":[
                                            {
                                                ""JobType"":""کارمند""  ,
                                                ""JobDescription"":""test-createrealcustomer""
                                            }
                                            ]
                                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                          <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                          <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                          <rsCode>CU_98</rsCode>
                                          <transactionCode>-1</transactionCode>
                                          <otherValues/>
                                          <errorMessage>مشتري حقيقي با اين مشخصات وجود دارد(ترکيب نام، نام خانوادگي، نام پدر و شماره شناسنامه) محسن حاتمی کیا فرزند محمود شماره شناسنامه 0015234800  صادره از تهران</errorMessage>
                                          <responseTimeMillis>53774</responseTimeMillis>
                                          <requestDateTime>1399/04/24-15:18.20.095</requestDateTime>
                                          <responseDateTime>1399/04/24-15:19.13.869</responseDateTime>
                                        </com.fanap.business.customer.valueobjects.SearchCustomerVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("مشتري حقيقي با اين مشخصات وجود دارد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidInputData_Unsucess1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                   ""Religion"": ""نامعلوم"",

                                            ""Title"": ""آقاي"",
                                            ""CustomerGroup"": ""عادي"",
                                            ""Sex"": ""مرد"",
                                            ""RegisterLocation"": ""تهران"",
                                            ""Country"": ""ایران"",
                                            ""Surname"": ""دکتر"",
                                            ""Marriage"": ""متأهل"",
                                            ""ContactNumber"": ""02144075923"",
                                            ""SerialType"": ""SERIAL_TYPE_PRIMARY"",
                                            ""BirthCertificateNo"": ""0015234800"",
                                            ""BirthCertificateSerialNo"": ""ا14445698"",
                                            ""BirthLocation"": ""تهران"",
                                            ""Education"": ""دکترا"",
                                            ""FirstName"": ""محسن"",
                                            ""LastName"": ""حاتمی کیا"",
                                            ""FatherName"": ""محمود"",
                                            ""BirthCountry"":""ایران"",
                                            ""BirthDate"": ""1361/06/30"",
                                            ""nationalCodeSerialNumber"":"""",
                                            ""registerZoneNumber"":"""",
                                            ""NationalCode"": ""0015234800"",
                                            ""CellphoneNumber"": ""09000000000"",
                                            ""VerifiedCellPhoneNumber"": ""true"",
                                            ""Addresses"": [

                                            {
                                                ""AddressHidden"":""ساری بلوار طالقانی خیابان دانش دانش 1"",
                                                ""State"":""تهران"",
                                                ""City"": ""تهران"",
                                                ""MainStreet"": ""باغ فیض"",
                                                ""Alley"": ""بن بست شهید مختاری"",
                                                ""Plaque"": ""36"",
                                                ""Floor"": ""پنجم"",
                                                ""Unit"": """",
                                                ""PostalCode"": ""1473138516"",
                                                ""Type"": ""محل سکونت"",
                                                ""Email"":"""",
                                                ""fax"":"""",
                                                ""phoneNo"":""02124597000"",
                                                ""telex"":"""",
                                                ""cellphoneNo"":""09000000000""
                                            }],
                                            ""jobs"":[
                                            {
                                                ""JobType"":""""  ,
                                                ""JobDescription"":""test-createrealcustomer""
                                            }
                                            ]
                                        }");


            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_ValidInputDataWithSignature_GardeshgariSucess()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Religion"":""نامعلوم"",
                                                    ""Title"":""آقاي"",
                                                    ""CustomerGroup"":""عادي"",
                                                    ""Sex"":""مرد"",
                                                    ""RegisterLocation"":""تهران"",
                                                    ""Country"":""IRN"",
                                                    ""Surname"":""دکتر"",
                                                    ""Marriage"":""متأهل"",
                                                    ""ContactNumber"":""02144075923"",
                                                    ""SerialType"":""SERIAL_TYPE_PRIMARY"",
                                                    ""BirthCertificateNo"":""0"",
                                                    ""BirthCertificateSerialNo"":""ا14445698"",
                                                    ""BirthLocation"":""تهران"",
                                                    ""Education"":""دکترا"",
                                                    ""FirstName"":""حمید"",
                                                    ""LastName"":""حاتمی کیا"",
                                                    ""FatherName"":""محمود"",
                                                    ""BirthCountry"":""ایران"",
                                                    ""BirthDate"":""1361/06/30"",
                                                    ""nationalCodeSerialNumber"":"""",
                                                    ""registerZoneNumber"":"""",
                                                    ""NationalCode"":""3309964865"",
                                                    ""CellphoneNumber"":""09000000000"",
                                                    ""VerifiedCellPhoneNumber"":""true"",
                                                    ""SignatureOrStampPicture"" : ""iVBORw0KGgoAAAANSUhEUgAAABkAAAAUCAMAAABPqWaPAAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAAyBpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuMC1jMDYwIDYxLjEzNDc3NywgMjAxMC8wMi8xMi0xNzozMjowMCAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENTNSBXaW5kb3dzIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOkYwNDQxQTMyNEMwMjExRTY5RjNGRERCRDhBNjM1NURFIiB4bXBNTTpEb2N1bWVudElEPSJ4bXAuZGlkOkYwNDQxQTMzNEMwMjExRTY5RjNGRERCRDhBNjM1NURFIj4gPHhtcE1NOkRlcml2ZWRGcm9tIHN0UmVmOmluc3RhbmNlSUQ9InhtcC5paWQ6RjA0NDFBMzA0QzAyMTFFNjlGM0ZEREJEOEE2MzU1REUiIHN0UmVmOmRvY3VtZW50SUQ9InhtcC5kaWQ6RjA0NDFBMzE0QzAyMTFFNjlGM0ZEREJEOEE2MzU1REUiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz6rv2oeAAADAFBMVEX8/Pz9/f339/cAAADn5+f7+/v5+fn4+Pjr6+u/v7/o6OjX19fx8vMdHR3o6uvw8PBCX4rj4+MpUIfg4ODLy8vJycn4+fv3+Pvi4uLv8PH8/fze3t3f39/v7+/y9fkQEBDd3d37+/wMPHX+//vY2drb29xFbZ9Ha5fO1uJcXFzh5Ofi4uPR2ePu7/BRUVHm5uZpaWkyXJHh4eLo6er29vnO2eciS4D9/P/P2uYWRoD3+fju7u7h4eHl5eXn6elZWVne4ubv8vS4w9De4eXb29vw8PGLi4v29va8x9e+yNXX19jR0dHPz88KOnPW2tzw8fOZmZnk5OXT09Pk5ORWVlb19fX29/dObprb3uHj4+X9/f7w8fHw8vPa2tr6+voRQYDAzdstTXn9/PwbGxvo6u3S0tLZ2tv+/v7///8AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADvcZDaAAAA1klEQVR42mLIQAeMDAyMQMjAkIELECGTzsPHF5OORUbRWSvMyi6QDUMmPcJBztTC3F+fAV1G189RWc1QSjxFEl0m0lUn3DJePUHMOB1VJt0oSUNIydfMI4OFAU2PdnRGhkBiRgabLbpp1tLpGZ5OGRkcshiulnDhicowseF0Y8HwKZeXSpqqjN5/TS6M0GFkcmfM8OH9by"", 
                                                    ""Addresses"": [{""AddressHidden"":""ساری بلوار طالقانی خیابان دانش دانش 1"",
                                                    ""State"":""تهران"",
                                                    ""City"":""تهران"",
                                                    ""MainStreet"":""باغ فیض"",
                                                    ""Alley"":""بن بست شهید مختاری"",
                                                    ""Plaque"":""36"",
                                                    ""Floor"":""پنجم"",
                                                    ""Unit"":"""",
                                                    ""PostalCode"":""1473138516"",
                                                    ""Type"":""محل سکونت"",
                                                    ""Email"":"""",
                                                    ""fax"":"""",
                                                    ""phoneNo"":""02124597000"",
                                                    ""telex"":"""",
                                                    ""cellphoneNo"":""09000000000""}],
                                                    ""jobs"":[
                                                    {""JobType"":""کارمند""  ,
                                                    ""JobDescription"":""test-createrealcustomer""}]}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerVO>
                                      <customerNumber>52107</customerNumber>
                                      <updateCellPhoneVerificationStatus>false</updateCellPhoneVerificationStatus>
                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                      <rsCode>CU_01</rsCode>
                                      <transactionCode>-1</transactionCode>
                                      <otherValues/>
                                      <errorMessage></errorMessage>
                                      <responseTimeMillis>30670</responseTimeMillis>
                                      <requestDateTime>1399/04/24-15:25.13.152</requestDateTime>
                                      <responseDateTime>1399/04/24-15:25.43.822</responseDateTime>
                                    </com.fanap.business.customer.valueobjects.SearchCustomerVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
