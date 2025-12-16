using AutoMapper;
using BLL.DTOs;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public class MapperHelper
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Meal, MealDTO>().ReverseMap();
                cfg.CreateMap<Meal, MealRecommendationDTO>().ReverseMap();
                cfg.CreateMap<Ingredient, IngredientDTO>().ReverseMap();
                cfg.CreateMap<Reminder, ReminderDTO>().ReverseMap();
                cfg.CreateMap<UserMealLog, UserMealLogDTO>().ReverseMap();
                cfg.CreateMap<MealPlan, MealPlanDTO>().ReverseMap();
                cfg.CreateMap<MealPlanItem, MealPlanItemDTO>().ReverseMap();
                cfg.CreateMap<MealDTO, MealPlanItemDTO>().ReverseMap();
                cfg.CreateMap<Token, TokenDTO>().ReverseMap();
                cfg.CreateMap<User, UserDTO>()
                   .ForMember(dest => dest.Password, opt => opt.Ignore())
                   .ReverseMap()
                   .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
                cfg.CreateMap<UserPreference, UserPreferenceDTO>().ReverseMap();

            });

            return new Mapper(config);
        }
    }
}
