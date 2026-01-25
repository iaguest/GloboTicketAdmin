using GloboTicket.Admin.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.Services
{
    public interface INavigationService
    {
        Task GoBack();

        Task GoToAddEvent();

        Task GoToEditEvent(EventModel detailModel);

        Task GoToEventDetail(Guid id);

        Task GoToOverview();
    }
}
