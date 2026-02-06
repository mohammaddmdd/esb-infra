using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.IssueNewCard.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.cms.service.valueobjects.EmbossFileResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <PAN__PART1>5022</PAN__PART1>
  <PAN__PART2>2991</PAN__PART2>
  <PAN__PART3>0000</PAN__PART3>
  <PAN__PART4>4218</PAN__PART4>
  <CVV2>583e4cd9e8185792cc345e4f8ecc859bbcf05ac4a9699883c820a108b286a7d598cde1473cc1cc1414661f25b58ec365f8f9b1b9753839fb4e220dbf07f1aab5ef01e73f282595a7f3d41a40036ed4173248712600f567d3afab6c1fed90b7926b810937cf47094520eb1ec7f27199c5e803b009e91e1e1951d40236e88d9bdaa503175b8b9055c3f2acca0a01741a496c18c233f919a78fbef77fc9ce395211fec29cab75d6e56f3f135465b0cd88043698a569b31384508a14d356566af2b526364ecea343b1f25fde59f291fb26f79a1b86fee0dcb97a77d984308937a653471189ace7280b3d</CVV2>
  <track1>2f962685ec4cd6b28971490f2b848595c6fcf63ab3ee753757290da226de92da9dd7dca747c13b8b1f9fff14e18067f9cbd8415cff95ec857207d3dcff9d95eeb53ee37f4e383ebacbb4cdcc4fb813371db9911a6cda292069d36cbe8a193874836f308ae7ed80d0b731e17580c7f6c14b62ec2b71ed9bfe3e744d47c2bfa8b6b3c8afd0859da4db9b4c38c822237cee0e2195c746e8d206802efefaddd84a0595f6892be2afcbb690ed8b4f34bcd0eba187a843a4cb2f4405b172d082e016b9415d566e451d05152f34c37fc6ab434774211cb3829527560b0d38a2d07f81983351b2369907d3fe</track1>
  <track2>549bbe20c8a69785d9e2e773d22b7034b0d3d588838185c1ba2dda1cf297343f9d68e8fbac119ccfa1a1549a7d8408b3bd35e6fcdef00c97f2f451b16ea1b2b09e22a2e868092ecdd1d427270edd557c3a2c8db4db252bcc8671d191803666b912ec9a738a359b41b39506d2d3e888c850efc074e04179d58f90d166608210fa84990eec642afd72259a345107df0653a686c631ae7ae9838cf04c004d09579927a95940969898794c899182ca870337f7c50bc2bcd2ba54a4f3e712e532f9ce2ed85d890ac39a609147fad44288471094f0430c2c9512fcfe9d3ca61e9b1d2fbf9f8c7b82cf6933</track2>
  <track3>03c89fb4da6f0987e2ceced314e43fc75e490ea4580bc298afb91a2044090b2f7203742f41e68265be60159ba3efa28d9f3ffbd14d68b04900397df3670e0d79e49afd9c691f912955d1a2f00ea13a6fba90aa8e6377d36cd581d60f05fa61c29b9d10efb5c86c846b8b77bc4b4c521ff121d8178555d445a904de00a53f3ec5fb2724a06ef09a2497d1f12d6f20b09876bd250db2e4b206cc290af8945cf0763a5497b8c7703a952bf0c8c0f8b319649c7fb8a493a84b11df0fee968c6abade27406c6baa176b49bcac0922403953fa01cbc82dcada5dd9b4b7f40b15db86e7866f3d7c5f6bdebe</track3>
  <issueDate>1401/05/12</issueDate>
  <expireDate>1404/05</expireDate>
  <branchCode>1</branchCode>
  <branchName>ستاد</branchName>
  <PAN>5022299100004218</PAN>
  <CRN>1</CRN>
  <CRMNO>TEST</CRMNO>
  <accountType>10</accountType>
  <cifNO>11566</cifNO>
  <englishName></englishName>
  <persianName>حسین</persianName>
  <nationalId>1552229491</nationalId>
  <address>محل سکونت - قزوين - شهر قزوين - اميرآباد - اميرآباد -   پلاک 30 -   طبقه 5 -   واحد 10</address>
  <cardGroupName>گروه کارت حسين-(نقدي)</cardGroupName>
  <enforcingBranchCode>1</enforcingBranchCode>
  <encryptedExpireDate>61d2612c9a33e82e281fb5c6efeb35168c639dd6dd8ae57da999ab3e45d9b9ca4c4a8d0d849936a7da12b9e3e3d62dd38520e37fb8326a094b619e0ee6be5523b1e8dfd117b05b5bbac54a43b48c0690dd588efcb44e1df0cc985eec78ab04655fa9fe91a3122389ae70306c0909d5a23ae8a66b926f975bc33450ebfcde04990140c0ed275dbbff7cc77d36d8853820ee89f59035aae0f09257baa518ff606984e119af719ead9ff46ac11f90372151b067b27b66c54fbbc8ecbc3fa7209657ce9af6cb6e7b3409e5f4db20f843fba1a065b9060430c8a4eac63c46f251d967cb545771d9e2da3b</encryptedExpireDate>
  <docNumbers/>
</com.fanap.cms.service.valueobjects.EmbossFileResponseVO>";
        }
        #endregion
    }
}
