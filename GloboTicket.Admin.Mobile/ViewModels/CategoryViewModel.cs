using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public class CategoryViewModel : ObservableObject
    {
        private Guid id;
        private string name = default!;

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
    }
}
