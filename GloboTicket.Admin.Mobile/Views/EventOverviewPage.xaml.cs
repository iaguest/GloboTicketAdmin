using GloboTicket.Admin.Mobile.ViewModels;

namespace GloboTicket.Admin.Mobile.Views;

public partial class EventOverviewPage : ContentPage
{
	public EventOverviewPage()
	{
		InitializeComponent();
		BindingContext = new EventListOverviewViewModel();
    }
}