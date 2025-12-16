using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IUserPreferenceRepo : IRepo<UserPreference, int, UserPreference>
    {
        UserPreference GetByUserId(int userId);
    }
}
