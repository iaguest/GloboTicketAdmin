using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.ViewModels.Base
{
    public partial class ViewModelBase : ObservableValidator, IViewModelBase
    {
        [ObservableProperty]
        private bool isLoading;

        public IAsyncRelayCommand InitialiseAsyncCommand { get; }

        public ViewModelBase()
        {
            InitialiseAsyncCommand = new AsyncRelayCommand(
                async () =>
                {
                    IsLoading = true;
                    await Loading(LoadAsync);
                    IsLoading = false;
                });
        }

        protected async Task Loading(Func<Task> unitOfWork)
        {
            await unitOfWork();
        }

        public virtual Task LoadAsync()
        {
            return Task.CompletedTask;
        }
    }
}
