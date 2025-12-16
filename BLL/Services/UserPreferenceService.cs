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
    public class UserPreferenceService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static UserPreferenceDTO GetByUserId(int userId)
        {
            var data = DataAccessFactory.UserPref().GetByUserId(userId);
            if (data == null) return null;
            return MapperHelper.GetMapper().Map<UserPreferenceDTO>(data);
        }

        public static UserPreferenceDTO Update(int id, UserPreferenceDTO dto)
        {
            var existing = DataAccessFactory.UserPref().Get(id);
            if (existing == null) return null;

            dto.UserId = id;


            var model = mapper.Map<UserPreference>(dto);
            var updated = DataAccessFactory.UserPref().Update(model,existing.UserId);
            return mapper.Map<UserPreferenceDTO>(updated);
        }
    }
}
