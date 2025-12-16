using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BLL.DTOs;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        [HttpPost]
        [Route("login")]
        public HttpResponseMessage Login(Login credentials)
        {
            try
            {
                var token = AuthService.Authenticate(credentials.Email, credentials.Password);
                if (token == null) return Request.CreateResponse(HttpStatusCode.Unauthorized, "Email or Password is Wrong.");
                return Request.CreateResponse(HttpStatusCode.OK, token);
            }
            catch (System.Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [HttpPost]
        [Route("logout")]
        public HttpResponseMessage Logout()
        {
            var header = Request.Headers.Authorization;
            if (header == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "No token provided.");

            var key = header.Parameter;
            var res = AuthService.Logout(key);
            if (!res) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid token or already expired.");
            return Request.CreateResponse(HttpStatusCode.OK, "Logged out successfully.");
        }
    }
}
