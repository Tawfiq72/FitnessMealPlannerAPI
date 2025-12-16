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
    public class ReminderService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static List<ReminderDTO> GetAll()
        {
            var data = DataAccessFactory.Reminder().Get();
            return mapper.Map<List<ReminderDTO>>(data);
        }

        public static List<ReminderDTO> GetByUser(int userId)
        {
            var data = DataAccessFactory.Reminder().GetByUser(userId);
            return mapper.Map<List<ReminderDTO>>(data);
        }

        public static ReminderDTO Get(int id)
        {
            var data = DataAccessFactory.Reminder().Get(id);
            return mapper.Map<ReminderDTO>(data);
        }

        public static ReminderDTO Create(ReminderDTO obj)
        {
            var reminder = mapper.Map<Reminder>(obj);
            var data = DataAccessFactory.Reminder().Create(reminder);
            return mapper.Map<ReminderDTO>(data);
        }

        public static bool MarkLatestAsSentForUser(int userId)
        {
            var result = DataAccessFactory.Reminder().MarkLatestAsSentForUser(userId);
            return result;
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.Reminder().Delete(id);
        }

        public static List<ReminderDTO> GetPendingReminders(DateTime? currentTime = null)
        {
            var time = currentTime ?? DateTime.Now;
            var data = DataAccessFactory.Reminder().GetPendingReminders(time);
            return mapper.Map<List<ReminderDTO>>(data);
        }
    }
}
