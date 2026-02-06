namespace Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle.Shared
{
    public class ConstVariables
    {
        public const string SuccessQueryString = "text=hi&to=09122000000&from=Mrz";

        public const string SkipMediatorQueryString = "text=hi&to=09124000000&from=Mrz";

        public const string InvalidPropertyToQueryString = "text=hi&to=&from=Mrz";

        public const string InvalidPropertyFromQueryString = "text=hi&to=09122000000&from=";

        public const string InvalidPropertyTextQueryString = "text=&to=09122000000&from=Mrz";
    }
}
