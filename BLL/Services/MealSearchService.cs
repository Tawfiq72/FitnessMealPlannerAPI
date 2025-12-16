using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Interfaces;
using BLL.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public static class MealSearchService
    {
        private static readonly Mapper _mapper = MapperHelper.GetMapper();

        public static List<MealRecommendationDTO> SearchByName(string keyword)
        {
            var data = DataAccessFactory.MealSearch().SearchByName(keyword);
            return _mapper.Map<List<MealRecommendationDTO>>(data);
        }

        public static List<MealRecommendationDTO> FilterByCalories(int min, int max)
        {
            var data = DataAccessFactory.MealSearch().FilterByCalories(min, max);
            return _mapper.Map<List<MealRecommendationDTO>>(data);
        }

        public static List<MealRecommendationDTO> FilterByIngredient(string ingredient)
        {
            var data = DataAccessFactory.MealSearch().FilterByIngredient(ingredient);
            return _mapper.Map<List<MealRecommendationDTO>>(data);
        }

        public static List<MealRecommendationDTO> SearchAdvanced(string keyword, int? minCal, int? maxCal, bool? isPublic)
        {
            var data = DataAccessFactory.MealSearch().SearchAdvanced(keyword, minCal, maxCal, isPublic);
            return _mapper.Map<List<MealRecommendationDTO>>(data);
        }
    }
}
