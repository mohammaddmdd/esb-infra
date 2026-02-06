using System.Collections.Specialized;

namespace Fanap.IPG.Common.InfoObject.Ocp
{
    public class MbsSsoResponseViewModel : BaseViewModel
    {
        #region Properties
        public string customerInfos { get; set; }
        public string ip { get; set; }
        public string timestamp { get; set; }
        public string url { get; set; }
        public string Signature { get; set; }
        public string MbsHttpOrigin { get; set; }
        public string ExtraData { get; set; }
        public bool Verified { get; set; }

        /// <summary>
        /// id of saved respone in ipg db
        /// </summary>
        public string SsorId { get; set; }
        public MbsSsoResponseCustomerViewModel CustomerInfoViewModel { get; set; }



        #endregion

        #region Methods

        public void CreateDummySuccessResult(bool isAuthenticatedInMbs)
        {
            //MBS side to our IPG after successfull authentication
            //and we must verify it with MBS public key in out hand
            if (isAuthenticatedInMbs)
                customerInfos = "{name:علی داتینی اصل,kind:1, phone:09021102141, customerId:110110}";

            //شماره مشتری،نام مشتری،نوع مشتری،شماره همراه مشتری 
            //"295731,علی داتینی اصل ـ شعبه دیگری ندارد,1,091244444444"
        }
        

        public NameValueCollection PreparePostBodydata_KeyValuePairs()
        {
            var formData = new NameValueCollection
            {
                {"customerInfos", customerInfos},
                {"ip", ip},
                {"timestamp", timestamp},
                {"url", url},
                {"Signature", Signature}
            };
            return formData;
        }

        
        #endregion

      
    }
}
