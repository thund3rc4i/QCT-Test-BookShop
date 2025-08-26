using System;
using System.Web;
using BobsBookstoreClassic.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HttpCookie = System.Web.HttpCookie;
using Microsoft.AspNetCore.Http.Extensions;




namespace Bookstore.Web.Controllers
{
    public class AuthenticationController : Controller
    {
        public ActionResult Login(string redirectUri = null)
        {
            if(string.IsNullOrWhiteSpace(redirectUri)) return RedirectToAction("Index", "Home");

            return Redirect(redirectUri);
        }

        public ActionResult LogOut()
        {
            return BookstoreConfiguration.GetSetting("Services/Authentication") == "aws" ? CognitoSignOut() : LocalSignOut();
        }

        private ActionResult LocalSignOut()
        {
            if (HttpContext.Request.Cookies["LocalAuthentication"] != null)
            {
                HttpContext.Response.Cookies.Append("LocalAuthentication", "", new CookieOptions { Expires = DateTime.Now.AddDays(-1) });
            }

            return RedirectToAction("Index", "Home");
        }

        private ActionResult CognitoSignOut()
        {
            if (Request.Cookies[".AspNet.Cookies"] != null)
            {
                Response.Cookies.Append(".AspNet.Cookies", "", new CookieOptions { Expires = DateTime.Now.AddDays(-1) });
            }

            var domain = BookstoreConfiguration.GetSetting("Authentication/Cognito/CognitoDomain");
            var clientId = BookstoreConfiguration.GetSetting("Authentication/Cognito/LocalClientId");
            var portPart = Request.Host.Port.HasValue ? $":{Request.Host.Port.Value}" : "";
            var logoutUri = $"{Request.Scheme}://{Request.Host.Host}{portPart}/";


            return Redirect($"{domain}/logout?client_id={clientId}&logout_uri={logoutUri}");
        }
    }
}