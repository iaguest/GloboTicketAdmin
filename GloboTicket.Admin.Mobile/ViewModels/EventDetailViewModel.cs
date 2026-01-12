using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GloboTicket.Admin.Mobile.Models;
using GloboTicket.Admin.Mobile.Services;
using System.Collections.ObjectModel;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public partial class EventDetailViewModel : ObservableObject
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

        Id = Guid.Parse("{EE272F8B-6096-4CB6-8625-BB4BB2D89E8B}");
        GetEvent(Id);
    }

    private async void GetEvent(Guid id)
    {
        var @event = await _eventService.GetEvent(id);

        MapEventData(@event);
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
            };
        }
    }
}
