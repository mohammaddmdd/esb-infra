using System;

namespace ServiceBus.ApiGateway.Core.Infra.Authentication
{
    public class AuthenticateResult
    {
        protected AuthenticateResult() { }
        
        public bool Succeeded => Ticket != null;
        
        public AuthenticationTicket Ticket { get; protected set; }

        public ClaimPrincipal Principal => Ticket?.Principal;

        public AuthenticationProperties Properties { get; protected set; }

        public System.Exception Failure { get; protected set; }

        public bool None { get; protected set; }

        public object ClientModel { get; protected set; }

        public static AuthenticateResult Success(AuthenticationTicket ticket, object clientModel)
        {
            if (ticket == null)
            {
                throw new ArgumentNullException(nameof(ticket));
            }
            return new AuthenticateResult() { Ticket = ticket, Properties = ticket.Properties, ClientModel = clientModel };
        }

        //===========================

        public static AuthenticateResult Fail(string failureMessage)
            => Fail(new System.Exception(failureMessage));

        public static AuthenticateResult Fail(string failureMessage, AuthenticationProperties properties)
            => Fail(new System.Exception(failureMessage), properties);

		//===================================
		public static AuthenticateResult Fail(System.Exception failure)
		{
			return new AuthenticateResult() { Failure = failure };
		}
		
		public static AuthenticateResult Fail(System.Exception failure, AuthenticationProperties properties)
		{
			return new AuthenticateResult() { Failure = failure, Properties = properties };
		}

		public static AuthenticateResult NoResult()
		{
			return new AuthenticateResult() { None = true };
		}

		//public static AuthenticateResult Success(AuthenticationTicket ticket)
		//{
		//    if (ticket == null)
		//    {
		//        throw new ArgumentNullException(nameof(ticket));
		//    }
		//    return new AuthenticateResult() { Ticket = ticket, Properties = ticket.Properties };
		//}
	}
}