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
   
    [RoutePrefix("api/meals")]
    public class MealController : ApiController
    {
        
        [HttpGet]
        [Route("")]
        public HttpResponseMessage GetAll()
        {
            try
            {
                var data = MealService.GetAll();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            try
            {
                var data = MealService.GetById(id);
                if (data == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Meal not found.");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(MealDTO meal)
        {
            try
            {
                var created = MealService.Create(meal);
                return Request.CreateResponse(HttpStatusCode.Created, created);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, MealDTO meal)
        {
            try
            {
                var success = MealService.Update(id, meal);
                if (!success)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Meal not found or update failed.");

                return Request.CreateResponse(HttpStatusCode.OK, "Meal updated successfully.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var success = MealService.Delete(id);
                if (!success)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Meal not found.");

                return Request.CreateResponse(HttpStatusCode.OK, "Meal deleted successfully.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }
    }
}
