using AutoMapper;
using BLL.DTOs;
using BLL.Helper;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class MealService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static List<MealDTO> GetAll()
        {
            var data = DataAccessFactory.Meal().Get();
            return mapper.Map<List<MealDTO>>(data);
        }

        public static MealDTO GetById(int id)
        {
            var meal = DataAccessFactory.Meal().Get(id);
            if (meal == null) return null;
            return mapper.Map<MealDTO>(meal);

        }

        public static MealDTO Create(MealDTO meal)
        {
            var entity = mapper.Map<Meal>(meal);
            var created = DataAccessFactory.Meal().Create(entity);
            return mapper.Map<MealDTO>(created);
        }

        public static bool Update(int id, MealDTO meal)
        {
            var entity = mapper.Map<Meal>(meal);
            return DataAccessFactory.Meal().Update(entity, id);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.Meal().Delete(id);
        }
    }
}
