using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BLL.Services;
using PresentationLayer.AuthCheck;

namespace PresentationLayer.Controllers
{
    [Logged]
    [RoutePrefix("api/recommendation")]
    public class MealRecommendationController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage GetRecommendations()
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);

                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

                var recommendations = MealRecommendationService.GetRecommendationsForUser(userId.Value);

                if (recommendations == null || recommendations.Count == 0)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No suitable meal recommendations found for this user.");

                return Request.CreateResponse(HttpStatusCode.OK, recommendations);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }
    }
}
