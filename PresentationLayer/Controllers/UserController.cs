using BLL.DTOs;
using BLL.Services;
using PresentationLayer.AuthCheck;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;

[RoutePrefix("api/user")]
public class UserController : ApiController
{
    [HttpPost]
    [Route("create")]
    public HttpResponseMessage Create(UserDTO obj)
    {
        try
        {
            var created = UserService.Create(obj);
            if (created == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Email already exists or invalid data.");

            return Request.CreateResponse(HttpStatusCode.OK, created);
        }
        catch (ArgumentException aex)
        {
            return Request.CreateResponse(HttpStatusCode.BadRequest, aex.Message);
        }
        catch (Exception ex)
        {
            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    // Update user profile (must be logged in)
    [Logged]
    [HttpPut]
    [Route("update")]
    public HttpResponseMessage Update(UserDTO obj)
    {
        try
        {
            var token = Request.Headers.Authorization?.Parameter;
            var userId = TokenService.GetUserId(token);
            if (userId == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

            var updated = UserService.Update(obj, userId.Value);
            if (updated == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Unable to update user or user not found.");

            return Request.CreateResponse(HttpStatusCode.OK, updated);
        }
        catch (Exception ex)
        {
            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    [Logged]
    [HttpDelete]
    [Route("delete")]
    public HttpResponseMessage Delete()
    {
        try
        {
            var token = Request.Headers.Authorization?.Parameter;
            var userId = TokenService.GetUserId(token);
            if (userId == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

            var ok = UserService.Delete(userId.Value);
            if (!ok)
                return Request.CreateResponse(HttpStatusCode.NotFound, "User not found.");

            return Request.CreateResponse(HttpStatusCode.OK, "User deleted.");
        }
        catch (Exception ex)
        {
            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
    [Logged]
    [HttpGet]
    [Route("")]
    public HttpResponseMessage Get()
    {
        try
        {
            var token = Request.Headers.Authorization?.Parameter;
            var userId = TokenService.GetUserId(token);
            if (userId == null)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid or expired token.");

            var dto = UserService.Get(userId.Value);
            if (dto == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "User not found.");

            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }
        catch (Exception ex)
        {
            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
}