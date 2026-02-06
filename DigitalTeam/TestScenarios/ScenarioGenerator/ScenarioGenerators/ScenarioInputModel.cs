using System.ComponentModel.DataAnnotations;

namespace ScenarioGenerator.ScenarioGenerators
{
    public class ScenarioInputModel
    {
        public string DevelopReview { get; set; }

        [Required]
        public string Writer { get; set; }

        public string TestReview { get; set; }

        public string ServiceName { get; set; }

        [Required]
        public string Tags { get; set; }

        [Required]
        public string MediatorNamespace { get; set; }

        [Required]
        public bool HasSuccessConditions { get; set; }

        public string SuccessConditions { get; set; }

        public string SuccessConditionValues { get; set; }
    }
}