using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models.SubModels
{
    public class ResultDataTest
    {
        public List<InternetPackageViewModelResultTest> PackageList { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null || response.PackageList == null || !response.PackageList.Any())
                return null;
            var internetPackages = new List<InternetPackageViewModelResultTest>();
            response.PackageList.ForEach(pkg =>
            {
                internetPackages.Add(InternetPackageViewModelResultTest.Create(pkg));
            });
            return new ResultDataTest { PackageList = internetPackages };
        }
    }
}
