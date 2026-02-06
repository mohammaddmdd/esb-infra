using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using Microsoft.EntityFrameworkCore;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.JobBases.LogicProcessors;
using BTM.Domain.HearBeats;
using Serilog.Context;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment
{
    public class NodeActivatorLogicProcessor : ServiceLogicProcessorTemplateMethod<MultiNodeActivatorOptions>
    {
        #region properties & constructors
        private readonly ILogger<NodeActivatorLogicProcessor> _logger;
        private readonly Options _options;
        private readonly TransactionsContext _context;
        private readonly ICurrentNodeStateHolder _currentNodeStateHolder;
        private readonly NodeActiveRetainer _nodeActiveRetainer;

        public NodeActivatorLogicProcessor(ILogger<NodeActivatorLogicProcessor> logger, Options options,
            TransactionsContext context, ICurrentNodeStateHolder currentNodeStateHolder, NodeActiveRetainer nodeActiveRetainer)
        {
            _logger = logger;
            _options = options;
            _context = context;
            _currentNodeStateHolder = currentNodeStateHolder;
            _nodeActiveRetainer = nodeActiveRetainer;
        }

        #endregion

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", $"NodeActivatorJob"))
            {
                //LogCurrentNodeState();
                if (!_currentNodeStateHolder.IsNodeActive())
                    await TryToRegisterThisNodAsActiveNodeAsync();
            }

        }

        #region private methods

        private void LogCurrentNodeState()
        {
            var nodeState = _currentNodeStateHolder.IsNodeActive() ? "active" : "deactive";
            _logger.LogInformation($"Node with id : {_currentNodeStateHolder.CurrentNodeId} is {nodeState}.");
        }

        private async Task TryToRegisterThisNodAsActiveNodeAsync()
        {

            try
            {
                //_logger.LogInformation($"Trying to Activate this node with id : {_currentNodeStateHolder.CurrentNodeId}");
                var registeredNode = await _context.HeartBeats.FirstOrDefaultAsync();

                if (ActiveNodeHasNotHeartBeatInAWhile(registeredNode))
                    await RegisterCurrentNodeAsActiveNodeAsync(registeredNode);
                //else
                //    _logger.LogInformation($"ActiveNode : {registeredNode.NodeId} has HeartBeat! Last Heaerbeat : {registeredNode.LastHearBeat}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in activating this node with id : {_currentNodeStateHolder.CurrentNodeId} - {ex.Message}");
            }
        }

        private bool ActiveNodeHasNotHeartBeatInAWhile(HeartBeat registeredNode)
        {
            return
                   _currentNodeStateHolder.CurrentNodeId == "DTMWV-ATST818/BTM" ||
                   registeredNode == null ||
                   registeredNode.LastHearBeat == null ||
                   registeredNode.LastHearBeat == DateTime.MinValue ||
                   LongTimePastOfLastHeartBeat(registeredNode);
        }

        private bool LongTimePastOfLastHeartBeat(HeartBeat registeredNode)
        {
            var subtractInMilliSeconds = DateTime.Now.Subtract(registeredNode.LastHearBeat.Value).TotalMilliseconds;
            if (subtractInMilliSeconds > _options.Job.MultiNode.NodeActivationInterval)
                return true;

            return false;
        }

        private async Task RegisterCurrentNodeAsActiveNodeAsync(HeartBeat heartBeat)
        {
            try
            {
                if (heartBeat == null)
                {
                    heartBeat = new HeartBeat()
                    {
                        LastHearBeat = DateTime.Now,
                        NodeId = _currentNodeStateHolder.CurrentNodeId
                    };
                    _context.HeartBeats.Add(heartBeat);
                }
                else
                {
                    heartBeat.NodeId = _currentNodeStateHolder.CurrentNodeId;
                    heartBeat.LastHearBeat = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                _currentNodeStateHolder.Activate();
                _nodeActiveRetainer.Start();
                _logger.LogDebug($"This node with id: {_currentNodeStateHolder.CurrentNodeId} registered as active node.");
            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogDebug("Another node registered itself as active node.");
            }
        }
        #endregion

    }
}
