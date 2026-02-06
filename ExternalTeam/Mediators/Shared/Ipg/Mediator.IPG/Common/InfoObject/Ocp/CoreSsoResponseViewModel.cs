using System;
using System.Collections.Generic;
using System.Linq;
using Fanap.IPG.Common.InfoObject.Ocp.BSChannel;

namespace Fanap.IPG.Common.InfoObject.Ocp
{
    public class CoreSsoResponseViewModel
    {
        public string userName { get; set; }
        public string branchCode { get; set; }
        public string password { get; set; }
        public DateTime LoginDate { get; set; }

        /// <summary>
        /// signature is Verified
        /// </summary>
        public bool Verified { get; set; }

        public string ClientIp { get; set; }
        public string ExtraData { get; set; }
        public List<UserBranchAccessResult> UserAllAccessItemsOcp { get; set; }
        public bool IsValid { get; set; }


        public static CoreSsoResponseViewModel CreateDummySuccessResult(bool isAuthenticatedInCore,string username,string branchCode)
        {
            //Core side to our IPG after successfull authentication
            //and we must verify it with Core public key in out hand
            CoreSsoResponseViewModel res = new CoreSsoResponseViewModel();
            if (isAuthenticatedInCore)
            {
                res.branchCode = branchCode??"1";//default for test server
                res.userName = username??"99990000";//default for test server
                res.password = "-109,-9,118,69,75,65,118,-20,90,-72,-75,-102,-62,59,51,-50,70,5,-14,-103,-112,69,-82,-57,-2,-53,-125,-75,97,-50,18,33,-68,-22,10,86,-55,35,77,-114,-4,-18,43,96,-76,-91,61,-30,-124,-99,7,-2,-121,-127,41,-86,46,78,-35,-63,-28,26,111,75,-10,127,73,-96,-7,38,27,-68,72,45,4,44,21,69,-69,-77,73,77,104,-116,118,59,-30,-48,-22,122,2,-40,-19,-71,35,88,-23,-84,123,83,-33,-78,-100,17,-8,-39,-98,20,84,22,89,-56,26,-23,40,-119,99,26,-82,62,76,36,109,-98,-52,10,76,26";
            }
            
            res.LoginDate = DateTime.Now;

            var accessList = new List<UserBranchAccessResult>
            {
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGAddOcpUser},
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGEditOcpUser},
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGViewOcpCustomers},
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGModifyOcpCredit },
                new UserBranchAccessResult { Code =  OcpDashboardPermissionCode.IPGViewOcpTransactions} ,
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGViewOcpInvoices} ,
                new UserBranchAccessResult { Code = OcpDashboardPermissionCode.IPGSettleOcpInstallments},
                new UserBranchAccessResult { Code =  OcpDashboardPermissionCode.IPGOcpViewCommision  } 
            };

           var newList= AttachUserAccessMetaData(accessList);
            res.UserAllAccessItemsOcp = newList;
            return res;
        }


        ///// <summary>
        ///// page uri and access type which is not returned from core and must be added later
        ///// </summary>
        ///// <param name="accessList"></param>
        //public static void AttachUserAccessMetaData0(List<UserBranchAccessResult> accessList)
        //{
        //    var allAccessListPlusMeta = GetDashboardAllAccessItems();
        //    foreach (var userBranchAccessResult in accessList)
        //    {
        //        var accessData = allAccessListPlusMeta.SingleOrDefault(x => x.Code == userBranchAccessResult.Code);
        //        // we can add other properties here one by one, not very professional but works for now
        //        userBranchAccessResult.PageUri = accessData.PageUri;
        //        userBranchAccessResult.AccessType = accessData.AccessType;
        //        userBranchAccessResult.Name = accessData.Name;
        //    }
        //}

               /// <summary>
        /// page uri and access type which is not returned from core and must be added later
        /// </summary>
        /// <param name="accessList"></param>
        public static List<UserBranchAccessResult> AttachUserAccessMetaData(List<UserBranchAccessResult> accessList)
        {
            var allAccessListPlusMeta = GetDashboardAllAccessItems();

            List<UserBranchAccessResult> accessListNew= new List<UserBranchAccessResult>();
            foreach (var userBranchAccessResult in accessList)
            {
                var accessDataList = allAccessListPlusMeta.Where(x => x.Code == userBranchAccessResult.Code).ToList();
                // we can add other properties here one by one, not very professional but works for now

                foreach (UserBranchAccessResult accessData in accessDataList)
                {
                    var newUserBranchAccessResult = new UserBranchAccessResult();

                    newUserBranchAccessResult.Code = accessData.Code;
                    newUserBranchAccessResult.PageUri = accessData.PageUri; //this is different
                    newUserBranchAccessResult.AccessType = accessData.AccessType;
                    newUserBranchAccessResult.Name = accessData.Name;

                    accessListNew.Add(newUserBranchAccessResult);
                }
            }
            //accessList = accessListNew;
            return accessListNew;
        }



        public static List<UserBranchAccessResult> GetDashboardAllAccessItems()
        {
            //todo:move these accesses to db 
            //note: not that only PageUri are mapped and finnaly checked for any user
            var allAccessListPlusMeta = new List<UserBranchAccessResult>
            {
                new UserBranchAccessResult {Name = "عضویت مشتری",Code = OcpDashboardPermissionCode.IPGAddOcpUser,PageUri = "/Ocp/RegisterOcpCustomer.aspx",AccessType = OcpAccessType.Page}, 
                new UserBranchAccessResult {Name = " مشتریان",Code = OcpDashboardPermissionCode.IPGViewOcpCustomers,PageUri = "/Ocp/Users.aspx",AccessType = OcpAccessType.Page},
                new UserBranchAccessResult {Name = "مشاهده تراکنش ها",Code = OcpDashboardPermissionCode.IPGViewOcpTransactions,PageUri = "/Ocp/PaymentReportOcp.aspx",AccessType = OcpAccessType.Page},
                new UserBranchAccessResult {Name = "تغییر اعتبار مشتری",Code = OcpDashboardPermissionCode.IPGModifyOcpCredit,PageUri = "/Ocp/CustomerCredits.aspx",AccessType = OcpAccessType.SubPage},
                new UserBranchAccessResult {Name = "ویرایش مشتری",Code = OcpDashboardPermissionCode.IPGEditOcpUser ,AccessType = OcpAccessType.Action},
                //2 below links have the same code and first one should be seperated
                new UserBranchAccessResult {Name = "اقساط در انتظار تصفیه بانک",Code = OcpDashboardPermissionCode.IPGSettleOcpInstallments ,AccessType = OcpAccessType.Page, PageUri="/Ocp/FailedInstallmentsReportOcp.aspx"}, // incomplete page
                new UserBranchAccessResult {Name = "مشاهده فاکتور ها", Code = OcpDashboardPermissionCode.IPGViewOcpInvoices,AccessType = OcpAccessType.Page, PageUri="/Ocp/Invoices.aspx"}, // incomplete page
                new UserBranchAccessResult {Name = "مشاهده کارمزد اقساط", Code = OcpDashboardPermissionCode.IPGOcpViewCommision,AccessType = OcpAccessType.Action}
            };

            return allAccessListPlusMeta;
        }

        //todo:importnat
        //public bool VerifySignature()
        //{
        //    //if (string.IsNullOrEmpty(Signature))
        //    //    throw new Exception("Empty signature");
        //    //var res = IPG.Common.Cryptography.CheckCoreSignature(CreateValidationData(), this.Signature);
        //    //return res.IsSuccess;
        //    return true;
        //}


        private string CreateValidationData()
        {
            string dataToSign = branchCode + "#" + userName + "#" + LoginDate + "#" + password;
            return dataToSign;
        }
    }

    public enum OcpAccessType
    {
        Page,
        Action,
        SubPage
    }

    public static class OcpDashboardPermissionCode
    {
        public const string IPGAddOcpUser = "IPG.AddOcpUser";
        public const string IPGViewOcpCustomers = "IPG.ViewOcpCustomers";
        public const string IPGViewOcpTransactions = "IPG.ViewOcpTransactions";
        public const string IPGModifyOcpCredit = "IPG.ModifyOcpCredit";
        public const string IPGEditOcpUser = "IPG.EditOcpUser";
        public const string IPGSettleOcpInstallments = "IPG.SettleOcpInstallments";
        public const string IPGViewOcpInvoices = "IPG.ViewOcpInvoices";
        public const string IPGOcpViewCommision = "IPG.OcpViewCommision";

    }

}