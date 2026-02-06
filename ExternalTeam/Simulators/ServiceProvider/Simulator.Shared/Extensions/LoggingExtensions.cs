using Microsoft.Extensions.Logging;
using System;

namespace Simulator.Shared.Extensions
{
    public static class MediatorLoggingExtensions
    {
        private static readonly Action<ILogger, string, Exception> _simulatorInputContent;
        private static readonly Action<ILogger, string, Exception> _simulatedContent;
        private static readonly Action<ILogger, string, Exception> _simulatorOutputResponse;
        private static readonly Action<ILogger, string, Exception, Exception> _simulatorCatch;
        private static readonly Action<ILogger, object, Exception> _entityPersistence;
        private static readonly Action<ILogger, string, Exception, Exception> _entityPersistenceCatch;


        //private static readonly Action<ILogger, string, Exception> _mediatorInputContent;
        //private static readonly Action<ILogger, string, Exception> _mediatorOutFlowEndPointResponse;
        //private static readonly Action<ILogger, string, Exception, Exception> _mediatorInFlowCatch;
        //private static readonly Action<ILogger, string, Exception> _mediatorInFlowData;
        //private static readonly Action<ILogger, string, Exception> _mediatorOutFlowData;
        //private static readonly Action<ILogger, string, Exception, Exception> _mediatorOutFlowCatch;
        //private static readonly Action<ILogger, object, Exception> _mediatorEntityPersisted;
        //private static readonly Action<ILogger, string, Exception> _mediatorDispatcherMessageContent;
        //private static readonly Action<ILogger, string, Exception> _transactionStateChanged;
        //private static readonly Action<ILogger, string, Exception, Exception> _manageQueueException;
        //private static readonly Action<ILogger, string, Exception> _manageQueueInfo;
        //private static readonly Action<ILogger, string, Exception> _duplicateTransactionDetails;
        //private static readonly Action<ILogger, string, Exception> _invalidInputValues;
        //private static readonly Action<ILogger, string, Exception> _accessDeniedForCurrentAccount;

        private static int _prefixEventId = 2000;

        static MediatorLoggingExtensions()
        {
            _simulatorInputContent = LoggerMessage.Define<string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 1, "SimulatorInputContent"),
               "Simulator input Content: {SimulatorInputContent}.");

            _simulatedContent = LoggerMessage.Define<string>(
              LogLevel.Information,
              new EventId(_prefixEventId + 1, "SimulatedContent"),
              "Simulated Content: {SimulatedContent}.");

            _simulatorOutputResponse = LoggerMessage.Define<string>(
              LogLevel.Information,
              new EventId(_prefixEventId + 1, "SimulatorOutputResponse"),
              "Simulator output Response: {SimulatorOutputResponse}.");

            _simulatorCatch = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 6, "SimulatorCatch"),
                "Simulator Catch: {SimulatorCatch}."
                + "**exception occured: {@Exception}");

            _entityPersistence = LoggerMessage.Define<object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 2, "EntityPersistence"),
                "Simulator Entity Persistence: {@Entity}.");

            _entityPersistenceCatch = LoggerMessage.Define<string, Exception>(
               LogLevel.Error,
               new EventId(_prefixEventId + 6, "EntityCatch"),
               "Entity Persisitence Catch: {EntityCatch}."
               + "**exception occured: {@Exception}");

            //_mediatorDispatcherMessageContent = LoggerMessage.Define<string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 3, "MediatorDispatcherMessageContent"),
            //    "Mediator Dispatcher Message Content: {MediatorDispatcherMessageContent}.");

            //_transactionStateChanged = LoggerMessage.Define<string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 4, "TransactionStateChanged"),
            //    "Transaction State Changed: {TransactionState}.");

            //_mediatorOutFlowEndPointResponse = LoggerMessage.Define<string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 5, "MediatorOutFlowEndPointResponse"),
            //    "Mediator OutFlow EndPointResponse: {MediatorOutFlowEndPointResponse}.");

            //_mediatorInFlowCatch = LoggerMessage.Define<string, Exception>(
            //    LogLevel.Error,
            //    new EventId(_prefixEventId + 6, "MediatorInFlowCatch"),
            //    "Mediator InFlow Catch: {MediatorInFlowCatch}."
            //    + "**exception occured: {@Exception}");

            //_mediatorOutFlowCatch = LoggerMessage.Define<string, Exception>(
            //    LogLevel.Error,
            //    new EventId(_prefixEventId + 7, "MediatorOutFlowCatch"),
            //    "Mediator OutFlow Catch: {MediatorOutFlowCatch}."
            //    + "**exception occured: {@Exception}");

            //_mediatorInFlowData = LoggerMessage.Define<string>(
            //LogLevel.Information,
            //new EventId(_prefixEventId + 8, "MediatorInFlowData"),
            //"Mediator InFlow Data: {MediatorInFlowData}.");

            //_mediatorOutFlowData = LoggerMessage.Define<string>(
            //LogLevel.Information,
            //new EventId(_prefixEventId + 9, "MediatorOutFlowData"),
            //"Mediator OutFlow Data: {MediatorOutFlowData}.");

            //_manageQueueException = LoggerMessage.Define<string, Exception>(
            //   LogLevel.Error,
            //   new EventId(_prefixEventId + 11, "ManageQueueException"),
            //   "Manage Queue Final Exception:{ExceptionMessage}"
            //   + "exception occured: {@Exception}");

            //_manageQueueInfo = LoggerMessage.Define<string>(
            //  LogLevel.Debug,
            //  new EventId(_prefixEventId + 12, "Queue Information"),
            //  "Queue Information:{ManageQueueInfo}");

            //_duplicateTransactionDetails = LoggerMessage.Define<string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 13, "DuplicateTransactionDetails"),
            //    "Duplicate Transaction Details:{TransactionDetails}");

            //_invalidInputValues = LoggerMessage.Define<string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 14, "InvalidInputValues"),
            //    "Invalid Input Values:{InputValue}");


            //_accessDeniedForCurrentAccount = LoggerMessage.Define<string>(
            //    LogLevel.Warning,
            //    new EventId(_prefixEventId + 15, "AccessDeniedForCurrentAccount"),
            //    "Access Denied For Current Account:{AccountNumber}");
        }

        public static void SimulatorInputContent(this ILogger logger, string simulatorInputContent)
        {
            _simulatorInputContent(logger, simulatorInputContent, null);
        }

        public static void SimulatedContent(this ILogger logger, string simulatedContent)
        {
            _simulatedContent(logger, simulatedContent, null);
        }

        public static void SimulatorOutputResponse(this ILogger logger, string simulatorOutputResponse)
        {
            _simulatorOutputResponse(logger, simulatorOutputResponse, null);
        }

        public static void SimulatorCatch(this ILogger logger, string simulatorCatch, Exception ex = null, Exception _exception = null)
        {
            _simulatorCatch(logger, simulatorCatch, ex, _exception);
        }

        public static void SimulatorEntityPersistence(this ILogger logger, object entity)
        {
            _entityPersistence(logger, entity, null);
        }

        public static void EntityPersistenceCatch(this ILogger logger, string enitytCatch, Exception ex = null, Exception _exception = null)
        {
            _entityPersistenceCatch(logger, enitytCatch, ex, _exception);
        }

        //public static void MediatorInputContent(this ILogger logger, string mediatorInputContent)
        //{
        //    _mediatorInputContent(logger, mediatorInputContent, null);
        //}
        //public static void MediatorOutFlowEndPointResponse(this ILogger logger, string mediatorOutFlowEndPointResponse)
        //{
        //    _mediatorOutFlowEndPointResponse(logger, mediatorOutFlowEndPointResponse, null);
        //}
        //public static void MediatorInFlowCatch(this ILogger logger, string mediatorInFlowCatch, Exception ex = null, Exception _exception = null)
        //{
        //    _mediatorInFlowCatch(logger, mediatorInFlowCatch, ex, _exception);
        //}
        //public static void MediatorInFlowData(this ILogger logger, string mediatorInFlowData)
        //{
        //    _mediatorInFlowData(logger, mediatorInFlowData, null);
        //}
        //public static void MediatorOutFlowData(this ILogger logger, string mediatorOutFlowData)
        //{
        //    _mediatorOutFlowData(logger, mediatorOutFlowData, null);
        //}
        //public static void MediatorOutFlowCatch(this ILogger logger, string mediatorOutFlowCatch, Exception ex = null, Exception _exception = null)
        //{
        //    _mediatorOutFlowCatch(logger, mediatorOutFlowCatch, ex, _exception);
        //}
        //public static void MediatorEntityPersisted(this ILogger logger, object mediatorEntity)
        //{
        //    _mediatorEntityPersisted(logger, mediatorEntity, null);
        //}
        //public static void MediatorDispatcherMessageContent(this ILogger logger, string mediatorDispatcherMessageContent)
        //{
        //    _mediatorDispatcherMessageContent(logger, mediatorDispatcherMessageContent, null);
        //}
        //public static void TransactionStateChanged(this ILogger logger, string transactionState)
        //{
        //    _transactionStateChanged(logger, transactionState, null);
        //}

        //public static void ManageQueueException(this ILogger logger, string exceptionMessage, Exception ex = null, Exception _exception = null)
        //{
        //    _manageQueueException(logger, exceptionMessage, ex, _exception);
        //}

        //public static void ManageQueueInfo(this ILogger logger, string queueInfo)
        //{
        //    _manageQueueInfo(logger, queueInfo, null);
        //}

        //public static void DuplicateTransactionDetails(this ILogger logger, string transactionDetails)
        //{
        //    _duplicateTransactionDetails(logger, transactionDetails, null);
        //}


        //public static void AccessDeniedForCurrentAccount(this ILogger logger, string accountNumber)
        //{
        //    _accessDeniedForCurrentAccount(logger, accountNumber, null);
        //}
    }
}
