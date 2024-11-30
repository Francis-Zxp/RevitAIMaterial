using System;

namespace RevitAIMaterial.Models
{
    public class ProgressEventArgs : EventArgs
    {
        public int Progress { get; }
        public string Message { get; }

        public ProgressEventArgs(int progress, string message)
        {
            Progress = progress;
            Message = message;
        }
    }
}
