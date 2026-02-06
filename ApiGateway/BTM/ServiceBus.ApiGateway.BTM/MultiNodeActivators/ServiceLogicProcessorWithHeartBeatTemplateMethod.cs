using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.LogicProcessors;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using System;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public abstract class ServiceLogicProcessorWithHeartBeatTemplateMethod<T, TLogicProcessor> : ServiceLogicProcessorTemplateMethod<T>
                                                                where T : IJobOptions
                                                                where TLogicProcessor : IServiceLogicProcessor<T>
    {
        private readonly NodeActiveRetainer _nodeActiveRetainer;
        protected readonly ILogger<TLogicProcessor> Logger;
        protected readonly TransactionsContext DataContext;
        protected readonly IActiveMqHandler ActiveMqHandler;

        protected ServiceLogicProcessorWithHeartBeatTemplateMethod(TransactionsContext dataContext, NodeActiveRetainer nodeActiveRetainer,
            ILogger<TLogicProcessor> logger, IActiveMqHandler activeMqHandler)
        {
            DataContext = dataContext;
            //DataContext.SavedChanges += new EventHandler<SavedChangesEventArgs>(OnContextAfterSuccessfullySavedChanges<SavedChangesEventArgs>);
            _nodeActiveRetainer = nodeActiveRetainer;
            Logger = logger;
            ActiveMqHandler = activeMqHandler;
        }


        //private void OnContextAfterSuccessfullySavedChanges<SavedChangesEventArgs>(object sender, EventArgs e)
        //{
        //    _nodeActiveRetainer.BeatAHeartBeat();
        //}
    }
}