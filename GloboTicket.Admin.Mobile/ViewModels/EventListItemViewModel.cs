using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using GloboTicket.Admin.Mobile.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public partial class EventListItemViewModel : ObservableObject, IRecipient<StatusChangedMessage>
    {
        [ObservableProperty]
        private Guid _id;

        [ObservableProperty]
        private string? _imageUrl;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private double _price;

        [ObservableProperty]
        private DateTime _date;

        [ObservableProperty]
        private EventStatusEnum _status;

        [ObservableProperty]
        private List<string> _artists;

        [ObservableProperty]
        private CategoryViewModel? _category;

        public EventListItemViewModel(
            Guid id,
            string name,
            double price,
            DateTime date,
            List<string> artists,
            EventStatusEnum status,
            string? imageUrl = null,
            CategoryViewModel? category = null)
        {
            Id = id;
            ImageUrl = imageUrl;
            Name = name;
            Price = price;
            Date = date;
            Artists = artists;
            Status = status;
            Category = category;

            WeakReferenceMessenger.Default.Register(this);
        }

        public void Receive(StatusChangedMessage message)
        {
            if (message.EventId == Id)
            {
                Status = message.Status;
            }
        }
    }
}
