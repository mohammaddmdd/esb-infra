using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class ObjectStateResponseTest
    {        
        public string Code { get; set; }       
        public string StateType { get; set; }        
        public string Title { get; set; }

        public static ObjectStateResponseTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ObjectStateResponseTest
            {
                Code = response.TheCCompany.TheObjectState.Code,
                StateType = response.TheCCompany.TheObjectState.StateType,
                Title = response.TheCCompany.TheObjectState.Title
            };
        }
    }

    public class ObjectStateResultTest
    {       
        public string Code { get; set; }        
        public string StateType { get; set; }        
        public string Title { get; set; }

        public static ObjectStateResultTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ObjectStateResultTest
            {
                Code = response.TheCCompany.TheObjectState.Code,
                StateType = response.TheCCompany.TheObjectState.StateType,
                Title = response.TheCCompany.TheObjectState.Title
            };
        }
    }
}
