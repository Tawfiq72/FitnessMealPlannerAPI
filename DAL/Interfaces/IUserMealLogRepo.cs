using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IUserMealLogRepo : IRepo<UserMealLog, int, UserMealLog>
    {
        // Get all logs for a user
        List<UserMealLog> GetByUser(int userId);

        // Get logs for a user in a date range (inclusive)
        List<UserMealLog> GetByDateRange(int userId, DateTime start, DateTime end);

        // Convenience: get logs for a specific date
        List<UserMealLog> GetByDate(int userId, DateTime date);
    }
}
