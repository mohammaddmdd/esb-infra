using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetAssuranceTypeCode
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetAssuranceTypeCode.Mediator>
    {
        [Fact]
        public async Task Mediator_IsSuccess()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeReturnVO>
  <searchAssuranceTypeVoList>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک.fn</assuranceTypeName>
      <assuranceTypeCode>2098</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت تستي</assuranceTypeName>
      <assuranceTypeCode>3333</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده جديد.fn</assuranceTypeName>
      <assuranceTypeCode>58</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1412</assuranceTypeName>
      <assuranceTypeCode>1412</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ي مشخصه دار</assuranceTypeName>
      <assuranceTypeCode>19891</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 1254</assuranceTypeName>
      <assuranceTypeCode>1254</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 142</assuranceTypeName>
      <assuranceTypeCode>142</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>gggggg</assuranceTypeName>
      <assuranceTypeCode>456</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني مادر</assuranceTypeName>
      <assuranceTypeCode>2000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>1000000</assuranceTypeName>
      <assuranceTypeCode>1098</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي</assuranceTypeName>
      <assuranceTypeCode>741</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير منقول</assuranceTypeName>
      <assuranceTypeCode>1301</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير تستي داک</assuranceTypeName>
      <assuranceTypeCode>2022</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 12</assuranceTypeName>
      <assuranceTypeCode>1033</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي سند رهني</assuranceTypeName>
      <assuranceTypeCode>1303</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد11111</assuranceTypeName>
      <assuranceTypeCode>323232</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي بيمه دار</assuranceTypeName>
      <assuranceTypeCode>663</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 6666</assuranceTypeName>
      <assuranceTypeCode>6666</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه10050</assuranceTypeName>
      <assuranceTypeCode>10050</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک رديس</assuranceTypeName>
      <assuranceTypeCode>9910</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي</assuranceTypeName>
      <assuranceTypeCode>81</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک تضميني سمات</assuranceTypeName>
      <assuranceTypeCode>11</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک نيما</assuranceTypeName>
      <assuranceTypeCode>?????</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي جديد. fn</assuranceTypeName>
      <assuranceTypeCode>98020</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک منقول</assuranceTypeName>
      <assuranceTypeCode>1101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه چک پدر</assuranceTypeName>
      <assuranceTypeCode>1367-1</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما تست</assuranceTypeName>
      <assuranceTypeCode>670670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه حدمجاز</assuranceTypeName>
      <assuranceTypeCode>501</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 100درصد</assuranceTypeName>
      <assuranceTypeCode>101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه</assuranceTypeName>
      <assuranceTypeCode>1128</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 139</assuranceTypeName>
      <assuranceTypeCode>139821</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني تخصيص تسهيلات</assuranceTypeName>
      <assuranceTypeCode>13000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>101010</assuranceTypeName>
      <assuranceTypeCode>10</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي مادر</assuranceTypeName>
      <assuranceTypeCode>1001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-سند رهني</assuranceTypeName>
      <assuranceTypeCode>446</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي پدر</assuranceTypeName>
      <assuranceTypeCode>6</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>غير بانکي سري دوم</assuranceTypeName>
      <assuranceTypeCode>82</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير</assuranceTypeName>
      <assuranceTypeCode>1129</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 1125</assuranceTypeName>
      <assuranceTypeCode>1125</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه بانکي 11111</assuranceTypeName>
      <assuranceTypeCode>989898</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 001</assuranceTypeName>
      <assuranceTypeCode>002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد لازم الاجرا</assuranceTypeName>
      <assuranceTypeCode>10023</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 500</assuranceTypeName>
      <assuranceTypeCode>500</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>غير منقول ملکي سمات</assuranceTypeName>
      <assuranceTypeCode>41</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما676</assuranceTypeName>
      <assuranceTypeCode>676</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده جديد</assuranceTypeName>
      <assuranceTypeCode>5</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک فرزند يک</assuranceTypeName>
      <assuranceTypeCode>515154848</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي دلار آمريکا</assuranceTypeName>
      <assuranceTypeCode>1374</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه جديد. fn</assuranceTypeName>
      <assuranceTypeCode>100</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1124</assuranceTypeName>
      <assuranceTypeCode>1124</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد2</assuranceTypeName>
      <assuranceTypeCode>70200</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي دو</assuranceTypeName>
      <assuranceTypeCode>2003</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 1126</assuranceTypeName>
      <assuranceTypeCode>1126</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ماشين‌آلات صنعتي</assuranceTypeName>
      <assuranceTypeCode>700</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي ارزيابي</assuranceTypeName>
      <assuranceTypeCode>55</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير وثايق</assuranceTypeName>
      <assuranceTypeCode>999</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نقد شونده</assuranceTypeName>
      <assuranceTypeCode>2209</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>محمد</assuranceTypeName>
      <assuranceTypeCode>1400</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما</assuranceTypeName>
      <assuranceTypeCode>670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تيمورلنگ</assuranceTypeName>
      <assuranceTypeCode>1357</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده</assuranceTypeName>
      <assuranceTypeCode>3</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-رفيعيان</assuranceTypeName>
      <assuranceTypeCode>1367</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>رفيعيان2</assuranceTypeName>
      <assuranceTypeCode>6767</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه چند ارزي22</assuranceTypeName>
      <assuranceTypeCode>22</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي اماني</assuranceTypeName>
      <assuranceTypeCode>11110</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 5441</assuranceTypeName>
      <assuranceTypeCode>5441</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد32154</assuranceTypeName>
      <assuranceTypeCode>32154</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 980</assuranceTypeName>
      <assuranceTypeCode>980120</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده چند ارزي</assuranceTypeName>
      <assuranceTypeCode>1302</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني با مشخصه</assuranceTypeName>
      <assuranceTypeCode>1989</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي خارج از طرح</assuranceTypeName>
      <assuranceTypeCode>31</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 544</assuranceTypeName>
      <assuranceTypeCode>544</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>abcde</assuranceTypeName>
      <assuranceTypeCode>987454</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>rvhvnhn</assuranceTypeName>
      <assuranceTypeCode>121212121</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سندرهني سپه</assuranceTypeName>
      <assuranceTypeCode>13002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-ترهين سند رهني</assuranceTypeName>
      <assuranceTypeCode>444</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>85</assuranceTypeName>
      <assuranceTypeCode>850</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده بدون نقد شوندگي</assuranceTypeName>
      <assuranceTypeCode>9905</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته جديد</assuranceTypeName>
      <assuranceTypeCode>982001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني 1122</assuranceTypeName>
      <assuranceTypeCode>1122</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده حدمجاز</assuranceTypeName>
      <assuranceTypeCode>31629</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيماااااا</assuranceTypeName>
      <assuranceTypeCode>987</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني</assuranceTypeName>
      <assuranceTypeCode>1300</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک fn</assuranceTypeName>
      <assuranceTypeCode>1010101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تعهدنامه</assuranceTypeName>
      <assuranceTypeCode>9</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
      <assuranceTypeCode>12</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>لطفا اصلاح نشود</assuranceTypeName>
      <assuranceTypeCode>4</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه 2222</assuranceTypeName>
      <assuranceTypeCode>2222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير.fn</assuranceTypeName>
      <assuranceTypeCode>22323232</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 111</assuranceTypeName>
      <assuranceTypeCode>15489</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه ارزي جديد</assuranceTypeName>
      <assuranceTypeCode>316290</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 141</assuranceTypeName>
      <assuranceTypeCode>141</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سهام شرکت</assuranceTypeName>
      <assuranceTypeCode>6659</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد ارزي</assuranceTypeName>
      <assuranceTypeCode>10025</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 100</assuranceTypeName>
      <assuranceTypeCode>323221</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد</assuranceTypeName>
      <assuranceTypeCode>1003</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي فرعي</assuranceTypeName>
      <assuranceTypeCode>601</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي ساده</assuranceTypeName>
      <assuranceTypeCode>1304</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 11111</assuranceTypeName>
      <assuranceTypeCode>656565</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 9818</assuranceTypeName>
      <assuranceTypeCode>9818</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1411</assuranceTypeName>
      <assuranceTypeCode>1411</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وجه نقد</assuranceTypeName>
      <assuranceTypeCode>111</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1</assuranceTypeName>
      <assuranceTypeCode>122</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي</assuranceTypeName>
      <assuranceTypeCode>13</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>100</assuranceTypeName>
      <assuranceTypeCode>25671</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>فم-ملکي</assuranceTypeName>
      <assuranceTypeCode>1351</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد</assuranceTypeName>
      <assuranceTypeCode>1028</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي.fn</assuranceTypeName>
      <assuranceTypeCode>1398</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک غير تمليکي</assuranceTypeName>
      <assuranceTypeCode>555</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>747</assuranceTypeName>
      <assuranceTypeCode>10222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد 4654</assuranceTypeName>
      <assuranceTypeCode>4654654</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 10000</assuranceTypeName>
      <assuranceTypeCode>fn.10000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تستي قرارداد</assuranceTypeName>
      <assuranceTypeCode>31547</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده ارزي1</assuranceTypeName>
      <assuranceTypeCode>130</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 121</assuranceTypeName>
      <assuranceTypeCode>121</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1456</assuranceTypeName>
      <assuranceTypeCode>1456</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 8989</assuranceTypeName>
      <assuranceTypeCode>8989899988</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تست حدمجاز</assuranceTypeName>
      <assuranceTypeCode>3131</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>5445545454</assuranceTypeName>
      <assuranceTypeCode>5454545445</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>dsgsdg101010</assuranceTypeName>
      <assuranceTypeCode>656565441321316</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه غير بانکي تست</assuranceTypeName>
      <assuranceTypeCode>981107</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي يک</assuranceTypeName>
      <assuranceTypeCode>2002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>fddfdfd</assuranceTypeName>
      <assuranceTypeCode>443</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک1020</assuranceTypeName>
      <assuranceTypeCode>2023</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه بانکي-نقد شوندگي</assuranceTypeName>
      <assuranceTypeCode>9906</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي.fn</assuranceTypeName>
      <assuranceTypeCode>9801</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيماچک</assuranceTypeName>
      <assuranceTypeCode>370</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>محمد1401</assuranceTypeName>
      <assuranceTypeCode>1401</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما چک</assuranceTypeName>
      <assuranceTypeCode>654</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک فرزند دو</assuranceTypeName>
      <assuranceTypeCode>125455</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته حدمجاز</assuranceTypeName>
      <assuranceTypeCode>210</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>توثيق سپرده</assuranceTypeName>
      <assuranceTypeCode>44</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 123245</assuranceTypeName>
      <assuranceTypeCode>123245</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني يک</assuranceTypeName>
      <assuranceTypeCode>2001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 1022</assuranceTypeName>
      <assuranceTypeCode>1022</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 4785</assuranceTypeName>
      <assuranceTypeCode>4785</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>eeeeeeeeee</assuranceTypeName>
      <assuranceTypeCode>74587</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تستتتتت</assuranceTypeName>
      <assuranceTypeCode>10010</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>melkimelki</assuranceTypeName>
      <assuranceTypeCode>445</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1123</assuranceTypeName>
      <assuranceTypeCode>1123</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير سند رهني بيمه دار</assuranceTypeName>
      <assuranceTypeCode>1305</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملک</assuranceTypeName>
      <assuranceTypeCode>3232111</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته00</assuranceTypeName>
      <assuranceTypeCode>1000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>رهني</assuranceTypeName>
      <assuranceTypeCode>33556</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک-شبه نقد</assuranceTypeName>
      <assuranceTypeCode>9904</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته اختيار</assuranceTypeName>
      <assuranceTypeCode>12222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما وصولي</assuranceTypeName>
      <assuranceTypeCode>672</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>nimatest</assuranceTypeName>
      <assuranceTypeCode>25670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد لازم اجرا</assuranceTypeName>
      <assuranceTypeCode>200</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده تست ارزي</assuranceTypeName>
      <assuranceTypeCode>1399</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير تستي ريليز</assuranceTypeName>
      <assuranceTypeCode>7090</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نقدي سمات</assuranceTypeName>
      <assuranceTypeCode>70</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 50 درصد</assuranceTypeName>
      <assuranceTypeCode>102</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه ارزي</assuranceTypeName>
      <assuranceTypeCode>750</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه بانک سپه</assuranceTypeName>
      <assuranceTypeCode>9809</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير حد مجاز</assuranceTypeName>
      <assuranceTypeCode>6565</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 104</assuranceTypeName>
      <assuranceTypeCode>104</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد تستي</assuranceTypeName>
      <assuranceTypeCode>3162</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي منقول</assuranceTypeName>
      <assuranceTypeCode>145</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه سپه</assuranceTypeName>
      <assuranceTypeCode>8</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>544654564654</assuranceTypeName>
      <assuranceTypeCode>231321321</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي دو</assuranceTypeName>
      <assuranceTypeCode>1004</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده بانک</assuranceTypeName>
      <assuranceTypeCode>33555</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني تستي</assuranceTypeName>
      <assuranceTypeCode>2020</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>12121212</assuranceTypeName>
      <assuranceTypeCode>1000000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ارزي تستي</assuranceTypeName>
      <assuranceTypeCode>963</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 32165</assuranceTypeName>
      <assuranceTypeCode>32165</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1234</assuranceTypeName>
      <assuranceTypeCode>1234</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد عادي(قرارداد)</assuranceTypeName>
      <assuranceTypeCode>20</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي 54645</assuranceTypeName>
      <assuranceTypeCode>54645</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي</assuranceTypeName>
      <assuranceTypeCode>21</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نوع وثيقه چک فرزند</assuranceTypeName>
      <assuranceTypeCode>1367-2</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 103</assuranceTypeName>
      <assuranceTypeCode>103</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما ضمان</assuranceTypeName>
      <assuranceTypeCode>671</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه حدمجاز -نقد</assuranceTypeName>
      <assuranceTypeCode>701</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي 147</assuranceTypeName>
      <assuranceTypeCode>147575</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي</assuranceTypeName>
      <assuranceTypeCode>1127</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته</assuranceTypeName>
      <assuranceTypeCode>2</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما سپرده</assuranceTypeName>
      <assuranceTypeCode>673</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک</assuranceTypeName>
      <assuranceTypeCode>1</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
  </searchAssuranceTypeVoList>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>9767</responseTimeMillis>
  <requestDateTime>1399/11/29-19:38.08.578</requestDateTime>
  <responseDateTime>1399/11/29-19:38.18.345</responseDateTime>
</com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeReturnVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_Mediator_IsNotSuccess()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeReturnVO>
  <searchAssuranceTypeVoList>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک.fn</assuranceTypeName>
      <assuranceTypeCode>2098</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت تستي</assuranceTypeName>
      <assuranceTypeCode>3333</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده جديد.fn</assuranceTypeName>
      <assuranceTypeCode>58</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1412</assuranceTypeName>
      <assuranceTypeCode>1412</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ي مشخصه دار</assuranceTypeName>
      <assuranceTypeCode>19891</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 1254</assuranceTypeName>
      <assuranceTypeCode>1254</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 142</assuranceTypeName>
      <assuranceTypeCode>142</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>gggggg</assuranceTypeName>
      <assuranceTypeCode>456</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني مادر</assuranceTypeName>
      <assuranceTypeCode>2000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>1000000</assuranceTypeName>
      <assuranceTypeCode>1098</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي</assuranceTypeName>
      <assuranceTypeCode>741</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير منقول</assuranceTypeName>
      <assuranceTypeCode>1301</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير تستي داک</assuranceTypeName>
      <assuranceTypeCode>2022</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 12</assuranceTypeName>
      <assuranceTypeCode>1033</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي سند رهني</assuranceTypeName>
      <assuranceTypeCode>1303</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد11111</assuranceTypeName>
      <assuranceTypeCode>323232</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي بيمه دار</assuranceTypeName>
      <assuranceTypeCode>663</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 6666</assuranceTypeName>
      <assuranceTypeCode>6666</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه10050</assuranceTypeName>
      <assuranceTypeCode>10050</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک رديس</assuranceTypeName>
      <assuranceTypeCode>9910</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي</assuranceTypeName>
      <assuranceTypeCode>81</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک تضميني سمات</assuranceTypeName>
      <assuranceTypeCode>11</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک نيما</assuranceTypeName>
      <assuranceTypeCode>?????</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي جديد. fn</assuranceTypeName>
      <assuranceTypeCode>98020</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک منقول</assuranceTypeName>
      <assuranceTypeCode>1101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه چک پدر</assuranceTypeName>
      <assuranceTypeCode>1367-1</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما تست</assuranceTypeName>
      <assuranceTypeCode>670670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه حدمجاز</assuranceTypeName>
      <assuranceTypeCode>501</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 100درصد</assuranceTypeName>
      <assuranceTypeCode>101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه</assuranceTypeName>
      <assuranceTypeCode>1128</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 139</assuranceTypeName>
      <assuranceTypeCode>139821</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني تخصيص تسهيلات</assuranceTypeName>
      <assuranceTypeCode>13000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>101010</assuranceTypeName>
      <assuranceTypeCode>10</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي مادر</assuranceTypeName>
      <assuranceTypeCode>1001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-سند رهني</assuranceTypeName>
      <assuranceTypeCode>446</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي پدر</assuranceTypeName>
      <assuranceTypeCode>6</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>غير بانکي سري دوم</assuranceTypeName>
      <assuranceTypeCode>82</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير</assuranceTypeName>
      <assuranceTypeCode>1129</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 1125</assuranceTypeName>
      <assuranceTypeCode>1125</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه بانکي 11111</assuranceTypeName>
      <assuranceTypeCode>989898</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 001</assuranceTypeName>
      <assuranceTypeCode>002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد لازم الاجرا</assuranceTypeName>
      <assuranceTypeCode>10023</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 500</assuranceTypeName>
      <assuranceTypeCode>500</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>غير منقول ملکي سمات</assuranceTypeName>
      <assuranceTypeCode>41</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما676</assuranceTypeName>
      <assuranceTypeCode>676</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده جديد</assuranceTypeName>
      <assuranceTypeCode>5</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک فرزند يک</assuranceTypeName>
      <assuranceTypeCode>515154848</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي دلار آمريکا</assuranceTypeName>
      <assuranceTypeCode>1374</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه جديد. fn</assuranceTypeName>
      <assuranceTypeCode>100</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1124</assuranceTypeName>
      <assuranceTypeCode>1124</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد2</assuranceTypeName>
      <assuranceTypeCode>70200</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي دو</assuranceTypeName>
      <assuranceTypeCode>2003</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 1126</assuranceTypeName>
      <assuranceTypeCode>1126</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ماشين‌آلات صنعتي</assuranceTypeName>
      <assuranceTypeCode>700</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي ارزيابي</assuranceTypeName>
      <assuranceTypeCode>55</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير وثايق</assuranceTypeName>
      <assuranceTypeCode>999</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نقد شونده</assuranceTypeName>
      <assuranceTypeCode>2209</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>محمد</assuranceTypeName>
      <assuranceTypeCode>1400</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما</assuranceTypeName>
      <assuranceTypeCode>670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تيمورلنگ</assuranceTypeName>
      <assuranceTypeCode>1357</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده</assuranceTypeName>
      <assuranceTypeCode>3</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-رفيعيان</assuranceTypeName>
      <assuranceTypeCode>1367</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>رفيعيان2</assuranceTypeName>
      <assuranceTypeCode>6767</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه چند ارزي22</assuranceTypeName>
      <assuranceTypeCode>22</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي اماني</assuranceTypeName>
      <assuranceTypeCode>11110</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 5441</assuranceTypeName>
      <assuranceTypeCode>5441</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد32154</assuranceTypeName>
      <assuranceTypeCode>32154</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 980</assuranceTypeName>
      <assuranceTypeCode>980120</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده چند ارزي</assuranceTypeName>
      <assuranceTypeCode>1302</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني با مشخصه</assuranceTypeName>
      <assuranceTypeCode>1989</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي خارج از طرح</assuranceTypeName>
      <assuranceTypeCode>31</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 544</assuranceTypeName>
      <assuranceTypeCode>544</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>abcde</assuranceTypeName>
      <assuranceTypeCode>987454</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>rvhvnhn</assuranceTypeName>
      <assuranceTypeCode>121212121</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سندرهني سپه</assuranceTypeName>
      <assuranceTypeCode>13002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي-ترهين سند رهني</assuranceTypeName>
      <assuranceTypeCode>444</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>85</assuranceTypeName>
      <assuranceTypeCode>850</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده بدون نقد شوندگي</assuranceTypeName>
      <assuranceTypeCode>9905</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته جديد</assuranceTypeName>
      <assuranceTypeCode>982001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني 1122</assuranceTypeName>
      <assuranceTypeCode>1122</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده حدمجاز</assuranceTypeName>
      <assuranceTypeCode>31629</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيماااااا</assuranceTypeName>
      <assuranceTypeCode>987</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني</assuranceTypeName>
      <assuranceTypeCode>1300</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک fn</assuranceTypeName>
      <assuranceTypeCode>1010101</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تعهدنامه</assuranceTypeName>
      <assuranceTypeCode>9</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند ملک ترهيني</assuranceTypeName>
      <assuranceTypeCode>12</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>لطفا اصلاح نشود</assuranceTypeName>
      <assuranceTypeCode>4</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه 2222</assuranceTypeName>
      <assuranceTypeCode>2222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير.fn</assuranceTypeName>
      <assuranceTypeCode>22323232</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي 111</assuranceTypeName>
      <assuranceTypeCode>15489</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه ارزي جديد</assuranceTypeName>
      <assuranceTypeCode>316290</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 141</assuranceTypeName>
      <assuranceTypeCode>141</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سهام شرکت</assuranceTypeName>
      <assuranceTypeCode>6659</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد ارزي</assuranceTypeName>
      <assuranceTypeCode>10025</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 100</assuranceTypeName>
      <assuranceTypeCode>323221</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد</assuranceTypeName>
      <assuranceTypeCode>1003</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي فرعي</assuranceTypeName>
      <assuranceTypeCode>601</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي ساده</assuranceTypeName>
      <assuranceTypeCode>1304</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 11111</assuranceTypeName>
      <assuranceTypeCode>656565</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 9818</assuranceTypeName>
      <assuranceTypeCode>9818</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1411</assuranceTypeName>
      <assuranceTypeCode>1411</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وجه نقد</assuranceTypeName>
      <assuranceTypeCode>111</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1</assuranceTypeName>
      <assuranceTypeCode>122</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ملکي</assuranceTypeName>
      <assuranceTypeCode>13</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>100</assuranceTypeName>
      <assuranceTypeCode>25671</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>فم-ملکي</assuranceTypeName>
      <assuranceTypeCode>1351</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد</assuranceTypeName>
      <assuranceTypeCode>1028</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي.fn</assuranceTypeName>
      <assuranceTypeCode>1398</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک غير تمليکي</assuranceTypeName>
      <assuranceTypeCode>555</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>747</assuranceTypeName>
      <assuranceTypeCode>10222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد 4654</assuranceTypeName>
      <assuranceTypeCode>4654654</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 10000</assuranceTypeName>
      <assuranceTypeCode>fn.10000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تستي قرارداد</assuranceTypeName>
      <assuranceTypeCode>31547</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده ارزي1</assuranceTypeName>
      <assuranceTypeCode>130</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 121</assuranceTypeName>
      <assuranceTypeCode>121</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1456</assuranceTypeName>
      <assuranceTypeCode>1456</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 8989</assuranceTypeName>
      <assuranceTypeCode>8989899988</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تست حدمجاز</assuranceTypeName>
      <assuranceTypeCode>3131</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>5445545454</assuranceTypeName>
      <assuranceTypeCode>5454545445</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>dsgsdg101010</assuranceTypeName>
      <assuranceTypeCode>656565441321316</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه غير بانکي تست</assuranceTypeName>
      <assuranceTypeCode>981107</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي يک</assuranceTypeName>
      <assuranceTypeCode>2002</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>fddfdfd</assuranceTypeName>
      <assuranceTypeCode>443</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک1020</assuranceTypeName>
      <assuranceTypeCode>2023</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه بانکي-نقد شوندگي</assuranceTypeName>
      <assuranceTypeCode>9906</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي.fn</assuranceTypeName>
      <assuranceTypeCode>9801</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيماچک</assuranceTypeName>
      <assuranceTypeCode>370</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>محمد1401</assuranceTypeName>
      <assuranceTypeCode>1401</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما چک</assuranceTypeName>
      <assuranceTypeCode>654</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک فرزند دو</assuranceTypeName>
      <assuranceTypeCode>125455</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته حدمجاز</assuranceTypeName>
      <assuranceTypeCode>210</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>توثيق سپرده</assuranceTypeName>
      <assuranceTypeCode>44</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 123245</assuranceTypeName>
      <assuranceTypeCode>123245</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني يک</assuranceTypeName>
      <assuranceTypeCode>2001</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 1022</assuranceTypeName>
      <assuranceTypeCode>1022</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 4785</assuranceTypeName>
      <assuranceTypeCode>4785</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>eeeeeeeeee</assuranceTypeName>
      <assuranceTypeCode>74587</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>تستتتتت</assuranceTypeName>
      <assuranceTypeCode>10010</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>melkimelki</assuranceTypeName>
      <assuranceTypeCode>445</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 1123</assuranceTypeName>
      <assuranceTypeCode>1123</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير سند رهني بيمه دار</assuranceTypeName>
      <assuranceTypeCode>1305</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملک</assuranceTypeName>
      <assuranceTypeCode>3232111</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته00</assuranceTypeName>
      <assuranceTypeCode>1000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>رهني</assuranceTypeName>
      <assuranceTypeCode>33556</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک-شبه نقد</assuranceTypeName>
      <assuranceTypeCode>9904</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته اختيار</assuranceTypeName>
      <assuranceTypeCode>12222</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما وصولي</assuranceTypeName>
      <assuranceTypeCode>672</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>nimatest</assuranceTypeName>
      <assuranceTypeCode>25670</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>قرارداد لازم اجرا</assuranceTypeName>
      <assuranceTypeCode>200</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده تست ارزي</assuranceTypeName>
      <assuranceTypeCode>1399</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير تستي ريليز</assuranceTypeName>
      <assuranceTypeCode>7090</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نقدي سمات</assuranceTypeName>
      <assuranceTypeCode>70</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته 50 درصد</assuranceTypeName>
      <assuranceTypeCode>102</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه ارزي</assuranceTypeName>
      <assuranceTypeCode>750</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانت نامه بانک سپه</assuranceTypeName>
      <assuranceTypeCode>9809</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير حد مجاز</assuranceTypeName>
      <assuranceTypeCode>6565</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 104</assuranceTypeName>
      <assuranceTypeCode>104</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>جديد تستي</assuranceTypeName>
      <assuranceTypeCode>3162</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه ارزي منقول</assuranceTypeName>
      <assuranceTypeCode>145</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه سپه</assuranceTypeName>
      <assuranceTypeCode>8</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>544654564654</assuranceTypeName>
      <assuranceTypeCode>231321321</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه غيربانکي دو</assuranceTypeName>
      <assuranceTypeCode>1004</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده بانک</assuranceTypeName>
      <assuranceTypeCode>33555</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سند رهني تستي</assuranceTypeName>
      <assuranceTypeCode>2020</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>12121212</assuranceTypeName>
      <assuranceTypeCode>1000000</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>وثيقه ارزي تستي</assuranceTypeName>
      <assuranceTypeCode>963</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک 32165</assuranceTypeName>
      <assuranceTypeCode>32165</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سپرده 1234</assuranceTypeName>
      <assuranceTypeCode>1234</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد عادي(قرارداد)</assuranceTypeName>
      <assuranceTypeCode>20</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي 54645</assuranceTypeName>
      <assuranceTypeCode>54645</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>اسناد وصولي</assuranceTypeName>
      <assuranceTypeCode>21</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نوع وثيقه چک فرزند</assuranceTypeName>
      <assuranceTypeCode>1367-2</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ساير 103</assuranceTypeName>
      <assuranceTypeCode>103</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما ضمان</assuranceTypeName>
      <assuranceTypeCode>671</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ضمانتنامه حدمجاز -نقد</assuranceTypeName>
      <assuranceTypeCode>701</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي 147</assuranceTypeName>
      <assuranceTypeCode>147575</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>ملکي</assuranceTypeName>
      <assuranceTypeCode>1127</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>سفته</assuranceTypeName>
      <assuranceTypeCode>2</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>نيما سپرده</assuranceTypeName>
      <assuranceTypeCode>673</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
    <com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
      <assuranceTypeName>چک</assuranceTypeName>
      <assuranceTypeCode>1</assuranceTypeCode>
    </com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo>
  </searchAssuranceTypeVoList>
  <rsCode>LO_01X</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>9767</responseTimeMillis>
  <requestDateTime>1399/11/29-19:38.08.578</requestDateTime>
  <responseDateTime>1399/11/29-19:38.18.345</responseDateTime>
</com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeReturnVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
