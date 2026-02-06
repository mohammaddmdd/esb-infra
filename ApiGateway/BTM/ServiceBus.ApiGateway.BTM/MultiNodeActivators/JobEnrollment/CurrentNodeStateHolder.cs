using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment.Nodestates;
using System.Diagnostics;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment
{
    public class CurrentNodeStateHolder : ICurrentNodeStateHolder
    {
        private List<INodeJob> _jobs = new List<INodeJob>();
        public NodeActivationState NodeState { get; private set; }
        public string CurrentNodeId { get; private set; }

        public CurrentNodeStateHolder(IWebHostEnvironment hostEnvironment)
        {
            NodeState ??= new DeactiveNodeState();

            //var nProcessID = Process.GetCurrentProcess().Id.ToString();
            CurrentNodeId = Environment.MachineName + "/" + hostEnvironment.ApplicationName.Split('.').LastOrDefault();

        }

        public void Register(INodeJob job)
        {
            if (_jobs.Contains(job))
                return;

            _jobs.Add(job);
        }

        public bool IsNodeActive()
        {
            return NodeState is ActiveNodeState;
        }

        public void Activate()
        {
            NodeState = NodeState.Activate(_jobs);
        }

        public void Deactivate()
        {
            NodeState = NodeState.Deactivate(_jobs);
        }
    }
}
