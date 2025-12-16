using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IMealRepo : IRepo<Meal, int, Meal>
    {
        List<Meal> Get();
        Meal Get(int id);
        Meal Create(Meal meal);
        bool Update(Meal meal, int id);
        bool Delete(int id);
    }
}
