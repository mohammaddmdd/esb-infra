using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IMediatorExceptionFactory
    {
        EntityNotFoundException MediatorNotFound(Guid mediatorId);
        EntityException DuplicateMediator(string mediatorName);
        InvalidDeleteEntityException InvalidMediatorDelete(string mediatorName, Guid mediatorId);
        Exception InvalidFile();
        void ErrorInTransferMediatorFile(Exception ex);
        Exception InsertOrUpdateMediatorError(string nameSpace, Guid id);
    }
}