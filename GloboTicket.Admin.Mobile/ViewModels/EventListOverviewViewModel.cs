using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using GloboTicket.Admin.Mobile.Models;
using GloboTicket.Admin.Mobile.Services;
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
    public partial class EventListOverviewViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<EventListItemViewModel> events = new();

        [ObservableProperty]
        private EventListItemViewModel? selectedEvent;

        private IEventService _eventService;

        public EventListOverviewViewModel(IEventService eventService)
        {
            _eventService = eventService;

            GetEvents();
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
    }
}
