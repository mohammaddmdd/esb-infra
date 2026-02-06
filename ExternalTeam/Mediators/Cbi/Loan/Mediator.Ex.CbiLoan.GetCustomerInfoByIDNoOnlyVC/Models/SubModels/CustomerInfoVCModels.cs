namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models.SubModels
{
    public class CustomerInfoVCResult
    {
        public string Amount;

        public string BnkCD;

        public string BnkName;

        public string CBrCityCD;

        public string CBrDT;

        public string CBrLoc;

        public string CBrLocFertRate;

        public string CBrNo;

        public string CBrStateCD;

        public string CFName;

        public string CGender;

        public string CIDNo;

        public string CLName;

        public string ChildNo;

        public string CityCD;

        public string CityName;

        public string Description;

        public string DocCompleteDT;

        public string Message;

        public string GhrDT;

        public string Hezanat;

        public string MobileNo;

        public string ModifyDT;

        public string PBrCityCD;

        public string PBrDT;

        public string PBrLoc;

        public string PBrLocFertRate;

        public string PBrNo;

        public string PBrStateCD;

        public string PFName;

        public string PFather;

        public string CFather;

        public string PIDNo;

        public string PLName;

        public string RegionCD;

        public string Rejects;

        public string ReqID;

        public string ShbCD;

        public string ShbDate;

        public string ShbReceptionDT;

        public string StateCD;

        public string StateName;

        public string Status;

        public string SuggShb;

        public string TelNo;

        public string TraceCD;

        public string ZipCD;

        public string Address;

        public string CDate;

        public string CTime;

        public static CustomerInfoVCResult Create(CustomerInfoVC customerInfo)
        {
            if (customerInfo is null)
                return null;

            return new CustomerInfoVCResult
            {
                Address = customerInfo.address,
                Amount = customerInfo.Amount,
                BnkCD = customerInfo.BnkCD,
                BnkName = customerInfo.BnkName,
                CBrCityCD = customerInfo.CBrCityCD,
                CBrDT = customerInfo.CBrDT,
                CBrLoc = customerInfo.CBrLoc,
                CBrLocFertRate = customerInfo.CBrLocFertRate,
                CBrNo = customerInfo.CBrNo,
                CBrStateCD = customerInfo.CBrStateCD,
                CFName = customerInfo.CFName,
                CGender = customerInfo.CGender,
                CIDNo = customerInfo.CIDNo,
                CLName = customerInfo.CLName,
                ChildNo = customerInfo.ChildNo,
                CityCD = customerInfo.CityCD,
                CityName = customerInfo.CityName,
                Description = customerInfo.Description,
                DocCompleteDT = customerInfo.DocCompleteDT,
                Message = customerInfo.ErrorMsg,
                GhrDT = customerInfo.GhrDT,
                Hezanat = customerInfo.Hezanat,
                MobileNo = customerInfo.MobileNo,
                ModifyDT = customerInfo.ModifyDT,
                PBrCityCD = customerInfo.PBrCityCD,
                PBrDT = customerInfo.PBrDT,
                PBrLoc = customerInfo.PBrLoc,
                PBrLocFertRate = customerInfo.PBrLocFertRate,
                PBrNo = customerInfo.PBrNo,
                PBrStateCD = customerInfo.PBrStateCD,
                PFName = customerInfo.PFName,
                PFather = customerInfo.PFather,
                CFather = customerInfo.CFather,
                PIDNo = customerInfo.PIDNo,
                PLName = customerInfo.PLName,
                RegionCD = customerInfo.RegionCD,
                Rejects = customerInfo.Rejects,
                ReqID = customerInfo.ReqID,
                ShbCD = customerInfo.ShbCD,
                ShbDate = customerInfo.ShbDate,
                ShbReceptionDT = customerInfo.ShbReceptionDT,
                StateCD = customerInfo.StateCD,
                StateName = customerInfo.StateName,
                Status = customerInfo.Status,
                SuggShb = customerInfo.SuggShb,
                TelNo = customerInfo.TelNo,
                TraceCD = customerInfo.TraceCD,
                ZipCD = customerInfo.ZipCD,
                CDate = customerInfo.cDate,
                CTime = customerInfo.cTime
            };
        }
    }
}
