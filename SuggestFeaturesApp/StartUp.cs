//using Microsoft.Owin;
//using Owin;

//[assembly: OwinStartup(typeof(SuggestFeaturesApp.Startup))]

//namespace SuggestFeaturesApp
//{
//    public class Startup
//    {
//        public void Configuration(IAppBuilder app)
//        {
//            // Enable SignalR
//            app.MapSignalR();
//        }
//    }
//}



// ===== Option 1: If using OWIN (Startup.cs) =====
using Microsoft.Owin;
using Owin;
using Microsoft.AspNet.SignalR;

[assembly: OwinStartup(typeof(SuggestFeaturesApp.Startup))]
namespace SuggestFeaturesApp
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Enable detailed SignalR errors for debugging
            var hubConfiguration = new HubConfiguration
            {
                EnableDetailedErrors = true, // ⚠️ Set to false in production
                EnableJavaScriptProxies = true // ✅ CRITICAL for /signalr/hubs
            };

            app.MapSignalR(hubConfiguration);
        }
    }
}