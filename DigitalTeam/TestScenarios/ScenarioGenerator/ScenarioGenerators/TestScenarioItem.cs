namespace ScenarioGenerator.ScenarioGenerators
{
    public class TestScenarioItem
    {
        public string PropertyName { get; set; }

        public ScenarioTypes ScenarioType { get; set; }

        public string RsCode { get; set; }

        public string PropertySummary { get; set; }

        public string MediatorName { get; set; }

        public string PropertyInvalidValue { get; set; }

        public bool IsSuccess { get; set; }

        public string ErrorListCode { get; set; }

        public string ParamPath { get; set; }

        public string ParamName { get; set; }
    }
}