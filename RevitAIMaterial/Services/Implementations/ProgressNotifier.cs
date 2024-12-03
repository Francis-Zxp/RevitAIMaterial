using RevitAIMaterial.Services.Interfaces;
using System;

namespace RevitAIMaterial.Services.Implementations
{
    public class ProgressNotifier : IProgressNotifier
    {
        public event EventHandler<ProgressEventArgs>? ProgressUpdated;

        public void UpdateProgress(int progress, string message)
        {
            ProgressUpdated?.Invoke(this, new ProgressEventArgs(progress, message));
        }
    }
}
