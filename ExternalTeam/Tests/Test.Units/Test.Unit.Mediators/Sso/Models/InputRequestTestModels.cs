using Test.Unit.Mediators.Sso.Models.SubModels;

namespace Test.Unit.Mediators.Sso.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// داده رشته را قبول می کند و برابر با داده ای می باشد که نیاز است امضای بانک بر روی آن اعمال گرد
        /// </summary>        
        public string DataToBeSigned { get; set; }

        /// <summary>
        /// داده رشته را قبول می کند و برابر با شرح داده ای می باشد که نیاز است امضای بانک بر روی آن اعمال گردد.
        /// </summary>
        public string DataToBeDisplayed { get; set; }
    }
    public class OAuthTokenInputRequestTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public ResultDataOAuthTokenTest ResultData { get; set; }
    }
}
