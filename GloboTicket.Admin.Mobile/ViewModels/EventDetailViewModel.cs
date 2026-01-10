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
    public class EventDetailViewModel : INotifyPropertyChanged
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
            CancelEventCommand = new Command(CancelEvent, CanCancelEvent);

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

        public event PropertyChangedEventHandler? PropertyChanged;

        public Guid Id
        {
            get => id;
            set
            {
                if (!value.Equals(id))
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (!value.Equals(name))
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Price
        {
            get => price;
            set
            {
                if (!value.Equals(price))
                {
                    price = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImageUrl
        {
            get => imageUrl;
            set
            {
                if (!value.Equals(imageUrl))
                {
                    imageUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        public EventStatusEnum EventStatus
        {
            get => eventStatus; set
            {
                if (!value.Equals(eventStatus))
                {
                    eventStatus = value;
                    OnPropertyChanged();
                    ((Command)CancelEventCommand).ChangeCanExecute();
                }
            }
        }

        public DateTime Date
        {
            get => date;
            set
            {
                if (!value.Equals(date))
                {
                    date = value;
                    OnPropertyChanged();
                    ((Command)CancelEventCommand).ChangeCanExecute();
                }
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (!value.Equals(description))
                {
                    description = value;
                    OnPropertyChanged();
                }
            }
        }

        public List<string> Artists
        {
            get => artists;
            set
            {
                if (!value.Equals(artists))
                {
                    artists = value;
                    OnPropertyChanged();
                }
            }
        }

        public CategoryViewModel Category
        {
            get => category; set
            {
                if (!value.Equals(category))
                {
                    category = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool showLargerImage;

        public bool ShowLargerImage
        {
            get { return showLargerImage; }
            set
            {
                if (value != showLargerImage)
                {
                    showLargerImage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ShowThumbnailImage));
                }
            }
        }

        public bool ShowThumbnailImage => !ShowLargerImage;

        public ICommand CancelEventCommand { get; }

        public void OnPropertyChanged([CallerMemberName]string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool CanCancelEvent() =>
            EventStatus != EventStatusEnum.Cancelled && Date.AddHours(-4) > DateTime.Now;

        private void CancelEvent() => EventStatus = EventStatusEnum.Cancelled;
    }
}
