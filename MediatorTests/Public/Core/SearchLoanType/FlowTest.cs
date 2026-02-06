using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchLoanType
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchLoanType.Mediator>
    {
        [Fact]
        public async Task Mediator_validData_Success()
        {

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchLoanTypeVO>
  <loanTypeVOs>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145669</code>
      <description>لطفا اصلاح نشود *** تسهيلات خريد دين سپهري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>45001</code>
      <description>کپي 45000</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>100</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>964</code>
      <description>فروش اقساطي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>20</code>
      <description>تبديل بدهي بايت اعتبار اسنادي ريفاينانس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1476</code>
      <description>اعتبار در حساب جاري-مصوبه عام ثابت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145660</code>
      <description>امور مشتريان(تعاون) - فروش اقساطي سود دوره تفس قسط اول</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2205</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1713</code>
      <description>تست حد مجاز 3</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1717</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>934</code>
      <description>قرض الحسنه واسط دار(لطفا اصلاح نشود)fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>110999</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1360</code>
      <description>اعتبار در حساب جاري در قالب عقد خريد دين</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103007</code>
      <description>يارانه اي-مرابحه..copy.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1122</code>
      <description>پيش پرداخت-پيش دريافت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>33555</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>980404</code>
      <description>تسهيلات پيش پرداخت دار</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>444</code>
      <description>مشارکتي-سودابرازي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>14667</code>
      <description>جعاله-زيرسيستم چک- امورمشتريان</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9494</code>
      <description>فم-يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>56</code>
      <description>تسهيلات اعطائي مرابحه بابت اعتبار اسنادي داخلي - قسطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>139902280</code>
      <description>***تست اتومات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1470</code>
      <description>اعتبار در حساب جاري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1040</code>
      <description>جعاله - يک شرايط اعطا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>702</code>
      <description>جعاله-چک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8000</code>
      <description>تسهيلات پرداخت درصد نقدي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>912</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>49</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1455</code>
      <description>يارانه به بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1003</code>
      <description>جعاله با درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>211</code>
      <description>جعاله-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8880</code>
      <description>خريد دين سپه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>63</code>
      <description>قرض الحسنه.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>962</code>
      <description>کپي براي درآمد هاm.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9633</code>
      <description>جعاله-sp</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>101</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>704</code>
      <description>سلف-چک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10021</code>
      <description>وجوه اداره شده تسيمي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1601</code>
      <description>تسهيميmsh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1002121</code>
      <description>تسيمي امور مشتريان</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>19</code>
      <description>پلکاني</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5300</code>
      <description>مرابحه کارت اعتباري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>147</code>
      <description>فروش اقساطي مسکن</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>00107</code>
      <description>قرض الحسنه دو بندي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103002</code>
      <description>يارانه مرابحه کارت اعتباري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>202020</code>
      <description>جعاله(تست تخفيف دوره تنفس)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1126</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>0004</code>
      <description>2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>135135</code>
      <description>فم-يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>102</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1515</code>
      <description>پيش پرداخت(تست ماشين حساب)(لطفا اصلاح نشود )nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1479</code>
      <description>اعتبار در حساب جاري-تسهيلات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>100100</code>
      <description>مشارکتي با تعهدات يکي در شعبه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>188</code>
      <description>يارانه اي مشارکتي ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1115</code>
      <description>امور مشتريان(تعاون)-تست امهال قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1320</code>
      <description>جعاله درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2111</code>
      <description>جعاله-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>173</code>
      <description>قرض الحسنه يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>00017</code>
      <description>ساده بيمه غير نقدي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>13</code>
      <description>پلکاني</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10181</code>
      <description>اعتبار در حساب جاري -1018</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1127</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9333</code>
      <description>مشارکتي (تست ماشين حساب)(لطفا اصلاح نشود)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>004510</code>
      <description>periodic-saji</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>212</code>
      <description>جعاله با درآمد-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>301</code>
      <description>جعاله-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>15951</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1132</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103008</code>
      <description>يارانه مشارکتي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>967777</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10010</code>
      <description>يارانه اي به بانک نسبت مشخص لطفا فرمول ها را تغيير ندهيد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>236</code>
      <description>تست 236</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>118</code>
      <description>مرابحه پيش پرداخت دار-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1711</code>
      <description>تست حد مجاز 1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>140</code>
      <description>يارانه به مشتري - فرمول جديد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>980216</code>
      <description>تست سرويس ها</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>120</code>
      <description>قرض الحسنه دو بندي-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>167</code>
      <description>جعاله بدون درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1226</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9000</code>
      <description>تسهيلات کارمزد ضمانت نامه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>110</code>
      <description>تبديل بدهي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>701</code>
      <description>جعاله-زيرسيستم چک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>968</code>
      <description>جعاله با پارامتر تخفيف بدون دوره تنفس. fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>201</code>
      <description>جعاله-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9091</code>
      <description>تست اتومات دريافت قسط خودکا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>72</code>
      <description>جعاله2-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1102</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>92</code>
      <description>يارانه به مشتري-پارامتر جديد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1989</code>
      <description>وجوه وجوه وجوه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103</code>
      <description>مضاربه-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1154</code>
      <description>امور مشتريان (تعاون) - تست تسهيلات دانشجويي - محاسبه سود دوره تنفس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2525</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10055</code>
      <description>جعاله-sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>124</code>
      <description>تسهيمي-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>15</code>
      <description>مشارکتي.msh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8500</code>
      <description>تسهيلات ضبط ضمانت نامه(لطفا اصلا تغيير ندهيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2424</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>4411</code>
      <description>دوره اي(تست \پارامتر تخفيف تسويه)(لطفا اصلاح نشود)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1730</code>
      <description>فروش اقساطي -گروه توليدي بازرگاني راساپليمربست-فروش اقساطي غير تبصره ايي صنعت و معدن</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>73350</code>
      <description>جعاله m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>94</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1472</code>
      <description>تست اعتبار عدم واريز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1415</code>
      <description>اعتبار در حساب جاري.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>191919</code>
      <description>فم-خريد دين سپه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>93</code>
      <description>قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1002</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>953</code>
      <description>جعاله m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1818</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1499</code>
      <description>يارانه بانک-مرابحه-دوبندي-سود.س.آ</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>146</code>
      <description>مشارکتي يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98125</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>00170</code>
      <description>جعاله با درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>004</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>898</code>
      <description>خريد دين---</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1456</code>
      <description>امور مشتريان - فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11211</code>
      <description>پيش دريافت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1212</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1023</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا - تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>161</code>
      <description>اعتبار در حساب جاري em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9644</code>
      <description>جعاله M.SH</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>99</code>
      <description>قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>88888</code>
      <description>فروش اقساطي(پارامترهاي تنفس).fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>306</code>
      <description>تسهيمي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>151</code>
      <description>جعاله با درآمد-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10006</code>
      <description>تسهيمي-HZ لطفا اصلاح نشود</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9905</code>
      <description>شناسايي سود طبقه معوق</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>921345</code>
      <description>قرض الحسنه واسط دار(لطفا اصلاح نشود)fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>177</code>
      <description>تسهيم مشارکتي m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1481</code>
      <description>اعتبار در حساب جاري-چک حد مجاز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9671</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1941</code>
      <description>قرض الحسنه ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>268</code>
      <description>قرض الحسنه چهار بندي-تنفس به ماه-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98129</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>139</code>
      <description>جعاله - پارامتر تخفيف</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10066</code>
      <description>تسهيمي-sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145665</code>
      <description>لطفا اصلاح نشود *** تسهيلات قرض الحسنه نوع 3 سپهري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>125</code>
      <description>جعاله تشکيل گروهي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>147789</code>
      <description>تست اعتبار کپي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2222</code>
      <description>جعاله-تست تنفس به ماه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>45000</code>
      <description>تست امهال(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103006</code>
      <description>يارانه اي بدون تيک عدم واريز.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>126</code>
      <description>وجوه سمات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>171717</code>
      <description>فم-ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1005</code>
      <description>مشارکتي-ماشين حساب</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>96</code>
      <description>قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98127</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>111222</code>
      <description>fm-loantype</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>53000</code>
      <description>مرابحه کارت اعتباري-تست</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>122</code>
      <description>تسهيلات اعطائي بابت اعتبار اسنادي ريفاينانس با عامليت بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>23</code>
      <description>اعتبار در حساب جاري در قالب عقد خريد دين مهاجرتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>14568777</code>
      <description>امور مشتريان - فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>171</code>
      <description>ساده- براي کنترل حد مجاز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>703</code>
      <description>جعاله-زيرسيستم چک2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103004</code>
      <description>يارانه مرابحه کارت اعتباري.copy</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>150</code>
      <description>يارانه اي مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5</code>
      <description>خريد دين</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>169</code>
      <description>رفاه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1101</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>32123</code>
      <description>32123</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>111161655</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1131</code>
      <description>مشارکتي-مصوبه عام ثابت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8798</code>
      <description>پارامتر جديد مدت به ماه تنفس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>152</code>
      <description>يارانه اي مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1414</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>119119</code>
      <description>قرض الحسنه کارت مرابحه دو بندي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>963</code>
      <description>فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>101012</code>
      <description>يارانه اي با نسبت مشخص سود تيک عدم واريز سود ابتدايي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98126</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1480</code>
      <description>اعتبار در حساب جاري-چک پرتفو صفر</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>222</code>
      <description>جعاله-at</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>96300</code>
      <description>جعاله m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145696</code>
      <description>تست امور مشتريان -يارانه دار مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>017</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>371444</code>
      <description>تبديل بدهي بابت پيش پرداخت اعتبارات اسنادي داخلي ديداري بر پايه عقد مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9670</code>
      <description>جعاله(تستي درآمد اختياري) fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1361</code>
      <description>کپي يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8882</code>
      <description>خريد دين.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>6262</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145656</code>
      <description>تست امور مشتريان - وثيقه امهالي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>18997</code>
      <description>وجوه2 ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1022</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>77107</code>
      <description>قرض الحسنه دو بندي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5151</code>
      <description>فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8881</code>
      <description>خريد دين سپهه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>18500</code>
      <description>تسهيلات ضبط ضمانت نامه(لطفا اصلا تغيير ندهيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>83</code>
      <description>قرض الحسنهm.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5959</code>
      <description>فرمول قرض الحسنه-يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1042</code>
      <description>فروش اقساطي - em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>136</code>
      <description>کپي يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>7777</code>
      <description>فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>00100</code>
      <description>تستي ضمانت نامه-دست نزن پير شديم تا درست شد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145662</code>
      <description>امور مشتريان (تعاون)- تسهيلات يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>913</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>246</code>
      <description>مشارکتي يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>104</code>
      <description>فروش اقساطي -لطفا اصلاح نشود تست بخش اقتصادي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9334</code>
      <description>مرابحه جلالي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>501</code>
      <description>مشارکتي-ماشين حساب</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1501</code>
      <description>پيش پرداخت(تست ماشين حساب)(لطفا اصلاح نشود )با بيمه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2206</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>115</code>
      <description>قرض الحسنه دو بندي جديد-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>17298</code>
      <description>وجوه اداره شده از سپرده ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2202</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1600</code>
      <description>تسهيمي-پارامتر تخفيف تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>060797</code>
      <description>قرض الحسنه دو بندي2-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2204</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>969</code>
      <description>جعاله -تست انتقالfn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10231</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا - تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>967</code>
      <description>جعاله fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>262</code>
      <description>تست فعال سازي- بچه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>85000</code>
      <description>تسهيلات ضبط ضمانت نامه(لطفا اصلا تغيير ندهيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>15907</code>
      <description>قرض الحسنه واسط دار(لطفا اصلاح نشود)fn-تست زهرا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1130</code>
      <description>مشارکتي-مصوبه عام</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8</code>
      <description>تسهيلات بيمه وثيقه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>14778</code>
      <description>تست اعتبار2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>136000</code>
      <description>اعتبار در حساب جاري در قالب عقد خريد دين- تست مهاجرت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10044</code>
      <description>فروش اقساطي -sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11099</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>17</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>191</code>
      <description>پلکاني*</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>754</code>
      <description>تست محل استفاده وثيقه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>134</code>
      <description>مشارکتي پلکاني-لطفا تغيير ندهيد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1475</code>
      <description>اعتبار در حساب جاري-مصوبه عام</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1010</code>
      <description>يارانه اي نسبت مشخص لطفا فرمول ها را تغيير ندهيد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1702</code>
      <description>تسهيلات اعطائي جعاله ارزي صندوق توسعه ملي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2122</code>
      <description>تسهيمي-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10061</code>
      <description>مشارکتي 10061</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>112</code>
      <description>پيش پرداخت-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>303</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>225</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>09</code>
      <description>يارانه اي - مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>300</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1940</code>
      <description>قرض الحسنه غير تبصره ايي رفع احتياجات ضروري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>206</code>
      <description>تسهيمي-پارامتر جديد ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11</code>
      <description>تست سرويس ها</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1605</code>
      <description>تسهيمي جديد-hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>133</code>
      <description>پلکاني بدون درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>304</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2727</code>
      <description>جعاله 4</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2208</code>
      <description>جعاله-حد مجاز-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1359</code>
      <description>اعتبار در حساب جاري در قالب عقد خريد دين</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145666</code>
      <description>لطفا اصلاح نشود *** تسهيلات قرض الحسنه نوع 2سپهري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>4515</code>
      <description>مضاربه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1709</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>277</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1500</code>
      <description>پيش پرداخت(تست ماشين حساب)(لطفا اصلاح نشود )بدون بيمه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>107</code>
      <description>قرض الحسنه دو بندي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2021</code>
      <description>جعاله-HZ</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>28798</code>
      <description>جعاله پارامتر تنفس-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145668</code>
      <description>لطفا اصلاح نشود *** تسهيلات مضاربه سپهري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>95</code>
      <description>قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>0000</code>
      <description>تبديل بدهي بابت اعتبارات اسنادي مدتدار</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1214</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1550</code>
      <description>جعاله خاص - امور مشتريان</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9904</code>
      <description>شناسايي سود طبقه معوق</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>941</code>
      <description>يارانه اي يارانه به مشتري مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145661</code>
      <description>امور مشتريان (تعاون)- وجوه اداره شده تسهيمي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>714</code>
      <description>جعاله3-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>018</code>
      <description>ساده-تحقق رهنfn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>44</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>176</code>
      <description>تسهيمي بدون درآمد -em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11260</code>
      <description>تستي نوع قرارداد صندوق توسعه ملي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145600</code>
      <description>امور مشتريان -تست امتياز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>968888</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1310</code>
      <description>جعاله درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>117</code>
      <description>مضاربه - سود سهم مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1111616</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>144</code>
      <description>يارانه اي نسبت مشخص</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2</code>
      <description>سلف</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>666</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>131</code>
      <description>مشارکتيrr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11110000</code>
      <description>مهاجرت سپه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>16</code>
      <description>يارانه اي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103000</code>
      <description>يارانه اي-مشارکتي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>6363</code>
      <description>اعتبار در حساب جاري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>181818</code>
      <description>فم-ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>87778</code>
      <description>اعتبار- تست مصوبه اصلاح</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>101011</code>
      <description>يارانه اي نسبت مشخص مرابحه کارت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>130</code>
      <description>پلکاني - لطفا ويرايش نکنيد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1011</code>
      <description>يارانه به بانک-پارامتر جديد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>16661</code>
      <description>تحقق رهن</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9412</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1478</code>
      <description>اعتبار در حساب جاري-چک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>999</code>
      <description>قرض الحسنه(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>142</code>
      <description>يارانه به مشتري - پارامتر تخفيف بدون دوره تنفس.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>749</code>
      <description>محل استفاده ال سي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1118</code>
      <description>مرابحه پيش پرداخت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10231023</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا - تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>0017</code>
      <description>ساده0</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10000</code>
      <description>بستانکاران وصول قسط</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>13990228</code>
      <description>***تست اتومات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98128</code>
      <description>3</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>172</code>
      <description>خريد دين em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>119</code>
      <description>قرض الحسنه کارت مرابحه دو بندي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>248</code>
      <description>تعاوني</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5499</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103005</code>
      <description>يارانه با تيک عدم واريز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>811</code>
      <description>مرابحه پيش پرداخت دار-تست مصوبه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>960</code>
      <description>فروش اقساطي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>509</code>
      <description>يارانه بانک-4بندي-سود.س.آ</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9900</code>
      <description>تسهيلات ضروري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>30289</code>
      <description>تسهيلات ضبط ضمانت نامه(لطفا اصلا تغيير ندهيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>135</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>3162</code>
      <description>جعاله(تستي درآمد اختياري).fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10027</code>
      <description>تسهيلات وجوه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>50</code>
      <description>قرض الحسنه- تست تامين</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1606</code>
      <description>تسهيمي.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9672</code>
      <description>تستي جعاله.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>101101</code>
      <description>جعاله-ssrem</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>37</code>
      <description>تبديل بدهي بابت پيش پرداخت اعتبارات اسنادي داخلي ديداري بر پايه عقد مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1880</code>
      <description>يارانه اي يارانه به بانک ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1477</code>
      <description>تست اعتبار</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>123</code>
      <description>قرض الحسنه دو بندي-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>116</code>
      <description>مشارکتي - سود سهم مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>3501</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9600</code>
      <description>تست درآمد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5500</code>
      <description>واسط اعطا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>966</code>
      <description>جعاله (تيم وصول لطفا دست نزنيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10</code>
      <description>يارانه اي يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>100101</code>
      <description>يارانه اي نسبت مشخص لطفا فرمول ها را تغيير ندهيد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>00004</code>
      <description>3</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>933</code>
      <description>قرض الحسنه واسط دار(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>148</code>
      <description>يارانه بانک-دوبندي-سود.س.آ</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1215</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>17997</code>
      <description>وجوه ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1129</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5050</code>
      <description>مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>73</code>
      <description>قرض الحسنه(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>138</code>
      <description>ي ي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>87411</code>
      <description>tteesst</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>109</code>
      <description>قرض الحسنه چهار بندي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>91</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>202</code>
      <description>جعاله-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11101</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1963</code>
      <description>جعاله m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>12</code>
      <description>يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2203</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1988</code>
      <description>مشارکتي بدون سرفصل تعهدات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>113</code>
      <description>قرض الحسنه-سود يالهاي آينده دار- 4 بندي(HZ)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>980705</code>
      <description>جعاله (تيم وصول مطالبات لطفاً دست نزنيد)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1031</code>
      <description>مضاربه-ssr-پارامترجديد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>60</code>
      <description>تبديل بدهي ارزي به ريالي ريفاينانس از منابع بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>70002</code>
      <description>يارانه اي بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145658</code>
      <description>امور مشتريان - وجوه اداره شده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1603</code>
      <description>تسهيمي-پارامتر تخفيف تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>5400</code>
      <description>مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9100</code>
      <description>تسهيلات ضروري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1714</code>
      <description>تست حد مجاز 4</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>302</code>
      <description>جعاله-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>000</code>
      <description>تبديل بدهي بابت اعتبار اسنادي ديداري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1655</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145664</code>
      <description>امور مشتريان(تعاون) - مرابحه پلکاني - 5 پله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145</code>
      <description>يارانه به بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1293</code>
      <description>يارانه اي با فرمول قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2323</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>190</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1351</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>141</code>
      <description>پلکاني</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1919</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>108</code>
      <description>قرض الحسنه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>200</code>
      <description>جعاله-بدون بيمه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>777</code>
      <description>اعتبار- تست مصوبه اصلاح</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1602</code>
      <description>تسهيمي-پارامتر تخفيف تسويه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2277</code>
      <description>يارانه اي يارانه به بانک تست کرونا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>105</code>
      <description>مشارکتي-ماشين حساب</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2207</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1604</code>
      <description>1604</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>706</code>
      <description>جعاله-حساب ويژه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>4</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>801</code>
      <description>جعاله-ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>258</code>
      <description>جعاله تنفس ماه ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1598745</code>
      <description>تست</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1128</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>170</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>111161688</code>
      <description>جعاله-emu</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>33693</code>
      <description>قرض الحسنه دو بندي-fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>71</code>
      <description>تسهيلات اعطائي جعاله ارزي صندوق توسعه ملي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1399</code>
      <description>يارانه اي جديد-يارانه به مشتري.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>933311</code>
      <description>تبديل بدهي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9411</code>
      <description>يارانه اي يارانه به بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10018</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>45</code>
      <description>تبديل بدهي بابت اعتبارات اسنادي داخلي ديداري برپايه عقد جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10023</code>
      <description>تسهيلات وجوه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10012</code>
      <description>قرض الحسنه بدون پيش دريافت کارمزد</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1155</code>
      <description>مشارکتي.s-f</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>302</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1551</code>
      <description>جعاله( تست درآمد)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>223</code>
      <description>جعاله-ssr 2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>70003</code>
      <description>يارانه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>149</code>
      <description>يارانه بانک-مرابحه-دوبندي-سود.س.آ</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1001</code>
      <description>جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>98124</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>7335</code>
      <description>جعاله m.sh</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145663</code>
      <description>امور مشتريان (تعاون)- مشارکت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>41</code>
      <description>جعاله ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>65</code>
      <description>تبديل بدهي بابت اعتبارات اسنادي فاينانس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>163</code>
      <description>اعتبار در حساب جاري ssr</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>930</code>
      <description>قرض الحسنه(لطفا اصلاح نشود)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1111</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>008</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>14</code>
      <description>پيش پرداخت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>121</code>
      <description>رفاه-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>4510</code>
      <description>دوره اي(تست ماشين حساب)(لطفا اصلاح نشود).nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11044</code>
      <description>فروش اقساطي -لطفا اصلاح نشود تست بخش اقتصادي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103001</code>
      <description>يارانه اي-مرابحه.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145657</code>
      <description>تست امور مشتريان - تخفيف سود دوره تنفس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>7</code>
      <description>تبديل بدهي(لطفا اصلاح نشود).fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>106</code>
      <description>تسهيمي-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2654445</code>
      <description>تسهيلات اعطائي مرابحه کپي بابت اعتبار اسنادي داخلي - يکجا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1400</code>
      <description>رحمان</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1002310023</code>
      <description>تسهيلات وجوه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>8777</code>
      <description>اعتبار- تست مصوبه اصلاح</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1398</code>
      <description>يارانه اي جديد-يارانه به بانک نرخ سود مجزا.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10007</code>
      <description>تسهيمي-fn لطفا اصلاح نشود</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1712</code>
      <description>تست حد مجاز 2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>27</code>
      <description>ساده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>010</code>
      <description>تسهيلات اعطائي بابت اعتبار اسنادي ريفاينانس با عامليت بانک</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>144144</code>
      <description>يارانه اي نسبت مشخص</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>103003</code>
      <description>يارانه اي-مشارکتي..copy fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9949</code>
      <description>جعاله-تست</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>748</code>
      <description>محل استفاده ضمانت نامه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145667</code>
      <description>لطفا اصلاح نشود *** تسهيلات قرض الحسنه نوع 1 سپهري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>18</code>
      <description>پلکاني 2</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1177</code>
      <description>دوره اي -يکجا sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>9335</code>
      <description>مرابحه تستي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1121</code>
      <description>پيش پرداخت-پيش دريافت</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>114</code>
      <description>قرض الحسنه-مرابحه کارت اعتباري -2 بندي(HZ)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145659</code>
      <description>امور مشتريان(تعاون) - تست تسهيلات دانشجويي - محاسبه سود</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145601</code>
      <description>امور مشتريان -تست امتياز14</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2201</code>
      <description>جعاله-Hz</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>51</code>
      <description>مشارکتي(لطفا اصلاح نشود)</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>12321</code>
      <description>امور مشتريان(تعاون) - تست تسهيلات دانشجويي - محاسبه سود دوره تنفس</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>967769</code>
      <description>تست ارزي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1450</code>
      <description>امور مشتريان</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>705</code>
      <description>جعاله- چکsf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>753</code>
      <description>تست محل استفاده</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1125</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>11193</code>
      <description>قرض الحسنه(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>70200</code>
      <description>تست پارامتر مانده سود اقساط سررسيد نشده پس از قسط جاري.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10011</code>
      <description>يارانه اي نسبت مشخص لطفا فرمول ها را تغيير ندهيد.fn</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>3</code>
      <description>دوره اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1028</code>
      <description>قرض الحسنه-تست نامساوي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>162</code>
      <description>اعتبار در حساب جاري چک em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1368</code>
      <description>فم-يارانه اي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>55</code>
      <description>تسهيلات اعطائي مرابحه بابت اعتبار اسنادي داخلي - يکجا</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>102030</code>
      <description>کدو</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1018</code>
      <description>اعتبار در حساب جاري -1018</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2020</code>
      <description>تست امتياز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>911</code>
      <description>يارانه اي يارانه به مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>70001</code>
      <description>يارانه اي مشتري</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>36</code>
      <description>تبديل بدهي بابت پيش پرداخت اعتبارات اسنادي داخلي مدت دار بر پايه عقد مرابحه</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>145602</code>
      <description>امور مشتريان -تست امتياز9</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>22</code>
      <description>جعاله-sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>111</code>
      <description>جعاله با درآمد-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>2121</code>
      <description>تسهيمي-nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>127</code>
      <description>مشارکتي سمات</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>006</code>
      <description>1</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1471</code>
      <description>اعتبار عدم واريز</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>1144</code>
      <description>پيش پرداخت-sf</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>0413</code>
      <description>مشارکتي</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>35</code>
      <description>تبديل بدهي بابت اعتبارات اسنادي داخلي مدتدار برپايه عقد جعاله</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>10001</code>
      <description>جعاله(تست ماشين حساب)(لطفا اصلاح نشود)nj</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>40</code>
      <description>مشارکتي.ah</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>165</code>
      <description>تسهيمي جديد-em</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>168</code>
      <description>پلکاني براي سرويس ها</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
    <com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
      <code>137</code>
      <description>ش ش</description>
    </com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO>
  </loanTypeVOs>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>1685</responseTimeMillis>
  <requestDateTime>1399/06/11-15:31.29.834</requestDateTime>
  <responseDateTime>1399/06/11-15:31.31.519</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanTypeVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_GenerealVO()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                    <rsCode>EXCEPTION</rsCode>
                    <transactionCode>-1</transactionCode>
                    <otherValues/>
                    <errorMessage>NumberFormatException while trying to cast { request.loanTypeVOs}
                                to java.lang.List for LoanTypeVO</errorMessage>
                    <responseTimeMillis>22183</responseTimeMillis>
                    <requestDateTime>1399/06/11-11:01.02.436</requestDateTime>
                    <responseDateTime>1399/06/11-11:01.24.619</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
