using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GloboTicket.Admin.Mobile.Services
{
    public interface INavigationService
    {
        Task GoToEventDetail(Guid id);
    }
}
