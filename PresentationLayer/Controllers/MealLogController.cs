using BLL.DTOs;
using BLL.Services;
using PresentationLayer.AuthCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentationLayer.Controllers
{
    [RoutePrefix("api/meallog")]
    public class MealLogController : ApiController
    {
        [Logged]
        [HttpPost]
        [Route("create")]
        public HttpResponseMessage CreateLog(UserMealLogDTO dto)
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);
                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid token.");
                dto.UserId = userId.Value;

                var created = MealLogService.CreateLog(dto);
                if (created == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Unable to create meal log.");

                return Request.CreateResponse(HttpStatusCode.OK, created);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [Logged]
        [HttpGet]
        [Route("user")]
        public HttpResponseMessage GetLogsByDate(DateTime? date = null)
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);
                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid token.");

                var d = date ?? DateTime.Now.Date;
                var logs = MealLogService.GetLogsByDate(userId.Value, d);
                return Request.CreateResponse(HttpStatusCode.OK, logs);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [Logged]
        [HttpGet]
        [Route("daily-summary")]
        public HttpResponseMessage GetDailySummary(DateTime? date = null)
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);
                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid token.");

                var d = date ?? DateTime.Now.Date;
                var summary = MealLogService.GetDailySummary(userId.Value, d);
                if (summary == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No data for this user.");

                return Request.CreateResponse(HttpStatusCode.OK, summary);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }
    }
}
