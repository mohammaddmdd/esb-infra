using System.Collections.Generic;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.CBI.GetBankBajeList
{
    public class FlowTest : MediatorInitializer<Mediator.CbiRest.GetBankBajeList.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.CbiRest.GetBankBajeList" };
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetBankBajeListResponse xmlns=""http://tempuri.org/"">
            <GetBankBajeListResult xmlns:a=""http://schemas.datacontract.org/2004/07/BankUnitsService"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">               
                <a:BajeInfo>
                    <a:Address>روستای سمیع آباد</a:Address>
                    <a:BajeCode>2101407/2</a:BajeCode>
                    <a:BajeName>سميع آباد</a:BajeName>
                    <a:CityName>تربت جام</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2743</a:LicenseNumber>
                    <a:OpenDate>1399/09/02</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>پایین جام/زام</a:Region>
                    <a:ShobeNazerCode>2101407</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت جام</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9574138981</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>روستای فهندر</a:Address>
                    <a:BajeCode>2101416/9</a:BajeCode>
                    <a:BajeName>فهندر</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2724</a:LicenseNumber>
                    <a:OpenDate>1399/09/17</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>بایگ/ بایگ</a:Region>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9518153347</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>روستای محمد آباد</a:Address>
                    <a:BajeCode>2101416/10</a:BajeCode>
                    <a:BajeName>محمدآباد</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2728</a:LicenseNumber>
                    <a:OpenDate>1399/09/17</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مرکزی/ استانه</a:Region>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9548145681</a:ZipCode>
                </a:BajeInfo>               
                <a:BajeInfo>
                    <a:Address>روستای شهن آباد</a:Address>
                    <a:BajeCode>2101416/5</a:BajeCode>
                    <a:BajeName>شهن آباد</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2712</a:LicenseNumber>
                    <a:OpenDate>1399/09/16</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مرکزی/ زاوه</a:Region>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9533154841</a:ZipCode>
                </a:BajeInfo>                
                <a:BajeInfo>
                    <a:Address>روستای فدرد</a:Address>
                    <a:BajeCode>2101416/8</a:BajeCode>
                    <a:BajeName>فدرد</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2718</a:LicenseNumber>
                    <a:OpenDate>1399/09/16</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مرکزی/ پایین ولایت</a:Region>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9514977861</a:ZipCode>
                </a:BajeInfo>       
                <a:BajeInfo>
                    <a:Address>روستای سیوکی</a:Address>
                    <a:BajeCode>2101416/11</a:BajeCode>
                    <a:BajeName>سيوكي</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/26</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2894</a:LicenseNumber>
                    <a:OpenDate>1399/09/17</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مرکزی/ پایین ولایت</a:Region>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9534115355</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان امام خمینی(ره)، چهارراه حجت، نبش ضلع شرقی حجت شمالی</a:Address>
                    <a:BajeCode>2101416/1</a:BajeCode>
                    <a:BajeName>مه ولات</a:BajeName>
                    <a:CityName>فیض آباد</a:CityName>
                    <a:FaxNumber>0532-6724007</a:FaxNumber>
                    <a:LastModifyDate>1394/06/29</a:LastModifyDate>
                    <a:LicenseDate>1394/06/24</a:LicenseDate>
                    <a:LicenseNumber>94/167999/403</a:LicenseNumber>
                    <a:OpenDate>1390/04/01</a:OpenDate>
                    <a:PhoneNumber>0532-6724007</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>2101416</a:ShobeNazerCode>
                    <a:ShobeNazerName>تربت حیدریه</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9531719124</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>روستای به آباد</a:Address>
                    <a:BajeCode>2101425/10</a:BajeCode>
                    <a:BajeName>به آباد</a:BajeName>
                    <a:CityName>چناران</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/26</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2889</a:LicenseNumber>
                    <a:OpenDate>1399/09/24</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>گلبهار/گلمکان</a:Region>
                    <a:ShobeNazerCode>2101425</a:ShobeNazerCode>
                    <a:ShobeNazerName>چناران</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9366118914</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>روستاي رادكان</a:Address>
                    <a:BajeCode>2101425/1</a:BajeCode>
                    <a:BajeName>رادكان</a:BajeName>
                    <a:CityName>چناران</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2535</a:LicenseNumber>
                    <a:OpenDate>1399/11/19</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مركزي </a:Region>
                    <a:ShobeNazerCode>2101425</a:ShobeNazerCode>
                    <a:ShobeNazerName>چناران</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9363113156</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>روستاي قياس آباد</a:Address>
                    <a:BajeCode>2101425/2</a:BajeCode>
                    <a:BajeName>قياس آباد</a:BajeName>
                    <a:CityName>چناران</a:CityName>
                    <a:FaxNumber>051-</a:FaxNumber>
                    <a:LastModifyDate>1400/03/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/14</a:LicenseDate>
                    <a:LicenseNumber>1400/21/2536</a:LicenseNumber>
                    <a:OpenDate>1399/11/19</a:OpenDate>
                    <a:PhoneNumber>051-</a:PhoneNumber>
                    <a:Region>مركزي </a:Region>
                    <a:ShobeNazerCode>2101425</a:ShobeNazerCode>
                    <a:ShobeNazerName>چناران</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9363151744</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>ميدان علم‌الهدي، خيابان علم‌الهدي جنوبي&#xD;</a:Address>
                    <a:BajeCode>2216038/1</a:BajeCode>
                    <a:BajeName>تنگستان</a:BajeName>
                    <a:CityName>تنگستان - اهرم</a:CityName>
                    <a:FaxNumber>0770</a:FaxNumber>
                    <a:LastModifyDate>1397/08/19</a:LastModifyDate>
                    <a:LicenseDate>1397/08/15</a:LicenseDate>
                    <a:LicenseNumber>97/3994658/15</a:LicenseNumber>
                    <a:OpenDate>1389/07/26</a:OpenDate>
                    <a:PhoneNumber>07733450275</a:PhoneNumber>
                    <a:Region>مرکزي</a:Region>
                    <a:ShobeNazerCode>2216038</a:ShobeNazerCode>
                    <a:ShobeNazerName>امام خمینی (ره) بوشهر</a:ShobeNazerName>
                    <a:StateName>بوشهر</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7551616981</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خيابان بزرگمهر، نبش خيابان شهيد برادران مظفر، ساختمان بانک توسعه تعاون، پلاک 16</a:Address>
                    <a:BajeCode>2217004/1</a:BajeCode>
                    <a:BajeName>بزرگمهر</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber>02161032184</a:FaxNumber>
                    <a:LastModifyDate>1394/06/29</a:LastModifyDate>
                    <a:LicenseDate>1394/07/01</a:LicenseDate>
                    <a:LicenseNumber>94/177095/404</a:LicenseNumber>
                    <a:OpenDate>1387/10/28</a:OpenDate>
                    <a:PhoneNumber>02161032184</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>2217004</a:ShobeNazerCode>
                    <a:ShobeNazerName>فاطمی تهران</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1416931194</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>ميدان معلم، خيابان پاسداران، پلاک 509</a:Address>
                    <a:BajeCode>2217108/1</a:BajeCode>
                    <a:BajeName>فيروزکوه</a:BajeName>
                    <a:CityName>فیروزکوه</a:CityName>
                    <a:FaxNumber>02144196637</a:FaxNumber>
                    <a:LastModifyDate>1399/01/06</a:LastModifyDate>
                    <a:LicenseDate>1398/12/25</a:LicenseDate>
                    <a:LicenseNumber>1398/22/616</a:LicenseNumber>
                    <a:OpenDate>1387/12/05</a:OpenDate>
                    <a:PhoneNumber>02144196637</a:PhoneNumber>
                    <a:Region>مرکزي</a:Region>
                    <a:ShobeNazerCode>2217108</a:ShobeNazerCode>
                    <a:ShobeNazerName>مرکزی دماوند</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>3981744111</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خيابان بهشت، ساختمان سازمان بهزیستی</a:Address>
                    <a:BajeCode>2217117/1</a:BajeCode>
                    <a:BajeName>سازمان بهزيستي</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber>02166716829</a:FaxNumber>
                    <a:LastModifyDate>1399/05/23</a:LastModifyDate>
                    <a:LicenseDate>1399/04/22</a:LicenseDate>
                    <a:LicenseNumber>1399/22/980</a:LicenseNumber>
                    <a:OpenDate>1391/02/02</a:OpenDate>
                    <a:PhoneNumber>02166716829</a:PhoneNumber>
                    <a:Region>مرکزي</a:Region>
                    <a:ShobeNazerCode>2217117</a:ShobeNazerCode>
                    <a:ShobeNazerName>فردوسی تهران</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1157853114</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>کیلومتر 14 جاده مخصوص کرج، بلوار ایران خودرو، نبش خیابان زامیاد، ساختمان تعاونی خاص ایران خودرو</a:Address>
                    <a:BajeCode>2217153/1</a:BajeCode>
                    <a:BajeName>ايران خودرو</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber>02144922321</a:FaxNumber>
                    <a:LastModifyDate>1394/06/29</a:LastModifyDate>
                    <a:LicenseDate>1394/07/01</a:LicenseDate>
                    <a:LicenseNumber>94/177095/406</a:LicenseNumber>
                    <a:OpenDate>1390/08/01</a:OpenDate>
                    <a:PhoneNumber>02144922321</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>2217153</a:ShobeNazerCode>
                    <a:ShobeNazerName>ایران خودرو</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1389913453</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان امام خمینی (ره)، پلاک 648  </a:Address>
                    <a:BajeCode>2217203/1</a:BajeCode>
                    <a:BajeName>رباط کریم</a:BajeName>
                    <a:CityName>رباط کریم</a:CityName>
                    <a:FaxNumber>021-</a:FaxNumber>
                    <a:LastModifyDate>1399/03/11</a:LastModifyDate>
                    <a:LicenseDate>1399/02/04</a:LicenseDate>
                    <a:LicenseNumber>1399/22/694</a:LicenseNumber>
                    <a:OpenDate>1389/02/18</a:OpenDate>
                    <a:PhoneNumber>021-</a:PhoneNumber>
                    <a:Region>مرکزي</a:Region>
                    <a:ShobeNazerCode>2217203</a:ShobeNazerCode>
                    <a:ShobeNazerName>مرکزی پرند</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>3761813434</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار پاسداران، نرسیده به مصلای نماز جمعه، نمایندگی ایران‌خودرو زیبایی</a:Address>
                    <a:BajeCode>6321426/1</a:BajeCode>
                    <a:BajeName>ایران‌خودرو</a:BajeName>
                    <a:CityName>اهواز</a:CityName>
                    <a:FaxNumber>06135526584</a:FaxNumber>
                    <a:LastModifyDate>1394/10/09</a:LastModifyDate>
                    <a:LicenseDate>1394/10/24</a:LicenseDate>
                    <a:LicenseNumber>94/2669279/612</a:LicenseNumber>
                    <a:OpenDate>1374/10/13</a:OpenDate>
                    <a:PhoneNumber>06135526584</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6321426</a:ShobeNazerCode>
                    <a:ShobeNazerName>فجر</a:ShobeNazerName>
                    <a:StateName>خوزستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>6183654353</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان اسلام، روبروی فروشگاه بسیجیان</a:Address>
                    <a:BajeCode>6322197/1</a:BajeCode>
                    <a:BajeName>فاتح</a:BajeName>
                    <a:CityName>ماه نشان</a:CityName>
                    <a:FaxNumber>02436222560</a:FaxNumber>
                    <a:LastModifyDate>1394/08/19</a:LastModifyDate>
                    <a:LicenseDate>1394/10/24</a:LicenseDate>
                    <a:LicenseNumber>94/2669279/613</a:LicenseNumber>
                    <a:OpenDate>1387/04/30</a:OpenDate>
                    <a:PhoneNumber>02436222933</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6322197</a:ShobeNazerCode>
                    <a:ShobeNazerName>اشراق</a:ShobeNazerName>
                    <a:StateName>زنجان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>4541917993</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان آزادی، نبش آزادی 32، جنب مسجد اصحاب</a:Address>
                    <a:BajeCode>6324129/1</a:BajeCode>
                    <a:BajeName>سراوان(ولایت)</a:BajeName>
                    <a:CityName>سراوان</a:CityName>
                    <a:FaxNumber>05437625004</a:FaxNumber>
                    <a:LastModifyDate>1399/12/11</a:LastModifyDate>
                    <a:LicenseDate>1394/10/24</a:LicenseDate>
                    <a:LicenseNumber>94/2669279/614</a:LicenseNumber>
                    <a:OpenDate>1386/04/01</a:OpenDate>
                    <a:PhoneNumber>05437625004</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6324129</a:ShobeNazerCode>
                    <a:ShobeNazerName>ولایت</a:ShobeNazerName>
                    <a:StateName>سیستان و بلوچستان</a:StateName>
                    <a:Status>2</a:Status>
                    <a:StatusDescription>تعطیل شده</a:StatusDescription>
                    <a:ZipCode>9951716165</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار امام خمینی، روبروی دفتر هواپیمایی چابهاران پرواز</a:Address>
                    <a:BajeCode>6324138/1</a:BajeCode>
                    <a:BajeName>چابهار</a:BajeName>
                    <a:CityName>چابهار</a:CityName>
                    <a:FaxNumber>05435322933</a:FaxNumber>
                    <a:LastModifyDate>1395/08/10</a:LastModifyDate>
                    <a:LicenseDate>1394/10/24</a:LicenseDate>
                    <a:LicenseNumber>94/2669279/596</a:LicenseNumber>
                    <a:OpenDate>1377/06/04</a:OpenDate>
                    <a:PhoneNumber>05435322930</a:PhoneNumber>
                    <a:Region>منطقه آزاد چابهار</a:Region>
                    <a:ShobeNazerCode>6324138</a:ShobeNazerCode>
                    <a:ShobeNazerName>منطقه آزاد چابهار</a:ShobeNazerName>
                    <a:StateName>سیستان و بلوچستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9971715869</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان طالقانی، خیابان میرزا کوچک‌خان، پادگان لشگر‌30 ارتش</a:Address>
                    <a:BajeCode>6520059/1</a:BajeCode>
                    <a:BajeName>پادگان گنبد کاووس</a:BajeName>
                    <a:CityName>گنبدکاووس </a:CityName>
                    <a:FaxNumber>01733553843</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/186</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>01733553843</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6520059</a:ShobeNazerCode>
                    <a:ShobeNazerName>گنبد کاووس</a:ShobeNazerName>
                    <a:StateName>گلستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>4979164493</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>پانزده کیلومتری جاده آزادشهر به شاهرود، پادگان نيروي زميني خاندوز نوده</a:Address>
                    <a:BajeCode>6520068/1</a:BajeCode>
                    <a:BajeName>پادگان نوده</a:BajeName>
                    <a:CityName>آزادشهر</a:CityName>
                    <a:FaxNumber>01735777166</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/187</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>01735777166</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6520068</a:ShobeNazerCode>
                    <a:ShobeNazerName>آزادشهر</a:ShobeNazerName>
                    <a:StateName>گلستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>4961748389</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>کیلومتر شصت جاده شاهرود به آزادشهر، پادگان شهید پژوهنده چهل‌دختر</a:Address>
                    <a:BajeCode>6520095/1</a:BajeCode>
                    <a:BajeName>پادگان پژوهنده چهل‌دختر</a:BajeName>
                    <a:CityName>شاهرود</a:CityName>
                    <a:FaxNumber>02332545422</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/188</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>02332545422</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6520095</a:ShobeNazerCode>
                    <a:ShobeNazerName>شاهرود</a:ShobeNazerName>
                    <a:StateName>سمنان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>3646392609</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان مطهری، پادگان لشگر پنجاه و هشت تكاور شاهرود</a:Address>
                    <a:BajeCode>6520095/2</a:BajeCode>
                    <a:BajeName>پادگان شاهرود</a:BajeName>
                    <a:CityName>شاهرود</a:CityName>
                    <a:FaxNumber>02332343140</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/199</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>02332343140</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6520095</a:ShobeNazerCode>
                    <a:ShobeNazerName>شاهرود</a:ShobeNazerName>
                    <a:StateName>سمنان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>3617669863</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بزرگراه غدیر، شهرک مصطفی خمینی، منازل سازمانی قرارگاه پدافند هوایی شمال ‌شرق کشور، پلاک 1</a:Address>
                    <a:BajeCode>6521025/1</a:BajeCode>
                    <a:BajeName>پدافند هوایی مشهد</a:BajeName>
                    <a:CityName>مشهد</a:CityName>
                    <a:FaxNumber>05133446264</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/189</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05133434092</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6521025</a:ShobeNazerCode>
                    <a:ShobeNazerName>بلوار شریعتی مشهد</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9165965839</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>چهار‌راه استانداري، داخل پادگان لشگر هفتاد و هفت، پلاک 1</a:Address>
                    <a:BajeCode>6521034/1</a:BajeCode>
                    <a:BajeName>دکتر بهشتی مشهد</a:BajeName>
                    <a:CityName>مشهد</a:CityName>
                    <a:FaxNumber>05138440850</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/190</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05138440850</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6521034</a:ShobeNazerCode>
                    <a:ShobeNazerName>بهار‌ مشهد</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9173541811</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>کیلومتر یکصدوسی جاده بجنورد، پایگاه هوایی شهرآباد</a:Address>
                    <a:BajeCode>6521088/1</a:BajeCode>
                    <a:BajeName>پایگاه هوایی شهرآباد</a:BajeName>
                    <a:CityName>بجنورد</a:CityName>
                    <a:FaxNumber>05832463522</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/192</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05832463522</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6521088</a:ShobeNazerCode>
                    <a:ShobeNazerName>بجنورد</a:ShobeNazerName>
                    <a:StateName>خراسان شمالی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9434188686</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار هوانیروز، شهرک هوانیروز، پلاک 1</a:Address>
                    <a:BajeCode>6522027/1</a:BajeCode>
                    <a:BajeName>هوانيروز كرمان</a:BajeName>
                    <a:CityName>کرمان</a:CityName>
                    <a:FaxNumber>03432861350</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/193</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>03432860745</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522027</a:ShobeNazerCode>
                    <a:ShobeNazerName>بلوار هوانیروز کرمان</a:ShobeNazerName>
                    <a:StateName>کرمان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7618146174</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان شهید صیاد شیرازی، سرآسیاب، پادگان آموزشی شهید اشرف گنجویی، پلاک 1</a:Address>
                    <a:BajeCode>6522036/1</a:BajeCode>
                    <a:BajeName>سرآسیاب کرمان</a:BajeName>
                    <a:CityName>کرمان</a:CityName>
                    <a:FaxNumber>03433344118</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/194</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>03433344118</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522036</a:ShobeNazerCode>
                    <a:ShobeNazerName>مطهری ‌کرمان</a:ShobeNazerName>
                    <a:StateName>کرمان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7616186493</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار امام رضا، پایگاه دریایی سیرجان</a:Address>
                    <a:BajeCode>6522054/1</a:BajeCode>
                    <a:BajeName>پایگاه دریایی سیرجان</a:BajeName>
                    <a:CityName>سیرجان</a:CityName>
                    <a:FaxNumber>03442206309</a:FaxNumber>
                    <a:LastModifyDate>1399/10/01</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/181</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>03442206309</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522054</a:ShobeNazerCode>
                    <a:ShobeNazerName>طالقانی سیرجان</a:ShobeNazerName>
                    <a:StateName>کرمان</a:StateName>
                    <a:Status>2</a:Status>
                    <a:StatusDescription>تعطیل شده</a:StatusDescription>
                    <a:ZipCode>7814644653</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>میدان شهدا، خیابان امیر‌معز، پادگان لشگر هشتاد و هشت، پلاک 1</a:Address>
                    <a:BajeCode>6522063/2</a:BajeCode>
                    <a:BajeName>میدان شهداي زاهدان</a:BajeName>
                    <a:CityName>زاهدان</a:CityName>
                    <a:FaxNumber>05433212565</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/195</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05433218292</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522063</a:ShobeNazerCode>
                    <a:ShobeNazerName>زیباشهر زاهدان</a:ShobeNazerName>
                    <a:StateName>سیستان و بلوچستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9816733635</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>میدان امام حسین، پادگان شهید نامجو ایرانشهر</a:Address>
                    <a:BajeCode>6522063/1</a:BajeCode>
                    <a:BajeName>پادگان ایرانشهر</a:BajeName>
                    <a:CityName>ایرانشهر</a:CityName>
                    <a:FaxNumber>05437212076</a:FaxNumber>
                    <a:LastModifyDate>1399/10/01</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/184</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05437212076</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522063</a:ShobeNazerCode>
                    <a:ShobeNazerName>زیباشهر زاهدان</a:ShobeNazerName>
                    <a:StateName>سیستان و بلوچستان</a:StateName>
                    <a:Status>2</a:Status>
                    <a:StatusDescription>تعطیل شده</a:StatusDescription>
                    <a:ZipCode>9917613141</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>میدان لاله، کیلومتر چهل جاده چابهار، پایگاه هوایی، خیابان باهنر، پلاک 1</a:Address>
                    <a:BajeCode>6522072/1</a:BajeCode>
                    <a:BajeName>پایگاه هوایی کنارک</a:BajeName>
                    <a:CityName>کنارک</a:CityName>
                    <a:FaxNumber>05435387402</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/196</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05435387402</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522072</a:ShobeNazerCode>
                    <a:ShobeNazerName>شهید مولایی کنارک</a:ShobeNazerName>
                    <a:StateName>سیستان و بلوچستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9981766699</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار پاسداران، بعد از تقاطع بلوار جهانگیری، شهرک ولیعصر</a:Address>
                    <a:BajeCode>6522081/1</a:BajeCode>
                    <a:BajeName>شهرک ولیعصر بندرعباس</a:BajeName>
                    <a:CityName>بندرعباس </a:CityName>
                    <a:FaxNumber>07633564308</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/197</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>07633422847</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522081</a:ShobeNazerCode>
                    <a:ShobeNazerName>سیدجمال‌الدین اسد‌آبادی</a:ShobeNazerName>
                    <a:StateName>هرمزگان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7918753185</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار امام خمینی، خیابان پایگاه هوایی، پايگاه نهم شكاري، پایگاه هوایی</a:Address>
                    <a:BajeCode>6522099/1</a:BajeCode>
                    <a:BajeName>پایگاه هوایی بندرعباس</a:BajeName>
                    <a:CityName>بندرعباس </a:CityName>
                    <a:FaxNumber>07633701661</a:FaxNumber>
                    <a:LastModifyDate>1394/03/07</a:LastModifyDate>
                    <a:LicenseDate>1394/06/02</a:LicenseDate>
                    <a:LicenseNumber>94/142324/198</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>07633701661</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6522099</a:ShobeNazerCode>
                    <a:ShobeNazerName>گلشهر بندرعباس</a:ShobeNazerName>
                    <a:StateName>هرمزگان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7916341173</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار امام خمینی، ایستگاه پارسا، پلاک 1078</a:Address>
                    <a:BajeCode>6901249/1</a:BajeCode>
                    <a:BajeName>بومهن</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/04/08</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/332</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region/>
                    <a:ShobeNazerCode>6901249</a:ShobeNazerCode>
                    <a:ShobeNazerName>رودهن</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>2</a:Status>
                    <a:StatusDescription>تعطیل شده</a:StatusDescription>
                    <a:ZipCode>3175996468</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>شهرک اکباتان، فاز 2، ميدان شهيد صارمي، مجتمع تجاري مگامال، طبقه همکف، واحد G107</a:Address>
                    <a:BajeCode>6901267/2</a:BajeCode>
                    <a:BajeName>ديجيتال مگامال</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber>02126216016</a:FaxNumber>
                    <a:LastModifyDate>1397/06/17</a:LastModifyDate>
                    <a:LicenseDate>1397/03/19</a:LicenseDate>
                    <a:LicenseNumber>97/3779350/01</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>02126216016</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6901267</a:ShobeNazerCode>
                    <a:ShobeNazerName>میدان ولیعصر(عج)</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1395963337</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address> میدان ونک، ابتدای خیابان ولیعصر، نبش بن بست صیرفی، پلاک 2471</a:Address>
                    <a:BajeCode>6901267/1</a:BajeCode>
                    <a:BajeName>دیجیتال ونک</a:BajeName>
                    <a:CityName>تهران</a:CityName>
                    <a:FaxNumber>021-</a:FaxNumber>
                    <a:LastModifyDate>1398/08/30</a:LastModifyDate>
                    <a:LicenseDate>1398/08/30</a:LicenseDate>
                    <a:LicenseNumber>1398/69/319</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>021-</a:PhoneNumber>
                    <a:Region>مدیریت امور شعب استان تهران</a:Region>
                    <a:ShobeNazerCode>6901267</a:ShobeNazerCode>
                    <a:ShobeNazerName>میدان ولیعصر(عج)</a:ShobeNazerName>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1969943314</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان قاآنی شمالی، نبش پاساژ ولیعصر، پلاک 339</a:Address>
                    <a:BajeCode>6906309/1</a:BajeCode>
                    <a:BajeName>قاآنی</a:BajeName>
                    <a:CityName>شیراز</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1399/12/16</a:LastModifyDate>
                    <a:LicenseDate>1399/12/14</a:LicenseDate>
                    <a:LicenseNumber>1399/69/2466</a:LicenseNumber>
                    <a:OpenDate>1399/11/20</a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>-</a:Region>
                    <a:ShobeNazerCode>6906309</a:ShobeNazerCode>
                    <a:ShobeNazerName>فردوسی</a:ShobeNazerName>
                    <a:StateName>فارس</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>7139813768</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان فردوسی شمالی، خیابان فردوسی 23، پلاک 207</a:Address>
                    <a:BajeCode>6908055/1</a:BajeCode>
                    <a:BajeName>تربت حیدریه</a:BajeName>
                    <a:CityName>تربت حیدریه</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/03/11</a:LastModifyDate>
                    <a:LicenseDate>1400/03/10</a:LicenseDate>
                    <a:LicenseNumber>1400/69/3611</a:LicenseNumber>
                    <a:OpenDate>1400/02/25</a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>-</a:Region>
                    <a:ShobeNazerCode>6908055</a:ShobeNazerCode>
                    <a:ShobeNazerName>امام رضا (ع)</a:ShobeNazerName>
                    <a:StateName>خراسان رضوی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9513683941</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>شهرک خانه، دهکده فردیس</a:Address>
                    <a:BajeCode>6912145/1</a:BajeCode>
                    <a:BajeName>باجه دهکده فردیس</a:BajeName>
                    <a:CityName>فردیس</a:CityName>
                    <a:FaxNumber>02636803683</a:FaxNumber>
                    <a:LastModifyDate>1394/11/24</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/330</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>02636803684</a:PhoneNumber>
                    <a:Region/>
                    <a:ShobeNazerCode>6912145</a:ShobeNazerCode>
                    <a:ShobeNazerName>فردیس</a:ShobeNazerName>
                    <a:StateName>البرز</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>3176643358</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان فردوسی، نبش خیابان جمهوری</a:Address>
                    <a:BajeCode>6913016/1</a:BajeCode>
                    <a:BajeName>فردوسی</a:BajeName>
                    <a:CityName>تبریز</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1399/12/16</a:LastModifyDate>
                    <a:LicenseDate>1399/12/14</a:LicenseDate>
                    <a:LicenseNumber>1399/69/2465</a:LicenseNumber>
                    <a:OpenDate>1399/11/20</a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>-</a:Region>
                    <a:ShobeNazerCode>6913016</a:ShobeNazerCode>
                    <a:ShobeNazerName>تبریز</a:ShobeNazerName>
                    <a:StateName>آذربایجان شرقی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>5133794733</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بلوار معلم</a:Address>
                    <a:BajeCode>6920112/1</a:BajeCode>
                    <a:BajeName>دورود</a:BajeName>
                    <a:CityName>دورود</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/01/17</a:LastModifyDate>
                    <a:LicenseDate>1399/12/28</a:LicenseDate>
                    <a:LicenseNumber>1399/69/2486</a:LicenseNumber>
                    <a:OpenDate>1399/11/26</a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>-</a:Region>
                    <a:ShobeNazerCode>6920112</a:ShobeNazerCode>
                    <a:ShobeNazerName>آیت اله کاشانی</a:ShobeNazerName>
                    <a:StateName>لرستان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>6881889883</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>مهدیه</a:Address>
                    <a:BajeCode>6922134/1</a:BajeCode>
                    <a:BajeName>رقه</a:BajeName>
                    <a:CityName>بشرویه</a:CityName>
                    <a:FaxNumber>05632767515</a:FaxNumber>
                    <a:LastModifyDate>1394/10/17</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/326</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05632767519</a:PhoneNumber>
                    <a:Region>رقه</a:Region>
                    <a:ShobeNazerCode>6922134</a:ShobeNazerCode>
                    <a:ShobeNazerName>بشرویه</a:ShobeNazerName>
                    <a:StateName>خراسان جنوبی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9784113744</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان امام رضا</a:Address>
                    <a:BajeCode>6922179/1</a:BajeCode>
                    <a:BajeName>آیسک</a:BajeName>
                    <a:CityName>سرایان</a:CityName>
                    <a:FaxNumber>05632874255</a:FaxNumber>
                    <a:LastModifyDate>1394/10/17</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/328</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05632872424</a:PhoneNumber>
                    <a:Region>شهر آیسک</a:Region>
                    <a:ShobeNazerCode>6922179</a:ShobeNazerCode>
                    <a:ShobeNazerName>سرایان</a:ShobeNazerName>
                    <a:StateName>خراسان جنوبی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9779117448</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>خیابان امام خمینی</a:Address>
                    <a:BajeCode>6922179/2</a:BajeCode>
                    <a:BajeName>تیغاب</a:BajeName>
                    <a:CityName>سرایان</a:CityName>
                    <a:FaxNumber>05632586344</a:FaxNumber>
                    <a:LastModifyDate>1394/10/17</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/329</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>05632586344</a:PhoneNumber>
                    <a:Region>تیغاب</a:Region>
                    <a:ShobeNazerCode>6922179</a:ShobeNazerCode>
                    <a:ShobeNazerName>سرایان</a:ShobeNazerName>
                    <a:StateName>خراسان جنوبی</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>9765116919</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>بخش مرکزی، دهستان شهدا، شهرک صنعتی جهان آباد، خیابان میبد، بن بست 1</a:Address>
                    <a:BajeCode>6927203/1</a:BajeCode>
                    <a:BajeName>شهرک صنعتی جهان آباد میبد</a:BajeName>
                    <a:CityName>میبد</a:CityName>
                    <a:FaxNumber>035-</a:FaxNumber>
                    <a:LastModifyDate>1400/04/07</a:LastModifyDate>
                    <a:LicenseDate>1400/04/07</a:LicenseDate>
                    <a:LicenseNumber>1400/69/3635</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber>035-</a:PhoneNumber>
                    <a:Region>مدیریت منطقه استان یزد</a:Region>
                    <a:ShobeNazerCode>6927203</a:ShobeNazerCode>
                    <a:ShobeNazerName>میبد</a:ShobeNazerName>
                    <a:StateName>یزد</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>8965136904</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>میدان شهدا، خیابان آیت اله غفاری</a:Address>
                    <a:BajeCode>6928182/1</a:BajeCode>
                    <a:BajeName>سمیرم</a:BajeName>
                    <a:CityName>سمیرم</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/01/17</a:LastModifyDate>
                    <a:LicenseDate>1399/12/28</a:LicenseDate>
                    <a:LicenseNumber>1399/69/2485</a:LicenseNumber>
                    <a:OpenDate>1399/11/20</a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>-</a:Region>
                    <a:ShobeNazerCode>6928182</a:ShobeNazerCode>
                    <a:ShobeNazerName>شهرضا</a:ShobeNazerName>
                    <a:StateName>اصفهان</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>8661959174</a:ZipCode>
                </a:BajeInfo>
                <a:BajeInfo>
                    <a:Address>-</a:Address>
                    <a:BajeCode>6928205/1</a:BajeCode>
                    <a:BajeName>NULL</a:BajeName>
                    <a:CityName>خوانسار</a:CityName>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1398/11/06</a:LastModifyDate>
                    <a:LicenseDate>1394/11/25</a:LicenseDate>
                    <a:LicenseNumber>94/2458142/333</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region/>
                    <a:ShobeNazerCode>6928205</a:ShobeNazerCode>
                    <a:ShobeNazerName>طالقانی</a:ShobeNazerName>
                    <a:StateName>اصفهان</a:StateName>
                    <a:Status>2</a:Status>
                    <a:StatusDescription>تعطیل شده</a:StatusDescription>
                    <a:ZipCode>8791838845</a:ZipCode>
                </a:BajeInfo>
            </GetBankBajeListResult>
        </GetBankBajeListResponse>
    </s:Body>
</s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_UnsuccessResponse()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.CbiRest.GetBankBajeList" };
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <s:Fault>
            <faultcode xmlns:a=""http://schemas.microsoft.com/net/2005/12/windowscommunicationfoundation/dispatcher"">a:InternalServiceFault</faultcode>
            <faultstring xml:lang=""en-US"">Error in deserializing body of request message for operation 'GetBankBajeList'. OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankBajeList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankBajeLis' and namespace 'http://tempuri.org/'</faultstring>
            <detail>
                <ExceptionDetail xmlns=""http://schemas.datacontract.org/2004/07/System.ServiceModel"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                    <HelpLink i:nil=""true""/>
                    <InnerException>
                        <HelpLink i:nil=""true""/>
                        <InnerException i:nil=""true""/>
                        <Message>OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankBajeList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankBajeLis' and namespace 'http://tempuri.org/'</Message>
                        <StackTrace>   at System.ServiceModel.Dispatcher.DataContractSerializerOperationFormatter.DeserializeBody(XmlDictionaryReader reader, MessageVersion version, String action, MessageDescription messageDescription, Object[] parameters, Boolean isRequest)&#xD;
   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeBodyContents(Message message, Object[] parameters, Boolean isRequest)&#xD;
   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeRequest(Message message, Object[] parameters)</StackTrace>
                        <Type>System.Runtime.Serialization.SerializationException</Type>
                    </InnerException>
                    <Message>Error in deserializing body of request message for operation 'GetBankBajeList'. OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankBajeList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankBajeLis' and namespace 'http://tempuri.org/'</Message>
                    <StackTrace>   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeRequest(Message message, Object[] parameters)&#xD;
   at System.ServiceModel.Dispatcher.DispatchOperationRuntime.DeserializeInputs(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.DispatchOperationRuntime.InvokeBegin(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.ImmutableDispatchRuntime.ProcessMessage5(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.ImmutableDispatchRuntime.ProcessMessage11(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.MessageRpc.Process(Boolean isOperationContextSet)</StackTrace>
                    <Type>System.ServiceModel.CommunicationException</Type>
                </ExceptionDetail>
            </detail>
        </s:Fault>
    </s:Body>
</s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
