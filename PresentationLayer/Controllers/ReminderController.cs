using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentationLayer.Controllers
{
    [RoutePrefix("api/reminder")]
    public class ReminderController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ReminderService.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("user/{userId}")]
        public HttpResponseMessage GetByUser(int userId)
        {
            var data = ReminderService.GetByUser(userId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(ReminderDTO reminder)
        {
            try
            {
                var data = ReminderService.Create(reminder);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpPost]
        [Route("mark-sent/user/{userId}")]
        public HttpResponseMessage MarkLatestAsSentForUser(int userId)
        {
            try
            {
                var result = ReminderService.MarkLatestAsSentForUser(userId);
                if (result)
                    return Request.CreateResponse(HttpStatusCode.OK, $"Latest reminder marked as sent for user {userId}.");
                else
                    return Request.CreateResponse(HttpStatusCode.OK, "No unsent reminder found for this user.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpGet]
        [Route("pending")]
        public HttpResponseMessage GetPending()
        {
            var data = ReminderService.GetPendingReminders();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var success = ReminderService.Delete(id);
            if (success)
                return Request.CreateResponse(HttpStatusCode.OK, "Reminder deleted.");
            return Request.CreateResponse(HttpStatusCode.BadRequest, "Failed to delete reminder.");
        }
    }
}
