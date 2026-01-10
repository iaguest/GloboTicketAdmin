using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public class EventDetailViewModel : ObservableObject
    {
        private Guid id;
        private string name = default!;
        private double price;
        private string imageUrl = default!;
        private EventStatusEnum eventStatus;
        private DateTime date = DateTime.Now;
        private string description = default!;
        private List<string> artists = new();
        private CategoryViewModel category = new();

        public EventDetailViewModel()
        {
            CancelEventCommand = new RelayCommand(CancelEvent, CanCancelEvent);

            Id = Guid.Parse("EE272F8B-6096-4CB6-8625-BB4BB2D89E8B");
            Name = "John Egberts Live";
            Price = 65;
            ImageUrl = "https://lindseybroospluralsight.blob.core.windows.net/globoticket/images/banjo.jpg";
            EventStatus = EventStatusEnum.OnSale;
            Date = DateTime.Now.AddMonths(6);
            Description = "Join John for his farewell tour across 15 continents. John really needs no introduction since he has already mesmerized the world with his banjo.";
            Artists = new List<string> { "John Egbert", "Jane Egbert" };
            Category = new CategoryViewModel
            {
                Id = Guid.Parse("B0788D2F-8003-43C1-92A4-EDC76A7C5DDE"),
                Name = "Concert"
            };
        }

        public Guid Id
        {
            get => id;
            set => SetProperty(ref id, value);
        }

        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }

        public double Price
        {
            get => price;
            set => SetProperty(ref price, value);
        }

        public string ImageUrl
        {
            get => imageUrl;
            set => SetProperty(ref imageUrl, value);
        }

        public EventStatusEnum EventStatus
        {
            get => eventStatus;
            set
            {
                if (SetProperty(ref eventStatus, value))
                {
                    CancelEventCommand.NotifyCanExecuteChanged();
                }
             }
        }

        public DateTime Date
        {
            get => date;
            set => SetProperty(ref date, value);
        }

        public string Description
        {
            get => description;
            set => SetProperty(ref description, value);
        }

        public List<string> Artists
        {
            get => artists;
            set => SetProperty(ref artists, value);
        }

        public CategoryViewModel Category
        {
            get => category;
            set => SetProperty(ref category, value);
        }

        private bool showLargerImage;

        public bool ShowLargerImage
        {
            get { return showLargerImage; }
            set
            {
                if (SetProperty(ref showLargerImage, value))
                {
                    OnPropertyChanged(nameof(ShowThumbnailImage));
                }
            }
        }

        public bool ShowThumbnailImage => !ShowLargerImage;

        public IRelayCommand CancelEventCommand { get; }

           private bool CanCancelEvent() =>
            EventStatus != EventStatusEnum.Cancelled && Date.AddHours(-4) > DateTime.Now;

        private void CancelEvent() => EventStatus = EventStatusEnum.Cancelled;
    }
}
