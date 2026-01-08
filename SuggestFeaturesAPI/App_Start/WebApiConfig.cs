using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace SuggestFeaturesAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Enable Attribute Routing
            config.MapHttpAttributeRoutes();

            // Default API Route
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Enable JSON formatter as default
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
