using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GloboTicket.Admin.Mobile.Messages;
using GloboTicket.Admin.Mobile.Models;
using GloboTicket.Admin.Mobile.Services;
using GloboTicket.Admin.Mobile.ViewModels.Base;
using System.Collections.ObjectModel;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public partial class EventDetailViewModel : ViewModelBase, IQueryAttributable
    {
        private IEventService _eventService;

        [ObservableProperty]
        private Guid id;

        [ObservableProperty]
        private string name = default!;

        [ObservableProperty]
        private double price;

        [ObservableProperty]
        private string imageUrl = default!;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CancelEventCommand))]
        private EventStatusEnum eventStatus;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CancelEventCommand))]
        private DateTime date = DateTime.Now;

        [ObservableProperty]
        private string description = default!;

        [ObservableProperty]
        private ObservableCollection<string> artists = new();

        [ObservableProperty]
        private CategoryViewModel category = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowThumbnailImage))]
        private bool showLargerImage;

        public bool ShowThumbnailImage => !ShowLargerImage;

    public EventDetailViewModel(IEventService eventService)
    {
        _eventService = eventService;
    }

    public override async Task LoadAsync()
    {
        await Loading(
            async () =>
            {
                if (Id != Guid.Empty)
                {
                    await GetEvent(Id);
                }
            });
    }

    private async Task GetEvent(Guid id)
    {
        //await Task.Delay(5000); // Simulate loading delay
        var @event = await _eventService.GetEvent(id);

        if ( @event != null)
        {
            MapEventData(@event);
        }
    }


    private void MapEventData(EventModel @event)
    {
        Id = @event.Id;
        Name = @event.Name;
        Price = @event.Price;
        ImageUrl = @event.ImageUrl;
        EventStatus = (EventStatusEnum)@event.Status;
        Date = @event.Date;
        Artists = @event.Artists.ToObservableCollection();
        Description = @event.Description;
        Category = new CategoryViewModel
        {
            Id = @event.Category.Id,
            Name = @event.Category.Name
        };
    }

        private bool CanCancelEvent() =>
            EventStatus != EventStatusEnum.Cancelled && Date.AddHours(-4) > DateTime.Now;

        [RelayCommand(CanExecute = nameof(CanCancelEvent))]
        private async Task CancelEvent()
        {
            if (await _eventService.UpdateStatus(Id, EventStatusModel.Cancelled))
            {
                EventStatus = EventStatusEnum.Cancelled;
                WeakReferenceMessenger.Default.Send(new StatusChangedMessage(Id, EventStatus));
            }
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            var eventId = query["EventId"].ToString();
            if (Guid.TryParse(eventId, out var selectedId))
            {
                Id = selectedId;
            }
        }
    }
}
