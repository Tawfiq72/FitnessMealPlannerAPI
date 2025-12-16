using DAL.Interfaces;
using DAL.Models;
using DAL.Repos;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IMealSearchRepo MealSearch()
        {
            return new MealSearchRepo();
        }

        public static IMealRecommendationRepo MealRec()
        {
            return new MealRecommendationRepo();
        }

        public static IUserRepo User()
        {
            return new UserRepo();
        }

        public static IUserMealLogRepo UserMealLog()
        {
            return new UserMealLogRepo();
        }

        public static IMealRepo Meal()
        {
            return new MealRepo();
        }

        public static IReminderRepo Reminder()
        {
            return new ReminderRepo();
        }
        public static IMealPlanGeneratorRepo MealPlanGen()
        {
            return new MealPlanGeneratorRepo();
        }
        public static IAuth Authenticate()
        {
            return new UserRepo();
        }
        public static IRepo<Token, string, Token> Token()
        {
            return new TokenRepo();
        }

        public static IUserPreferenceRepo UserPref()
        {
            return new UserPreferenceRepo();
        }

    }
}
