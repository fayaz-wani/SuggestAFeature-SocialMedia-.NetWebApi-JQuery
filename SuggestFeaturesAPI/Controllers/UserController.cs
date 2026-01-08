
using SuggestAFeaturesAPI.Models;
using SuggestFeaturesAPI.DataBaseAccess;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;   // ✅ Add this line
using System.Web.Http;


namespace SuggestFeaturesAPI.Controllers
{

    [RoutePrefix("api/user")]

    public class UserController : ApiController
    {
   
        [HttpPost]
        [Route("AddUser")] 
        public HttpResponseMessage AddUser([FromBody] SuggestAFeaturesAPI.Models.UserDetails user)
        {
            var dt = UserDemRecord.Instance.AddUser(user);
            return Request.CreateResponse(HttpStatusCode.OK, dt);
        }

        [HttpPost]
        [ActionName("User_Login")]
        public HttpResponseMessage User_Login(LoginDetails _LoginDetails)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.User_Login(_LoginDetails), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("IndexPosts")]
        public HttpResponseMessage IndexPosts(Indexpost _indexpost)
        {
           
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.IndexPost(_indexpost), Configuration.Formatters.JsonFormatter);
        }


    }
}

