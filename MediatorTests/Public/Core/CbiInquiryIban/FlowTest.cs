using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CbiInquiryIban
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.In.InquiryIbanCbi.Order.Mediator>
    {
        public Mediator.Core.DepositInquiryReceive.Mediator InquiryMediator =>
            (Mediator.Core.DepositInquiryReceive.Mediator)Activator.CreateInstance(typeof(Mediator.Core.DepositInquiryReceive.Mediator));

        public Mediator.Ex.In.InquiryIbanCbi.Result.Mediator MediatorEnd =>
           (Mediator.Ex.In.InquiryIbanCbi.Result.Mediator)Activator.CreateInstance(typeof(Mediator.Ex.In.InquiryIbanCbi.Result.Mediator));

        [Theory]
        //[InlineData("IR910620000000200015443005", "13920112000000000001", "BSIRIRTHXXX")]
        [InlineData("", "13920112000000000001", "BKBPIRTHXXX")]
        [InlineData("IR910620000000200015443005", "", "BKBPIRTHXXX")]
        [InlineData("IR910620000000200015443005", "13920112000000000001", "")]
        [InlineData("IR910620000000200015443005", "13920112000000000001", "MELIIRTHXX")]
        [InlineData("IR910620000000200015443005", "13920112000000000001", "MELIIRTHXXXX")]
        public async Task Mediator_InvalidData(string iban, string refNumber, string bicCode)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""IBAN"": ""{iban}"",
                                                                        ""PaymentCode"": ""123456789101112"",
                                                                        ""ReferenceNumber"": ""{refNumber}"",
                                                                        ""ApplicantBicCode"": ""{bicCode}""
                                                                    }}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("AccountStatus : 06", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""IBAN"": ""IR530220170001010000464001"",
                                                                        ""PaymentCode"": ""0"",
                                                                        ""ReferenceNumber"": ""13920112000000000001"",
                                                                        ""ApplicantBicCode"": ""BKBPIRTHXXX""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await InquiryMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @" <com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message03>
  <codeType>04</codeType>
  <inquiryValid>true</inquiryValid>
  <inquiryList>
    <com.fanap.business.deposit.service.valueobjects.newibaninquiry.IBANInquiryList>
      <firstName>بيمه</firstName>
      <lastName>مسي مهورنششاهندس</lastName>
      <inquiryCode>10103679754</inquiryCode>
      <isValid>true</isValid>
    </com.fanap.business.deposit.service.valueobjects.newibaninquiry.IBANInquiryList>
  </inquiryList>
  <depositNumber>1.10.2010.1</depositNumber>
  <accountStatus>03</accountStatus>
  <paymentCode>0</paymentCode>
  <paymentCodeValid>0</paymentCodeValid>
  <depositTitle>سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي- ريالي الهام خدابنده لو</depositTitle>
  <sharedCustomers>
    <com.fanap.service.customer.serviceobjects.SharedCustomer>
      <id>18416900871</id>
      <customerNumber>2010</customerNumber>
      <title>elhaaam بندخااداا</title>
      <fatherNameOrCompanyType>يحسم</fatherNameOrCompanyType>
      <certificateNumberOrRegisterationNumber>0</certificateNumberOrRegisterationNumber>
      <certificateSerialOrRegisterationSerial>د22654822</certificateSerialOrRegisterationSerial>
      <registerLocation>تهران</registerLocation>
      <registerLocationCode>10000</registerLocationCode>
      <birthDateOrRegisterDate>1371/12/08</birthDateOrRegisterDate>
      <nationality>ایران</nationality>
      <nationalityCode>IRN</nationalityCode>
      <nationalityId>18288838770</nationalityId>
      <addresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18424845078</id>
          <address>محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1</address>
          <phoneNumber>2533367082</phoneNumber>
          <cellphoneNo>09127186505</cellphoneNo>
          <email>elhamkhodabandelu@gmail.com</email>
          <postalCode>1915718181</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>REAL_ADDRESS_HOME</code>
            <value>محل سکونت</value>
            <category>
              <name>REAL_ADDRESS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288837456</id>
              <version>2</version>
            </category>
            <id>18288837458</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country>
              <isoCode>IRN</isoCode>
              <nahabCode>105</nahabCode>
              <states class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.Country.states</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </states>
              <code>IRN</code>
              <localName>Iran, Islamic Republic 55of</localName>
              <name>ایران</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <zone>
                <places class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.Zone.places</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </places>
                <code>12345</code>
                <localName>Asia</localName>
                <name>آسيا</name>
                <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </extraInfos>
                <id>18288838769</id>
                <version>90</version>
              </zone>
              <id>18288838770</id>
              <version>48</version>
            </country>
            <code>08</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18288838771</id>
            <version>19</version>
          </state>
          <city>
            <centralBankCode>100</centralBankCode>
            <nahabCode>100</nahabCode>
            <state>
              <cities class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cities>
              <country reference=""../../../state/country""/>
              <code>02</code>
              <localName>Azarbaijan,East</localName>
              <name>آذربايجان شرقي</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <id>18424805419</id>
              <version>12</version>
            </state>
            <code>10000</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838772</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <zone reference=""../../state/country/zone""/>
            <id>18288838772</id>
            <version>3</version>
            <manualId>100</manualId>
          </city>
          <mainStreet>وليعصر</mainStreet>
          <alley>کوچه</alley>
          <plaque>38</plaque>
          <floor>3</floor>
          <unit>1</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </addresses>
      <signatures>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18416923786</id>
          <signature class=""dynamic-proxy"">
            <interface>java.sql.Blob</interface>
            <interface>org.hibernate.engine.jdbc.WrappedBlob</interface>
            <interface>java.io.Serializable</interface>
            <handler class=""org.hibernate.engine.jdbc.SerializableBlobProxy""/>
          </signature>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>SIGNATURE_AND_STAMP</code>
            <value>مهر و امضا</value>
            <category>
              <name>IDENTIFICATION_DOCS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800220</id>
              <version>12</version>
            </category>
            <id>18288800221</id>
            <version>1</version>
          </type>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18482012397</id>
          <signature class=""dynamic-proxy"">
            <interface>java.sql.Blob</interface>
            <interface>org.hibernate.engine.jdbc.WrappedBlob</interface>
            <interface>java.io.Serializable</interface>
            <handler class=""org.hibernate.engine.jdbc.SerializableBlobProxy""/>
          </signature>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../com.fanap.service.customer.serviceobjects.SharedSignature/type""/>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
      </signatures>
      <jobs>
        <com.fanap.service.customer.serviceobjects.SharedJob>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>KARMAND</code>
            <value>کارمند</value>
            <category>
              <name>JOB_TYPE</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800371</id>
              <version>234</version>
            </category>
            <id>18288800373</id>
            <version>5</version>
          </type>
          <jobId>18416900872</jobId>
        </com.fanap.service.customer.serviceobjects.SharedJob>
      </jobs>
      <commerceCard>
        <cardNumber>1234567891234567</cardNumber>
        <registerLocation>تهران</registerLocation>
        <expiryDate>1401/08/26</expiryDate>
      </commerceCard>
      <person>
        <id>18416900870</id>
        <firstName>elhaaam</firstName>
        <lastName>بندخااداا</lastName>
        <fatherName>يحسم</fatherName>
        <birthDate>1371/12/08</birthDate>
        <birthCertificateNumber>0</birthCertificateNumber>
        <birthCertificateSerialNumber>د22654822</birthCertificateSerialNumber>
        <serialType class=""com.fanap.domain.shared.ConstantCategoryElement"">
          <code>SERIAL_TYPE_PRIMARY</code>
          <value>اصل</value>
          <category>
            <name>SERIAL_TYPE</name>
            <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.categorizedFields</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </categorizedFields>
            <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.possibleValues</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </possibleValues>
            <id>18288838342</id>
            <version>2</version>
          </category>
          <id>18288838343</id>
          <version>1</version>
        </serialType>
      </person>
      <real>true</real>
      <rtitle>lehal ndhkodhba$aprvaz$jordan$null$Tehran</rtitle>
      <sex>زن</sex>
      <relatedCustomers/>
      <firstName>elhaaam</firstName>
      <lastName>بندخااداا</lastName>
      <nationalCode>0011501111</nationalCode>
      <contactNumber>09350533974</contactNumber>
      <mobileNumber>09129505165</mobileNumber>
      <homeAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18424845078</id>
          <address>محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1</address>
          <phoneNumber>2533367082</phoneNumber>
          <cellphoneNo>09127186505</cellphoneNo>
          <email>elhamkhodabandelu@gmail.com</email>
          <postalCode>1915718181</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/city""/>
          <mainStreet>وليعصر</mainStreet>
          <alley>کوچه</alley>
          <plaque>38</plaque>
          <floor>3</floor>
          <unit>1</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </homeAddresses>
      <workAddresses/>
      <birthLocation>تهران</birthLocation>
      <birthLocationCode>10000</birthLocationCode>
      <isInstitution>false</isInstitution>
      <shahabServiceCode></shahabServiceCode>
      <liveStatus>true</liveStatus>
      <notRegistered>false</notRegistered>
      <levelTitle>مقدار پیش فرض سیستمی</levelTitle>
      <levelStatus>فعال</levelStatus>
      <levelCustomerType>حقیقی و حقوقی</levelCustomerType>
      <nationalCodeSerialNumber></nationalCodeSerialNumber>
      <checkActivityStatus>false</checkActivityStatus>
      <specialReal>false</specialReal>
      <isSpecial>false</isSpecial>
    </com.fanap.service.customer.serviceobjects.SharedCustomer>
    <com.fanap.service.customer.serviceobjects.SharedCustomer>
      <id>18416908832</id>
      <customerNumber>10019</customerNumber>
      <title>مسي مهورنششاهندس</title>
      <fatherNameOrCompanyType>بيمه</fatherNameOrCompanyType>
      <certificateNumberOrRegisterationNumber>330805</certificateNumberOrRegisterationNumber>
      <certificateSerialOrRegisterationSerial>10103679754</certificateSerialOrRegisterationSerial>
      <registerLocation>بندر ماهشهر</registerLocation>
      <registerLocationCode>66001</registerLocationCode>
      <birthDateOrRegisterDate>1387/05/21</birthDateOrRegisterDate>
      <nationality>ایران</nationality>
      <nationalityCode>IRN</nationalityCode>
      <nationalityId>18288838770</nationalityId>
      <addresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18416908830</id>
          <address>آدرس - تهران - تهران - جردن - شهيد بختياري -   پلاک 333</address>
          <phoneNumber>02157149</phoneNumber>
          <cellphoneNo>09197020075</cellphoneNo>
          <email>fnaiemii@gmail.com</email>
          <postalCode>1651849673</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>LEGAL_ADDRESS</code>
            <value>آدرس</value>
            <category>
              <name>LEGAL_ADDRESS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288836361</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288836361</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288836361</id>
              <version>2</version>
            </category>
            <id>18288836363</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country>
              <isoCode>IRN</isoCode>
              <nahabCode>105</nahabCode>
              <states class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.Country.states</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </states>
              <code>IRN</code>
              <localName>Iran, Islamic Republic 55of</localName>
              <name>ایران</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <zone>
                <places class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.Zone.places</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </places>
                <code>12345</code>
                <localName>Asia</localName>
                <name>آسيا</name>
                <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </extraInfos>
                <id>18288838769</id>
                <version>90</version>
              </zone>
              <id>18288838770</id>
              <version>48</version>
            </country>
            <code>08</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18288838771</id>
            <version>19</version>
          </state>
          <city>
            <centralBankCode>100</centralBankCode>
            <nahabCode>100</nahabCode>
            <state>
              <cities class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cities>
              <country reference=""../../../state/country""/>
              <code>02</code>
              <localName>Azarbaijan,East</localName>
              <name>آذربايجان شرقي</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <id>18424805419</id>
              <version>12</version>
            </state>
            <code>10000</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838772</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <zone reference=""../../state/country/zone""/>
            <id>18288838772</id>
            <version>3</version>
            <manualId>100</manualId>
          </city>
          <mainStreet>جردن</mainStreet>
          <alley>شهيد بختياري</alley>
          <plaque>333</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18678115546</id>
          <address>محل کارخانه - زنجان - زنجان - اينجا - اونجا -   پلاک 123</address>
          <phoneNumber>2245541</phoneNumber>
          <postalCode>2222222222</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>LEGAL_FACTORY_ADDRESS</code>
            <value>محل کارخانه</value>
            <category reference=""../../../com.fanap.service.customer.serviceobjects.SharedAddress/type/category""/>
            <id>18288836362</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18424840093</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country reference=""../../../com.fanap.service.customer.serviceobjects.SharedAddress/state/country""/>
            <code>12</code>
            <localName>Zanjan</localName>
            <name>زنجان</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18424840093</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18424840093</id>
            <version>3</version>
          </state>
          <city>
            <centralBankCode>464</centralBankCode>
            <nahabCode>464</nahabCode>
            <state reference=""../../state""/>
            <code>10000</code>
            <localName>Zanjan</localName>
            <name>زنجان</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18424842805</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18424842805</id>
            <version>2</version>
          </city>
          <mainStreet>اينجا</mainStreet>
          <alley>اونجا</alley>
          <plaque>123</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </addresses>
      <signatures>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18449446500</id>
          <signature class=""dynamic-proxy"">
            <interface>java.sql.Blob</interface>
            <interface>org.hibernate.engine.jdbc.WrappedBlob</interface>
            <interface>java.io.Serializable</interface>
            <handler class=""org.hibernate.engine.jdbc.SerializableBlobProxy""/>
          </signature>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>SIGNATURE_AND_STAMP</code>
            <value>مهر و امضا</value>
            <category>
              <name>IDENTIFICATION_DOCS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800220</id>
              <version>12</version>
            </category>
            <id>18288800221</id>
            <version>1</version>
          </type>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
      </signatures>
      <real>false</real>
      <rtitle>rianran$;$iran - tehran$330805$Mahshahr</rtitle>
      <relatedCustomers/>
      <lastName>31000000</lastName>
      <nationalCode>405386</nationalCode>
      <institution>بيمه</institution>
      <contactNumber>09122792589</contactNumber>
      <advertisementNumber>31644</advertisementNumber>
      <advertisementDate>1398/09/05</advertisementDate>
      <officialPaperDate>1396/05/19</officialPaperDate>
      <officialPaperNumber>13980521</officialPaperNumber>
      <enable>true</enable>
      <mobileNumber>09128695120</mobileNumber>
      <homeAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18416908830</id>
          <address>آدرس - تهران - تهران - جردن - شهيد بختياري -   پلاک 333</address>
          <phoneNumber>02157149</phoneNumber>
          <cellphoneNo>09197020075</cellphoneNo>
          <email>fnaiemii@gmail.com</email>
          <postalCode>1651849673</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/city""/>
          <mainStreet>جردن</mainStreet>
          <alley>شهيد بختياري</alley>
          <plaque>333</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18678115546</id>
          <address>محل کارخانه - زنجان - زنجان - اينجا - اونجا -   پلاک 123</address>
          <phoneNumber>2245541</phoneNumber>
          <postalCode>2222222222</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/city""/>
          <mainStreet>اينجا</mainStreet>
          <alley>اونجا</alley>
          <plaque>123</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </homeAddresses>
      <workAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18416908830</id>
          <address>آدرس - تهران - تهران - جردن - شهيد بختياري -   پلاک 333</address>
          <phoneNumber>02157149</phoneNumber>
          <cellphoneNo>09197020075</cellphoneNo>
          <email>fnaiemii@gmail.com</email>
          <postalCode>1651849673</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/city""/>
          <mainStreet>جردن</mainStreet>
          <alley>شهيد بختياري</alley>
          <plaque>333</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18678115546</id>
          <address>محل کارخانه - زنجان - زنجان - اينجا - اونجا -   پلاک 123</address>
          <phoneNumber>2245541</phoneNumber>
          <postalCode>2222222222</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/city""/>
          <mainStreet>اينجا</mainStreet>
          <alley>اونجا</alley>
          <plaque>123</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </workAddresses>
      <practitionerCount>1</practitionerCount>
      <shahabServiceCode>1000001110678383</shahabServiceCode>
      <liveStatus>false</liveStatus>
      <notRegistered>false</notRegistered>
      <levelTitle></levelTitle>
      <levelStatus></levelStatus>
      <levelCustomerType></levelCustomerType>
      <checkActivityStatus>true</checkActivityStatus>
      <registerUnitName>اتاق بازرگاني</registerUnitName>
      <specialReal>false</specialReal>
      <isSpecial>false</isSpecial>
    </com.fanap.service.customer.serviceobjects.SharedCustomer>
    <com.fanap.service.customer.serviceobjects.SharedCustomer>
      <id>18432841976</id>
      <customerNumber>10036</customerNumber>
      <title>سميرا ريشخييپو</title>
      <fatherNameOrCompanyType>املغ</fatherNameOrCompanyType>
      <certificateNumberOrRegisterationNumber>0015150241</certificateNumberOrRegisterationNumber>
      <certificateSerialOrRegisterationSerial>ا11111111</certificateSerialOrRegisterationSerial>
      <registerLocation>تهران</registerLocation>
      <registerLocationCode>10000</registerLocationCode>
      <birthDateOrRegisterDate>1371/04/14</birthDateOrRegisterDate>
      <nationality>ایران</nationality>
      <nationalityCode>IRN</nationalityCode>
      <nationalityId>18288838770</nationalityId>
      <addresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18432841973</id>
          <address>محل سکونت - تهران - اهواز - ناهيد شرقي - sdcs -   پلاک 33 -   طبقه 5 -   واحد 33</address>
          <phoneNumber>22222222</phoneNumber>
          <cellphoneNo>09307301371</cellphoneNo>
          <fax>4544454</fax>
          <postalCode>1234567890</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>REAL_ADDRESS_HOME</code>
            <value>محل سکونت</value>
            <category>
              <name>REAL_ADDRESS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288837456</id>
              <version>2</version>
            </category>
            <id>18288837458</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country>
              <isoCode>IRN</isoCode>
              <nahabCode>105</nahabCode>
              <states class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.Country.states</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </states>
              <code>IRN</code>
              <localName>Iran, Islamic Republic 55of</localName>
              <name>ایران</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <zone>
                <places class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.Zone.places</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </places>
                <code>12345</code>
                <localName>Asia</localName>
                <name>آسيا</name>
                <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </extraInfos>
                <id>18288838769</id>
                <version>90</version>
              </zone>
              <id>18288838770</id>
              <version>48</version>
            </country>
            <code>08</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18288838771</id>
            <version>19</version>
          </state>
          <city>
            <centralBankCode>787</centralBankCode>
            <nahabCode>8678768768</nahabCode>
            <state>
              <cities class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
                <key class=""long"">18481892578</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cities>
              <country reference=""../../../state/country""/>
              <code>13</code>
              <localName>Khoozestan</localName>
              <name>خوزستان</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18481892578</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <id>18481892578</id>
              <version>3</version>
            </state>
            <code>76876</code>
            <localName>AHWAZ</localName>
            <name>اهواز</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18618123457</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <zone reference=""../../state/country/zone""/>
            <id>18618123457</id>
            <version>2</version>
          </city>
          <mainStreet>ناهيد شرقي</mainStreet>
          <alley>sdcs</alley>
          <plaque>33</plaque>
          <floor>5</floor>
          <unit>33</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18684998758</id>
          <address>محل کار - خراسان رضوي - فسا - ناهيد شرقي - کوچه -   پلاک 33 -   طبقه 5 -   واحد 16</address>
          <phoneNumber>44254541</phoneNumber>
          <fax>4544454</fax>
          <postalCode>1111111111</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>REAL_ADDRESS_WORK</code>
            <value>محل کار</value>
            <category reference=""../../../com.fanap.service.customer.serviceobjects.SharedAddress/type/category""/>
            <id>18288837457</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18441379159</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country reference=""../../../com.fanap.service.customer.serviceobjects.SharedAddress/state/country""/>
            <code>11</code>
            <localName>Khorasan,Razavi</localName>
            <name>خراسان رضوي</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18441379159</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18441379159</id>
            <version>2</version>
          </state>
          <city>
            <centralBankCode>987</centralBankCode>
            <nahabCode>123456789</nahabCode>
            <state>
              <cities class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
                <key class=""long"">18449513063</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cities>
              <country>
                <isoCode>AZE</isoCode>
                <nahabCode>15</nahabCode>
                <states class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.Country.states</role>
                  <key class=""long"">18449513028</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </states>
                <code>163</code>
                <localName>Azerbaijan</localName>
                <name>اصلاح شده</name>
                <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                  <key class=""long"">18449513028</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </extraInfos>
                <id>18449513028</id>
                <version>3</version>
              </country>
              <code>45365</code>
              <localName>5</localName>
              <name>بفغق</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18449513063</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <id>18449513063</id>
              <version>4</version>
            </state>
            <code>789</code>
            <localName>fasa</localName>
            <name>فسا</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18494558333</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18494558333</id>
            <version>3</version>
          </city>
          <mainStreet>ناهيد شرقي</mainStreet>
          <alley>کوچه</alley>
          <plaque>33</plaque>
          <floor>5</floor>
          <unit>16</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </addresses>
      <signatures>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18432842937</id>
          <signature class=""dynamic-proxy"">
            <interface>java.sql.Blob</interface>
            <interface>org.hibernate.engine.jdbc.WrappedBlob</interface>
            <interface>java.io.Serializable</interface>
            <handler class=""org.hibernate.engine.jdbc.SerializableBlobProxy""/>
          </signature>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>SIGNATURE_AND_STAMP</code>
            <value>مهر و امضا</value>
            <category>
              <name>IDENTIFICATION_DOCS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800220</id>
              <version>12</version>
            </category>
            <id>18288800221</id>
            <version>1</version>
          </type>
          <description>empty</description>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
      </signatures>
      <jobs>
        <com.fanap.service.customer.serviceobjects.SharedJob>
          <description>empty</description>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>KARMAND</code>
            <value>کارمند</value>
            <category>
              <name>JOB_TYPE</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800371</id>
              <version>234</version>
            </category>
            <id>18288800373</id>
            <version>5</version>
          </type>
          <jobId>18432841977</jobId>
        </com.fanap.service.customer.serviceobjects.SharedJob>
      </jobs>
      <person>
        <id>18432841975</id>
        <firstName>سميرا</firstName>
        <lastName>ريشخييپو</lastName>
        <fatherName>املغ</fatherName>
        <registerZoneNumber>22</registerZoneNumber>
        <birthDate>1371/04/14</birthDate>
        <birthCertificateNumber>0015150241</birthCertificateNumber>
        <birthCertificateSerialNumber>ا11111111</birthCertificateSerialNumber>
        <serialType class=""com.fanap.domain.shared.ConstantCategoryElement"">
          <code>SERIAL_TYPE_PRIMARY</code>
          <value>اصل</value>
          <category>
            <name>SERIAL_TYPE</name>
            <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.categorizedFields</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </categorizedFields>
            <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.possibleValues</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </possibleValues>
            <id>18288838342</id>
            <version>2</version>
          </category>
          <id>18288838343</id>
          <version>1</version>
        </serialType>
      </person>
      <real>true</real>
      <rtitle>asmiaa hseihhi$gfg$jordan-nahid-sharghi-pelake-33$null$Tehran</rtitle>
      <sex>زن</sex>
      <relatedCustomers/>
      <firstName>سميرا</firstName>
      <lastName>ريشخييپو</lastName>
      <nationalCode>0014726645</nationalCode>
      <contactNumber>09307301371</contactNumber>
      <mobileNumber>09126583695</mobileNumber>
      <homeAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18432841973</id>
          <address>محل سکونت - تهران - اهواز - ناهيد شرقي - sdcs -   پلاک 33 -   طبقه 5 -   واحد 33</address>
          <phoneNumber>22222222</phoneNumber>
          <cellphoneNo>09307301371</cellphoneNo>
          <fax>4544454</fax>
          <postalCode>1234567890</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/city""/>
          <mainStreet>ناهيد شرقي</mainStreet>
          <alley>sdcs</alley>
          <plaque>33</plaque>
          <floor>5</floor>
          <unit>33</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </homeAddresses>
      <workAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18684998758</id>
          <address>محل کار - خراسان رضوي - فسا - ناهيد شرقي - کوچه -   پلاک 33 -   طبقه 5 -   واحد 16</address>
          <phoneNumber>44254541</phoneNumber>
          <fax>4544454</fax>
          <postalCode>1111111111</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress[2]/city""/>
          <mainStreet>ناهيد شرقي</mainStreet>
          <alley>کوچه</alley>
          <plaque>33</plaque>
          <floor>5</floor>
          <unit>16</unit>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </workAddresses>
      <birthLocation>تهران</birthLocation>
      <birthLocationCode>10000</birthLocationCode>
      <isInstitution>false</isInstitution>
      <shahabServiceCode>1000002593440145</shahabServiceCode>
      <liveStatus>true</liveStatus>
      <notRegistered>false</notRegistered>
      <levelTitle>مقدار پیش فرض سیستمی</levelTitle>
      <levelStatus>فعال</levelStatus>
      <levelCustomerType>حقیقی و حقوقی</levelCustomerType>
      <nationalCodeSerialNumber></nationalCodeSerialNumber>
      <checkActivityStatus>false</checkActivityStatus>
      <specialReal>false</specialReal>
      <isSpecial>false</isSpecial>
    </com.fanap.service.customer.serviceobjects.SharedCustomer>
    <com.fanap.service.customer.serviceobjects.SharedCustomer>
      <id>18432964776</id>
      <customerNumber>10046</customerNumber>
      <title>فيض اله ظنريظ</title>
      <fatherNameOrCompanyType> رلگ</fatherNameOrCompanyType>
      <certificateNumberOrRegisterationNumber>1243</certificateNumberOrRegisterationNumber>
      <certificateSerialOrRegisterationSerial>ا25897987</certificateSerialOrRegisterationSerial>
      <registerLocation>تبريز</registerLocation>
      <registerLocationCode>45000</registerLocationCode>
      <birthDateOrRegisterDate>1397/09/22</birthDateOrRegisterDate>
      <nationality>افغان</nationality>
      <nationalityCode>102</nationalityCode>
      <nationalityId>18424805830</nationalityId>
      <registerCountryName>ایران</registerCountryName>
      <registerCountryId>18288838770</registerCountryId>
      <registerCountryCode>IRN</registerCountryCode>
      <addresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18432964772</id>
          <address>محل کار - تهران - تهران - سه راه نيروگاه - شهيد بختياري -   پلاک 20</address>
          <phoneNumber>02154120</phoneNumber>
          <cellphoneNo>09125401296</cellphoneNo>
          <email>fNazari@mail.com</email>
          <postalCode>3169854513</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>REAL_ADDRESS_WORK</code>
            <value>محل کار</value>
            <category>
              <name>REAL_ADDRESS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288837456</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288837456</id>
              <version>2</version>
            </category>
            <id>18288837457</id>
            <version>1</version>
          </type>
          <state>
            <cities class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </cities>
            <country>
              <isoCode>IRN</isoCode>
              <nahabCode>105</nahabCode>
              <states class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.Country.states</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </states>
              <code>IRN</code>
              <localName>Iran, Islamic Republic 55of</localName>
              <name>ایران</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.Country"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18288838770</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <zone>
                <places class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.Zone.places</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </places>
                <code>12345</code>
                <localName>Asia</localName>
                <name>آسيا</name>
                <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                  <isTempSession>false</isTempSession>
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.management.geographicalInfo.Zone"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                  <key class=""long"">18288838769</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </extraInfos>
                <id>18288838769</id>
                <version>90</version>
              </zone>
              <id>18288838770</id>
              <version>48</version>
            </country>
            <code>08</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838771</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <id>18288838771</id>
            <version>19</version>
          </state>
          <city>
            <centralBankCode>100</centralBankCode>
            <nahabCode>100</nahabCode>
            <state>
              <cities class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.State.cities</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cities>
              <country reference=""../../../state/country""/>
              <code>02</code>
              <localName>Azarbaijan,East</localName>
              <name>آذربايجان شرقي</name>
              <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.management.geographicalInfo.State"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
                <key class=""long"">18424805419</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </extraInfos>
              <id>18424805419</id>
              <version>12</version>
            </state>
            <code>10000</code>
            <localName>Tehran</localName>
            <name>تهران</name>
            <extraInfos class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.management.geographicalInfo.City"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.management.geographicalInfo.GeographicalPlace.extraInfos</role>
              <key class=""long"">18288838772</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </extraInfos>
            <zone reference=""../../state/country/zone""/>
            <id>18288838772</id>
            <version>3</version>
            <manualId>100</manualId>
          </city>
          <mainStreet>سه راه نيروگاه</mainStreet>
          <alley>شهيد بختياري</alley>
          <plaque>20</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </addresses>
      <signatures>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18432964773</id>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>REFUGE_BOOK</code>
            <value>دفترچه پناهندگی</value>
            <category>
              <name>FOREIGN_CUSTOMER_IDENTIFICATION_INFO</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288799861</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288799861</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288799861</id>
              <version>19</version>
            </category>
            <id>18288799864</id>
            <version>1</version>
          </type>
          <toDate>1398/10/10</toDate>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
        <com.fanap.service.customer.serviceobjects.SharedSignature>
          <id>18494046771</id>
          <signature class=""dynamic-proxy"">
            <interface>java.sql.Blob</interface>
            <interface>org.hibernate.engine.jdbc.WrappedBlob</interface>
            <interface>java.io.Serializable</interface>
            <handler class=""org.hibernate.engine.jdbc.SerializableBlobProxy""/>
          </signature>
          <active>false</active>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"">
            <code>SIGNATURE_AND_STAMP</code>
            <value>مهر و امضا</value>
            <category>
              <name>IDENTIFICATION_DOCS_TYPES</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800220</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800220</id>
              <version>12</version>
            </category>
            <id>18288800221</id>
            <version>1</version>
          </type>
        </com.fanap.service.customer.serviceobjects.SharedSignature>
      </signatures>
      <jobs>
        <com.fanap.service.customer.serviceobjects.SharedJob>
          <type>
            <value>توليدي</value>
            <category>
              <name>JOB_TYPE</name>
              <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.categorizedFields</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </categorizedFields>
              <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
                <isTempSession>false</isTempSession>
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.shared.Category.possibleValues</role>
                <key class=""long"">18288800371</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </possibleValues>
              <id>18288800371</id>
              <version>234</version>
            </category>
            <id>18288800377</id>
            <version>1</version>
          </type>
          <jobId>18432964777</jobId>
        </com.fanap.service.customer.serviceobjects.SharedJob>
      </jobs>
      <commerceCard>
        <cardNumber>89798</cardNumber>
        <registerLocation>آمستردام</registerLocation>
        <expiryDate>1398/03/29</expiryDate>
      </commerceCard>
      <person>
        <id>18432964775</id>
        <firstName>فيض اله</firstName>
        <lastName>ظنريظ</lastName>
        <fatherName> رلگ</fatherName>
        <birthDate>1397/09/22</birthDate>
        <birthCertificateNumber>1243</birthCertificateNumber>
        <birthCertificateSerialNumber>ا25897987</birthCertificateSerialNumber>
        <serialType class=""com.fanap.domain.shared.ConstantCategoryElement"">
          <code>SERIAL_TYPE_PRIMARY</code>
          <value>اصل</value>
          <category>
            <name>SERIAL_TYPE</name>
            <categorizedFields class=""org.hibernate.collection.internal.PersistentSet"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.categorizedFields</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </categorizedFields>
            <possibleValues class=""org.hibernate.collection.internal.PersistentList"">
              <isTempSession>false</isTempSession>
              <initialized>false</initialized>
              <owner class=""com.fanap.domain.shared.Category"" reference=""../..""/>
              <cachedSize>-1</cachedSize>
              <role>com.fanap.domain.shared.Category.possibleValues</role>
              <key class=""long"">18288838342</key>
              <dirty>false</dirty>
              <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
            </possibleValues>
            <id>18288838342</id>
            <version>2</version>
          </category>
          <id>18288838343</id>
          <version>1</version>
        </serialType>
      </person>
      <real>true</real>
      <surname>سرهنگ</surname>
      <rtitle>- -$-$-$null$tabriz</rtitle>
      <sex>مرد</sex>
      <relatedCustomers/>
      <firstName>فيض اله</firstName>
      <lastName>ظنريظ</lastName>
      <nationalCode>721484221</nationalCode>
      <contactNumber>02155544887</contactNumber>
      <economicalCode>85271963</economicalCode>
      <mobileNumber>09125401296</mobileNumber>
      <homeAddresses/>
      <workAddresses>
        <com.fanap.service.customer.serviceobjects.SharedAddress>
          <id>18432964772</id>
          <address>محل کار - تهران - تهران - سه راه نيروگاه - شهيد بختياري -   پلاک 20</address>
          <phoneNumber>02154120</phoneNumber>
          <cellphoneNo>09125401296</cellphoneNo>
          <email>fNazari@mail.com</email>
          <postalCode>3169854513</postalCode>
          <type class=""com.fanap.domain.shared.ConstantCategoryElement"" reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/type""/>
          <state reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/state""/>
          <city reference=""../../../addresses/com.fanap.service.customer.serviceobjects.SharedAddress/city""/>
          <mainStreet>سه راه نيروگاه</mainStreet>
          <alley>شهيد بختياري</alley>
          <plaque>20</plaque>
        </com.fanap.service.customer.serviceobjects.SharedAddress>
      </workAddresses>
      <birthLocation>تهران</birthLocation>
      <birthLocationCode>10000</birthLocationCode>
      <isInstitution>false</isInstitution>
      <shahabServiceCode>3000000721484220</shahabServiceCode>
      <liveStatus>true</liveStatus>
      <growthOrder>true</growthOrder>
      <notRegistered>false</notRegistered>
      <levelTitle>مقدار پیش فرض سیستمی</levelTitle>
      <levelStatus>فعال</levelStatus>
      <levelCustomerType>حقیقی و حقوقی</levelCustomerType>
      <nationalCodeSerialNumber>3G46989456</nationalCodeSerialNumber>
      <checkActivityStatus>false</checkActivityStatus>
      <specialReal>false</specialReal>
      <isSpecial>false</isSpecial>
    </com.fanap.service.customer.serviceobjects.SharedCustomer>
  </sharedCustomers>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>21667</responseTimeMillis>
  <requestDateTime>1399/10/17-12:19.51.791</requestDateTime>
  <responseDateTime>1399/10/17-12:20.13.458</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message03>
 ";
            await InquiryMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("AccountStatus : 03", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestedIban : IR530220170001010000464001", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ReferenceNumber : 13920112000000000001", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("PaymentCode : 0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_Unsuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""IBAN"": ""IR530220170001010000464001"",
                                                                        ""PaymentCode"": ""0"",
                                                                        ""ReferenceNumber"": ""13920112000000000001"",
                                                                        ""ApplicantBicCode"": ""BKBPIRTHXXX""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await InquiryMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
<com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message03>
  <depositNumber></depositNumber>
  <accountStatus>08</accountStatus>
  <paymentCode>0</paymentCode>
  <paymentCodeValid>0</paymentCodeValid>
  <depositTitle></depositTitle>
  <sharedCustomers/>
  <rsCode>-1</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>سپرده ای با شبای IR390570000112010000002007 وجود ندارد.</errorMessage>
  <responseTimeMillis>3151</responseTimeMillis>
  <requestDateTime>1399/10/14-16:56.11.553</requestDateTime>
  <responseDateTime>1399/10/14-16:56.14.704</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message03>";

            await InquiryMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("AccountStatus : 08", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestedIban : IR530220170001010000464001", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ReferenceNumber : 13920112000000000001", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("PaymentCode : 0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
