using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Pichak.AcceptCheque.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels
{
    internal class RequestResponseBuilder
    {
        public OutputRequest CreateSuccessful(InputRequest request)
        {
            return new OutputRequest
            {
                accept = request.Accept,
                acceptDate = request.AcceptDate,
                acceptDescription = request.AcceptDescription,
                acceptor = new PichakAcceptor
                {
                    idCode = request.Acceptor.IdCode,
                    idType = request.Acceptor.IdType,
                    shahabId = request.Acceptor.ShahabId
                },
                acceptorAgent = new PichakAcceptorAgent
                {
                    idCode = request.AcceptorAgent.IdCode,
                    idType = request.AcceptorAgent.IdType,
                    shahabId = request.AcceptorAgent.ShahabId
                },
                sayadId = request.SayadId,
            };
        }
    }
}
