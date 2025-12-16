using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IReminderRepo :IRepo<Reminder,int,Reminder>
    {
        bool MarkLatestAsSentForUser(int userid);
        List<Reminder> GetPendingReminders(DateTime currentTime);
        List<Reminder> GetByUser(int userId);
    }
}
