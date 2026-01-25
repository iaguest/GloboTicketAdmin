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
        private INavigationService _navigationService;
        private IDialogService _dialogService;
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

        public EventDetailViewModel(
            IEventService eventService,
            INavigationService navigationService,
            IDialogService dialogService)
        {
            _eventService = eventService;
            _navigationService = navigationService;
            _dialogService = dialogService;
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

        private EventModel MapToEventModel(
            EventDetailViewModel eventDetailViewModel)
        {
            return new EventModel
            {
                Id = eventDetailViewModel.Id,
                Name = eventDetailViewModel.Name ?? string.Empty,
                Price = eventDetailViewModel.Price,
                ImageUrl = eventDetailViewModel.ImageUrl,
                Status = (EventStatusModel)eventDetailViewModel.EventStatus,
                Date = eventDetailViewModel.Date,
                Description = eventDetailViewModel.Description ?? string.Empty,
                Category = new CategoryModel
                {
                    Id = eventDetailViewModel.Category!.Id,
                    Name = eventDetailViewModel.Category.Name
                },
                Artists = eventDetailViewModel.Artists.ToList()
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

        [RelayCommand]
        private async Task NavigateToEditEvent()
        {
            var detailModel = MapToEventModel(this);
            await _navigationService.GoToEditEvent(detailModel);
        }

        [RelayCommand]
        private async Task DeleteEvent()
        {
            if (await _dialogService.Ask("Confirm Delete", "Are you sure you want to delete this event?"))
            {
                if (await _eventService.DeleteEvent(Id))
                {
                    WeakReferenceMessenger.Default.Send(new EventDeletedMessage(Id));
                    await _navigationService.GoToOverview();
                }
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
