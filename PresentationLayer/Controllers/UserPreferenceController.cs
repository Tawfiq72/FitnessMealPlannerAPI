using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using PresentationLayer.AuthCheck;

namespace PresentationLayer.Controllers
{
    [Logged]
    [RoutePrefix("api/user-preference")]
    public class UserPreferenceController : ApiController
    {
        // Get logged-in user's preferences
        [HttpGet]
        [Route("")]
        public HttpResponseMessage GetByLoggedUser()
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);

                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

                var data = UserPreferenceService.GetByUserId(userId.Value);
                if (data == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "User preference not found.");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("update")]
        public HttpResponseMessage Update([FromBody] UserPreferenceDTO obj)
        {
            try
            {
                var token = Request.Headers.Authorization?.Parameter;
                var userId = TokenService.GetUserId(token);

                if (userId == null)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

                // enforce correct ownership
                obj.UserId = userId.Value;

                var updated = UserPreferenceService.Update(userId.Value, obj);
                if (updated == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Unable to update preference or not found.");

                return Request.CreateResponse(HttpStatusCode.OK, updated);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
