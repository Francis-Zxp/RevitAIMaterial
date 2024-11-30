using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RevitAIMaterial.UI.ViewModels.Base
{
    /// <summary>
    /// 所有ViewModel的基类，提供属性更改通知功能
    /// </summary>
    public abstract class ViewModelBase : ObservableObject
    {
        /// <summary>
        /// 标识ViewModel是否正在加载数据
        /// </summary>
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// 错误消息
        /// </summary>
        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        /// <summary>
        /// 成功消息
        /// </summary>
        private string _successMessage;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        /// <summary>
        /// 设置错误状态和消息
        /// </summary>
        protected virtual void SetError(string message)
        {
            ErrorMessage = message;
            SuccessMessage = null;
        }

        /// <summary>
        /// 设置成功消息
        /// </summary>
        protected virtual void SetSuccess(string message)
        {
            SuccessMessage = message;
            ErrorMessage = null;
        }

        /// <summary>
        /// 设置加载状态
        /// </summary>
        protected virtual void SetLoading(bool isLoading)
        {
            IsLoading = isLoading;
            if (isLoading)
            {
                ErrorMessage = null;
                SuccessMessage = null;
            }
        }
    }
}
