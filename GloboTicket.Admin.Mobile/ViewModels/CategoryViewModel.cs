using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public class CategoryViewModel : INotifyPropertyChanged
    {
        private Guid id;
        private string name = default!;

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

        public void OnPropertyChanged([CallerMemberName]string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
