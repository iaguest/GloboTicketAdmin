using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.Services
{
    public class NavigationService : INavigationService
    {
        public Task GoToEventDetail(Guid id)
        {
            var parameters = new Dictionary<string, object>
            {
                { "EventId", id }
            };
            return Shell.Current.GoToAsync("event", parameters);
        }
    }
}
