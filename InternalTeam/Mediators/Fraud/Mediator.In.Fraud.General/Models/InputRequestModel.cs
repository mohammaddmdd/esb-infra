namespace Mediator.In.Fraud.General.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {

        public string Take { get; set; }

        public string Skip { get; set; }

        public string ConstraintId { get; set; }

        public string FdmActor { get; set; }
    }

    public enum RequestType
    {
        GetDocuments = 1,
        GetConstraints = 2,
        GetConstraint = 3,
        RegisterConstraint = 4,
        EnableConstraint = 5,
        DisableConstraint = 6,
        EditConstraint = 7
    }
}
