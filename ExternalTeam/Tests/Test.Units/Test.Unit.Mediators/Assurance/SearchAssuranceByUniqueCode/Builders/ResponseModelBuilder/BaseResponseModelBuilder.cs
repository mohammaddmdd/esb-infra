using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
namespace Test.Unit.Mediators.Assurance.SearchAssuranceByUniqueCode.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static string StringValidModel { get; }
        public static string StringFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            StringValidModel = BuildStringSuccessfulModel();
            StringFailedModel = BuildStringUnSuccessfulModel();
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
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, StringFailedModel)
                };

                return theoryData;
            }
        }
        private static string BuildStringSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s='http://schemas.xmlsoap.org/soap/envelope/'> <s:Body> <CIIWSPolicyUniqeCodeResponse xmlns='http://tempuri.org/'> <CIIWSPolicyUniqeCodeResult xmlns:a='http://schemas.datacontract.org/2004/07/' xmlns:i='http://www.w3.org/2001/XMLSchema-instance'> <a:Error xmlns:b='http://schemas.microsoft.com/2003/10/Serialization/Arrays'/> <a:Policy> <a:Policy> <a:CarGrpCod>2</a:CarGrpCod> <a:CmpCod>18</a:CmpCod> <a:CmpNam>بیمه کوثر</a:CmpNam> <a:CntryCod>1</a:CntryCod> <a:DisFnYrNum/><a:DisFnYrPrcnt>-15</a:DisFnYrPrcnt> <a:DisLfYrNum/> <a:DisLfYrPrcnt>-15</a:DisLfYrPrcnt> <a:DisPrsnYrNum>7</a:DisPrsnYrNum><a:DisPrsnYrPrcnt>35</a:DisPrsnYrPrcnt> <a:DiscBdnYrNum/> <a:Edrses> <a:Edrs> <a:CarGrpCod>13</a:CarGrpCod> <a:CntryCod>1</a:CntryCod> <a:DisBdnYrNum>8</a:DisBdnYrNum> <a:DisFnYrNum>8</a:DisFnYrNum> <a:DisFnYrPrcnt>40</a:DisFnYrPrcnt> <a:DisLfYrNum>8</a:DisLfYrNum> <a:DisLfYrPrcnt>40</a:DisLfYrPrcnt> <a:DisPrsnYrNum>8</a:DisPrsnYrNum> <a:DisPrsnYrPrcnt>40</a:DisPrsnYrPrcnt> <a:EdrsCmpDocNo>1/43644/0-0/1400/882_1</a:EdrsCmpDocNo> <a:EdrsTyp>اصلاح در مفاد</a:EdrsTyp> <a:Mtrnum>DC142030D1038505</a:Mtrnum> <a:Plk>116ع51-84</a:Plk> <a:ShsNam>NADG3DV20DH614946</a:ShsNam> <a:UsgCod>13</a:UsgCod> <a:VIN>IRDD921K2GR614946</a:VIN> <a:VehSysCod>31</a:VehSysCod> </a:Edrs> </a:Edrses> <a:FndCst>0.00</a:FndCst> <a:HBgnDte>1400/03/17</a:HBgnDte> <a:HEndDte>1401/03/17</a:HEndDte> <a:HIsuDte>1400/03/17</a:HIsuDte> <a:InsNam>سيدصادق پارچيني</a:InsNam> <a:LastCmpCod>18</a:LastCmpCod> <a:LastCmpDocNo>1399/1010/410/5293/64</a:LastCmpDocNo> <a:Losses> <a:Los> <a:HAncDte>1399/09/26</a:HAncDte> <a:HPayDte>1399/09/26</a:HPayDte> <a:LosCmpDocNo>7225529</a:LosCmpDocNo> <a:LosTyp>مالی</a:LosTyp> <a:PayAmnt>21000000.000000</a:PayAmnt> </a:Los> </a:Losses> <a:MtrNum>147H0076144</a:MtrNum> <a:NtnlId>1450699081</a:NtnlId> <a:PlcyUnqCod>10368369608</a:PlcyUnqCod> <a:Plk>398ن17 99</a:Plk> <a:PrdDte>1393</a:PrdDte> <a:PrntCmpDocNo>1400/1010/410/5293/52</a:PrntCmpDocNo> <a:ShsNum>NAACJ1JC2EF166268</a:ShsNum> <a:TypPlcy>بيمه ثالث و حوادث</a:TypPlcy> <a:UsgCod>8</a:UsgCod> <a:UsgNam>شخصي(سواري)</a:UsgNam> <a:VIN>IRFC931V1TC166268</a:VIN> <a:VehNam>سمند اي اف 7</a:VehNam><a:VehSysCod>5</a:VehSysCod></a:Policy></a:Policy></CIIWSPolicyUniqeCodeResult> </CIIWSPolicyUniqeCodeResponse></s:Body></s:Envelope>";
        }
        private static string BuildStringUnSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s='http://schemas.xmlsoap.org/soap/envelope/'>
                   <s:Body>
                      <CIIWSPolicyUniqeCodeResponse xmlns='http://tempuri.org/'>
                         <CIIWSPolicyUniqeCodeResult xmlns:a='http://schemas.datacontract.org/2004/07/' xmlns:i='http://www.w3.org/2001/XMLSchema-instance'>
                            <a:Error xmlns:b='http://schemas.microsoft.com/2003/10/Serialization/Arrays'>
                               <b:KeyValueOfstringstring>
                                  <b:Key>700</b:Key>
                                  <b:Value></b:Value>
                               </b:KeyValueOfstringstring>
                            </a:Error>
                            <a:Policy/>
                         </CIIWSPolicyUniqeCodeResult>
                      </CIIWSPolicyUniqeCodeResponse>
                   </s:Body>
                </s:Envelope>";
        }
    }
}