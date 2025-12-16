using BLL.Services;
using PresentationLayer.AuthCheck;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentationLayer.Controllers
{
    [Logged]
    [RoutePrefix("api/mealplan")]
    public class MealPlanGeneratorController : ApiController
    {
        [HttpPost]
        [Route("generate")]
        public HttpResponseMessage GenerateAndSave()
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);

                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

                var plan = MealPlanGeneratorService.GenerateAndSaveDailyPlan(userId.Value);

                if (plan == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Failed to generate meal plan.");

                return Request.CreateResponse(HttpStatusCode.OK, plan);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("regenerate")]
        public HttpResponseMessage RegeneratePlan()
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);

                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

                var newPlan = MealPlanGeneratorService.GenerateAndSaveDailyPlan(userId.Value);

                if (newPlan == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Failed to regenerate meal plan.");

                return Request.CreateResponse(HttpStatusCode.OK, newPlan);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
    }
}
