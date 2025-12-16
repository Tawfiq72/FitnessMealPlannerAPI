using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentationLayer.Controllers
{
    [RoutePrefix("api/meal")]
    public class MealSearchController : ApiController
    {

        // GET: Meal
        [HttpGet]
        [Route("search/{keyword}")]
        public HttpResponseMessage Search(String keyword)
        {
            try
            {
                var data = MealSearchService.SearchByName(keyword);
                if (data != null && data.Count > 0)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                return Request.CreateResponse(HttpStatusCode.OK, "No meals found matching your keyword.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpGet]
        [Route("filter/calories")]
        public HttpResponseMessage FilterByCalories(int minCal, int maxCal)
        {
            try
            {
                var data = MealSearchService.FilterByCalories(minCal, maxCal);
                if (data != null && data.Count > 0)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                return Request.CreateResponse(HttpStatusCode.OK, "No meals found within the specified calorie range.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpGet]
        [Route("filter/ingredient/{ingredient}")]
        public HttpResponseMessage FilterByIngredient(string ingredient)
        {
            try
            {
                var data = MealSearchService.FilterByIngredient(ingredient);
                if (data != null && data.Count > 0)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                return Request.CreateResponse(HttpStatusCode.OK, "No meals found containing that ingredient.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpGet]
        [Route("advanced")]
        public HttpResponseMessage SearchAdvanced(string name = null, int? minCal = null, int? maxCal = null, bool? isPublic = null)
        {
            try
            {
                var data = MealSearchService.SearchAdvanced(name, minCal, maxCal, isPublic);
                if (data != null && data.Count > 0)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                return Request.CreateResponse(HttpStatusCode.OK, "No meals matched your criteria.");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
    }




}

