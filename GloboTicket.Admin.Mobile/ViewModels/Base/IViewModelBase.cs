using CommunityToolkit.Mvvm.Input;

namespace GloboTicket.Admin.Mobile.ViewModels.Base
{
    public interface IViewModelBase
    {
        public IAsyncRelayCommand InitialiseAsyncCommand { get; }
    }
}