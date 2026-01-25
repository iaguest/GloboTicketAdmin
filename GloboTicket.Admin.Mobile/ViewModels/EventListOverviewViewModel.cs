using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GloboTicket.Admin.Mobile.Messages;
using GloboTicket.Admin.Mobile.Models;
using GloboTicket.Admin.Mobile.Services;
using GloboTicket.Admin.Mobile.ViewModels.Base;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public partial class EventListOverviewViewModel : ViewModelBase,
        IRecipient<EventAddedOrChangedMessage>, IRecipient<EventDeletedMessage>
    {
        [ObservableProperty]
        private ObservableCollection<EventListItemViewModel> events = new();

        [ObservableProperty]
        private EventListItemViewModel? selectedEvent;

        private IEventService _eventService;
        private INavigationService _navigationService;

        public EventListOverviewViewModel(
            IEventService eventService,
            INavigationService navigationService)
        {
            _eventService = eventService;
            _navigationService = navigationService;

            WeakReferenceMessenger.Default.Register<EventAddedOrChangedMessage>(this);
            WeakReferenceMessenger.Default.Register<EventDeletedMessage>(this);
        }

        public override async Task LoadAsync()
        {
            if (events.Count == 0)
            {
                await Loading(GetEvents);
            }
        }

        private async Task GetEvents()
        {
            List<EventModel> events = await _eventService.GetEvents();
            List<EventListItemViewModel> listItems = new();
            foreach(var @event in events)
            {
                listItems.Add(MapEventModelToEventListItemViewModel(@event));
            }

            Events.Clear();
            Events = listItems.ToObservableCollection();
        }

        private EventListItemViewModel MapEventModelToEventListItemViewModel(EventModel @event)
        {
            var category = new CategoryViewModel
            {
                Id = @event.Category.Id,
                Name = @event.Category.Name,
            };

            return new EventListItemViewModel(
                @event.Id,
                @event.Name,
                @event.Price,
                @event.Date,
                @event.Artists,
                (EventStatusEnum)@event.Status,
                @event.ImageUrl,
                category);
        }

        [RelayCommand]
        private async Task NavigateToSelectedDetail()
        {
            if (SelectedEvent is not null)
            {
                await _navigationService.GoToEventDetail(SelectedEvent.Id);
                SelectedEvent = null;
            }
        }

        [RelayCommand]
        private async Task NavigateToAddEvent()
        {
            await _navigationService.GoToAddEvent();
        }

        public async void Receive(EventAddedOrChangedMessage message)
        {
            Events.Clear();
            await GetEvents();
        }

        public void Receive(EventDeletedMessage message)
        {
            var deletedEvent = Events.FirstOrDefault(e => e.Id == message.EventId);
            if (deletedEvent is not null)
            {
                Events.Remove(deletedEvent);
            }
        }
    }
}
