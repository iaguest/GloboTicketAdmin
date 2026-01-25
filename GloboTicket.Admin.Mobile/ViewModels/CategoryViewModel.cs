using CommunityToolkit.Mvvm.ComponentModel;

namespace GloboTicket.Admin.Mobile.ViewModels
{
    public partial class CategoryViewModel : ObservableObject
    {
        [ObservableProperty]
        private Guid id;

        [ObservableProperty]
        private string name = default!;

        public bool Equals(CategoryViewModel? other)
        {
            if (other is null)
            {
                return false;
            }

            return Id.Equals(other.Id);
        }
    }
}
