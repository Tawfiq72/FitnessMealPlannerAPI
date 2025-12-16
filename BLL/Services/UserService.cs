using AutoMapper;
using BLL.DTOs;
using BLL.Helper;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class UserService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static UserDTO Create(UserDTO dto)
        {
            if (dto == null) return null;

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.");

            var email = dto.Email.Trim().ToLower();
            if (DataAccessFactory.User().Get(email) != null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.");

            var user = mapper.Map<User>(dto);
            user.Email = email;
            user.PasswordHash = HashPassHelper.GetMd5Hash(dto.Password);

            if (!Enum.IsDefined(typeof(GoalType), user.Goal))
                user.Goal = GoalType.Maintain;

            if (!Enum.IsDefined(typeof(ActivityLevel), user.ActivityLevel))
                user.ActivityLevel = ActivityLevel.Moderate;

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            var created = DataAccessFactory.User().Create(user);
            if (created == null) return null;

            return mapper.Map<UserDTO>(created);
        }

        public static UserDTO Update(UserDTO dto, int id)
        {
            var user = mapper.Map<User>(dto);

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = HashPassHelper.GetMd5Hash(dto.Password);

            var updatedUser = DataAccessFactory.User().Update(user, id);

            if (updatedUser == null) return null;
            return mapper.Map<UserDTO>(updatedUser);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.User().Delete(id);
        }

        public static UserDTO Get(int id)
        {
            var user = DataAccessFactory.User().Get(id);
            if (user == null) return null;
            return mapper.Map<UserDTO>(user);
        }

        public static List<UserDTO> GetAll()
        {
            var users = DataAccessFactory.User().Get();
            return mapper.Map<List<UserDTO>>(users);
        }

        public static UserDTO GetByEmail(string email)
        {
            var user = DataAccessFactory.User().Get(email);
            if (user == null) return null;
            return mapper.Map<UserDTO>(user);
        }

    }
}
