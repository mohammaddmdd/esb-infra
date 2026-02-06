using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatternFinder
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btncore_Click(object sender, EventArgs e)
        {
            CoreUseCase coreUseCase = new CoreUseCase();
            coreUseCase.ShowDialog();
        }

        private void btncmsqueuerequest_Click(object sender, EventArgs e)
        {
            CMSQueueRequest cmsQueueRequest = new CMSQueueRequest();
            cmsQueueRequest.ShowDialog();
        }

        private void btncmsquerystrings_Click(object sender, EventArgs e)
        {
            CMSQueryStrings cMSQueryStrings = new CMSQueryStrings();
            cMSQueryStrings.ShowDialog();
        }

        private void btnacceptversion_Click(object sender, EventArgs e)
        {
            AcceptVersion acceptVersion = new AcceptVersion();
            acceptVersion.ShowDialog();
        }
    }
}
