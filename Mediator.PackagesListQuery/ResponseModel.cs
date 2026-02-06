using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.PackagesListQuery
{
    public class ResponseModel
    {
        public string ErrorMsg { get; set; }
        public string Message { get; set; }
        public string Result { get; set; }
        public List<InternetPackageViewModel> PackageList { get; set; }
    }
    public class InternetPackageViewModel
    {
        public string PACKAGE_TYPE { get; set; }
        public string PACKAGE_DESC { get; set; }
        public string PACKAGE_COST { get; set; }
        public string Systems { get; set; }
        public string SystemName { get; set; }
        public string Daily_Capacity { get; set; }
        public string Nightly_Capacity { get; set; }
        public string Period { get; set; }
        public string Other_privilege { get; set; }
        public string Name { get; set; }
        public string IsSpecial { get; set; }
        public string Bestseller { get; set; }
        public string IsNew { get; set; }
    }
}
