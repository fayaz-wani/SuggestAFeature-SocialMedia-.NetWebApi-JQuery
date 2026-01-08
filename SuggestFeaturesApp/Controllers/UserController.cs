
using Newtonsoft.Json;
using SuggestAFeaturesApp.Models;
using SuggestAFeaturesMVC.APICalling;
using System;
using System.Web.Mvc;

namespace SuggestAFeaturesMVC.Controllers
{
    public class UserController : Controller
    {
        // GET: /User/Create
        public ActionResult Create()
        {
            return View();
        }


        public ActionResult SeeUserProfile(string id, string FirstName,string LastName,string EmailId,string Bio,string UserLocation )
        {
    

            ViewBag.UserId = id;
            ViewBag.UserName = FirstName + " " + LastName;
            ViewBag.UserEmail = EmailId;
            ViewBag.UserBio = Bio ?? "";
            ViewBag.UserLocation = UserLocation ?? "";


            return View();
        }
    



        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public JsonResult GetUserProfileById(string userId)
        {
            var userActivity = new UserActivity
            {
                ActionType = "GetUserById",
                UserId = userId
            };

            var response = UserDemRecord.Instance.UserActivityPrep(userActivity);
            return Json(response, JsonRequestBehavior.AllowGet);
        }



        // GET: Login
        public ActionResult Login()
        {
            System.Web.HttpContext.Current.Session.Remove("UserSession");
            System.Web.HttpContext.Current.Session.Clear();
            System.Web.HttpContext.Current.Session.Abandon();
            return View();
        }
        public ActionResult Signup()
        {
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public string SaveUser(UserDetails userDetails)
        {
            return UserDemRecord.Instance.SaveUserFun(userDetails);
        }

        public string UserLogin(LoginDetails loginDetails)
        {
            string _result = UserDemRecord.Instance.SaveLoginFun(loginDetails);
            dynamic jsonResponse = JsonConvert.DeserializeObject(_result);

            UserSession UserSession = new UserSession();

            if (jsonResponse.success == 1)
            {
                UserSession.UserId = jsonResponse.data.UserDetails[0].UserId;
                UserSession.EmailId = jsonResponse.data.UserDetails[0].EmailId;
                UserSession.FirstName = jsonResponse.data.UserDetails[0].FirstName;
                UserSession.LastName = jsonResponse.data.UserDetails[0].LastName;
                UserSession.Bio = jsonResponse.data.UserDetails[0].Bio;
                UserSession.UserLocation = jsonResponse.data.UserDetails[0].UserLocation;


                UserSession.Token = jsonResponse.Token;

                // ------------- FIX: LOAD IMAGE FROM DB INTO SESSION -------------
                if (jsonResponse.data.UserDetails[0].ImageData != null &&
                    jsonResponse.data.UserDetails[0].ImageData.ToString() != "")
                {
                    // Convert base64 string to byte[] and store in session
                    UserSession.ImageData =
                        Convert.FromBase64String(jsonResponse.data.UserDetails[0].ImageData.ToString());

                    UserSession.ImageExtension =
                        jsonResponse.data.UserDetails[0].ImageExtension.ToString();
                }
                else
                {
                    // No image → set null so UI loads default image
                    UserSession.ImageData = null;
                    UserSession.ImageExtension = null;
                }
                // ----------------------------------------------------------------
            }
            else
            {
                // Login failed - no changes
            }

            // Save final session object
            HttpContext.Session["UserSession"] = UserSession;


            // ******** CRITICAL FIX ********
            HttpContext.Session["UserId"] = UserSession.UserId;
            return _result;
        }



        public string Indexpost(Indexpost _indexpost)
        {
            return UserDemRecord.Instance.Indexpostfun(_indexpost);
        }

    }


    }

