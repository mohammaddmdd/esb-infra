namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Models.SubModels
{
    public class ResultData
    {
        public long? ReqID { get; set; }
        public string PIDNo { get; set; }
        public string PFName { get; set; }
        public string PLName { get; set; }
        public string PFather { get; set; }
        public string PBrNo { get; set; }
        public string PBrDT { get; set; }
        public string PBrLoc { get; set; }
        public decimal? PBrLocFertRate { get; set; }
        public string ZipCD { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public string TelNo { get; set; }
        public string MobileNo { get; set; }
        public string CIDNo { get; set; }
        public string CFName { get; set; }
        public string CLName { get; set; }
        public string CFather { get; set; }
        public string CBrNo { get; set; }
        public string CBrDT { get; set; }
        public string CBrLoc { get; set; }
        public decimal? CBrLocFertRate { get; set; }
        public string CGender { get; set; }
        public int? ChildNo { get; set; }
        public string StateCD { get; set; }
        public string StateName { get; set; }
        public string CityCD { get; set; }
        public string CityName { get; set; }
        public string BnkCD { get; set; }
        public string BnkName { get; set; }
        public string SuggShb { get; set; }
        public string ShbCD { get; set; }
        public string ShbDate { get; set; }
        public string ShbReceptionDT { get; set; }
        public string DocCompleteDT { get; set; }
        public int? Hezanat { get; set; }
        public int? Status { get; set; }
        public string Rejects { get; set; }
        public string GhrDT { get; set; }
        public long? Amount { get; set; }
        public string Message { get; set; }
        public string ModifyDT { get; set; }
        public string RegionCD { get; set; }
        public string TraceCD { get; set; }
        public string CDate { get; set; }
        public string CTime { get; set; }

        public static ResultData Set(GetCustomerInfoByIDNoVCResult response)
        {
            if (response is null) return null;

            return new ResultData
            {
                Address = response.Address,
                Amount = response.Amount,
                BnkCD = response.BnkCD,
                BnkName = response.BnkName,
                CBrDT = response.CBrDT,
                CBrLoc = response.CBrLoc,
                CBrLocFertRate = response.CBrLocFertRate,
                CBrNo = response.CBrNo,
                CDate = response.CDate,
                CTime = response.CTime,
                CFather = response.CFather,
                CFName = response.CFName,
                CGender = response.CGender,
                ChildNo = response.ChildNo,
                CIDNo = response.CIDNo,
                CityCD = response.CityCD,
                CityName = response.CityName,
                CLName = response.CLName,
                Description = response.Description,
                DocCompleteDT = response.DocCompleteDT,
                GhrDT = response.GhrDT,
                Hezanat = response.Hezanat,
                Message = response.ErrorMsg,
                MobileNo = response.MobileNo,
                ModifyDT = response.ModifyDT,
                PBrDT = response.PBrDT,
                PBrLoc = response.PBrLoc,
                PBrLocFertRate = response.PBrLocFertRate,
                PBrNo = response.PBrNo,
                PFather = response.PFather,
                PFName = response.PFName,
                PIDNo = response.PIDNo,
                PLName = response.PLName,
                RegionCD = response.RegionCD,
                Rejects = response.Rejects,
                ReqID = response.ReqID,
                ShbCD = response.ShbCD,
                ShbDate = response.ShbDate,
                ShbReceptionDT = response.ShbReceptionDT,
                StateCD = response.StateCD,
                StateName = response.StateName,
                Status = response.Status,
                SuggShb = response.SuggShb,
                TelNo = response.TelNo,
                TraceCD = response.TraceCD,
                ZipCD = response.ZipCD
            };
        }
    }
}
