
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SuggestAFeaturesApp.Models;

using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Configuration;

namespace SuggestAFeaturesMVC.APICalling
{
    public class UserDemRecord
    {
        #region Singleton
        private UserDemRecord() { }
        private static readonly Lazy<UserDemRecord> lazy = new Lazy<UserDemRecord>(() => new UserDemRecord());
        public static UserDemRecord Instance => lazy.Value;
        #endregion

        private string BaseURL => WebConfigurationManager.AppSettings["APIBaseURL"].ToString();

        public string SaveUserFun(UserDetails userDetails)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // Call the AddUser API
                HttpResponseMessage response = client.PostAsJsonAsync("api/user/AddUser", userDetails).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        public string SaveLoginFun(LoginDetails loginDetails)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response = client.PostAsJsonAsync("api/user/User_Login", loginDetails).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject(jsonString);

            if (jsonResponse.success == 1)
            {

            }
            return jsonString;
        }


        public string UserPostFun(PostDetails _postDetails)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];

            // FIX 1: Ensure UserId is added
            _postDetails.UserId = _currentUserObj.UserId;

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _currentUserObj.Token + ":" + _currentUserObj.EmailId);

            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/AddPost", _postDetails).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }

        public string PostCommentPrep(PostComment _postComment)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // Call PostComment API
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/PostComment", _postComment).Result;
                var result = response.Content.ReadAsStringAsync().Result;

                // ----- Add Notification -----
                //NotificationModel notification = new NotificationModel
                //{
                //    UserId = _postComment.PostOwnerId, // Post owner ID
                //    SenderId = _currentUserObj.UserId,
                //    PostId = _postComment.PostId,
                //    Message = $"{_currentUserObj.FirstName} commented on your post"
                //};
                //AddNotificationPrep(notification);

                return result;
            }
        }




        public string GetPostCommentPrep(PostComment _postComment)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetPostComment", _postComment).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }

        public string CommentReplyPrep(CommentReply _reply)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // Call CommentReply API
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/CommentReply", _reply).Result;
                var result = response.Content.ReadAsStringAsync().Result;

                //// ----- Add Notification -----
                //NotificationModel notification = new NotificationModel
                //{
                //    UserId = _reply.CommentOwnerId,  // Owner of the comment being replied to
                //    SenderId = _currentUserObj.UserId,
                //    PostId = _reply.PostId,
                // //   CommentId = _reply.CommentId,
                //    Message = $"{_currentUserObj.FirstName} replied to your comment"
                //};
                //AddNotificationPrep(notification);

                return result;
            }
        }



        public string GetCommentReplyPrep(CommentReply _reply)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetCommentReplies", _reply).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }

        public string AddPostLikePrep(PostLikeModel _like)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // Send PostLike API
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/AddPostLike", _like).Result;
                var result = response.Content.ReadAsStringAsync().Result;

                // ----- Add Notification -----
                //NotificationModel notification = new NotificationModel
                //{
                //    UserId = _like.PostOwnerId,  // Post owner ID from front-end or API response
                //    SenderId = _currentUserObj.UserId,
                //    PostId = _like.PostId,
                //    Message = $"{_currentUserObj.FirstName} liked your post"
                //};
                //AddNotificationPrep(notification);

                return result;
            }
        }


        public string AddCommentLikePrep(PostLikeModel _like)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/AddCommentLike", _like).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }

        public string UserActivityPrep(UserActivity _userActivity)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];
            _userActivity.UserId = _currentUserObj.UserId;
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _currentUserObj.Token + ":" + _currentUserObj.EmailId);
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/UserActivity", _userActivity).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;
            if (_userActivity.ActionType == "Update" || _userActivity.ActionType == "GetUserById")
            {
                try
                {
                    dynamic jObject = JsonConvert.DeserializeObject(jsonString);
                    if (jObject != null && jObject.data != null)
                    {
                        DataSet ds = JsonConvert.DeserializeObject<DataSet>(jObject.data.ToString());
                        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            DataRow row = ds.Tables[0].Rows[0];

                            // Update session properties safely
                            if (row.Table.Columns.Contains("FirstName") && row["FirstName"] != DBNull.Value)
                                _currentUserObj.FirstName = row["FirstName"].ToString();

                            if (row.Table.Columns.Contains("LastName") && row["LastName"] != DBNull.Value)
                                _currentUserObj.LastName = row["LastName"].ToString();

                            // ✅ FIX: Always update Bio if column exists, even if empty
                            if (row.Table.Columns.Contains("Bio"))
                            {
                                _currentUserObj.Bio = row["Bio"] != DBNull.Value ? row["Bio"].ToString() : "";
                            }
                            if (row.Table.Columns.Contains("UserLocation"))
                            {
                                _currentUserObj.UserLocation = row["UserLocation"] != DBNull.Value ? row["UserLocation"].ToString() : "";
                            }

                            // Handle ImageData separately - don't affect Bio
                            if (row.Table.Columns.Contains("ImageData") && row["ImageData"] != DBNull.Value &&
                                row.Table.Columns.Contains("ImageExtension") && row["ImageExtension"] != DBNull.Value)
                            {
                                string base64String = row["ImageData"].ToString();
                                string ext = row["ImageExtension"].ToString();
                                try
                                {
                                    _currentUserObj.ImageData = Convert.FromBase64String(base64String);
                                    _currentUserObj.ImageExtension = ext;
                                }
                                catch
                                {
                                    _currentUserObj.ImageData = null;
                                    _currentUserObj.ImageExtension = null;
                                }
                            }
                            else
                            {
                                // Clear image but preserve Bio
                                _currentUserObj.ImageData = null;
                                _currentUserObj.ImageExtension = null;
                            }

                            HttpContext.Current.Session["UserSession"] = _currentUserObj;
                        }
                    }
                }
                catch
                {
                    // If parsing fails, do not crash
                }
            }
            return jsonString;
        }



        public string AddNotificationsPrep(NotificationModel notification)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"]);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                
                var response = client.PostAsJsonAsync("api/Home/AddNotification", notification).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }
        // Get notifications for a user (calls your WebAPI)
        public string GetUserNotificationsPrep(string userId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"]);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = new { UserId = userId };
                var response = client.PostAsJsonAsync("api/Home/GetUserNotifications", payload).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        // Mark notifications read API (calls your WebAPI)
        public string MarkNotificationsReadPrep(string userId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"]);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = new { UserId = userId };
                var response = client.PostAsJsonAsync("api/Home/MarkNotificationsRead", payload).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        #region Get UserProfile
        public string GetUserProfileFun(UserActivity _userActivity)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetUserProfile", _userActivity).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject(jsonString);

            if (jsonResponse.success == 1)
            {

            }
            return jsonString;
        }
        #endregion


        #region Get Posts by Pagewise and tag based
        public string Indexpostfun(Indexpost _indexpost)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response = client.PostAsJsonAsync("api/User/IndexPosts", _indexpost).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;
            dynamic jsonResponse = JsonConvert.DeserializeObject(jsonString);

            if (jsonResponse.success == 1)
            {

            }
            return jsonString;
        }
        #endregion

        public string AddNotificationPrep(NotificationModel _notification)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];
            _notification.SenderId = _currentUserObj.UserId;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _currentUserObj.Token + ":" + _currentUserObj.EmailId);

                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/AddNotification", _notification).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        public string GetNotificationsPrep()
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _currentUserObj.Token + ":" + _currentUserObj.EmailId);

                var payload = new { UserId = _currentUserObj.UserId };
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetNotifications", payload).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        public string CreateConversationPrep(CreateConversation _createConversation)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/CreateConversation", _createConversation).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }
        public string SendMessagePrep(SendMessage _sendMessage)
      {
    HttpClient client = new HttpClient();
    client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

    // Send message to API
    HttpResponseMessage response = client.PostAsJsonAsync("api/Home/SendMessage", _sendMessage).Result;
    var jsonString = response.Content.ReadAsStringAsync().Result;

 

    return jsonString;
}

 

        public string GetUserConversationPrep(GetUserConversation _getUserConversation)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetUserConversation", _getUserConversation).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }
        public string GetConversationMessagesPrep(GetConversationMessages _getConversationMessages)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetConversationMessages", _getConversationMessages).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }
        public string MarkMessagesReadPrep(GetUserConversation _getUserConversation)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/MarkMessagesRead", _getUserConversation).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }
        public string CreateNotification(NotificationModel model)
        {
            UserSession user = (UserSession)HttpContext.Current.Session["UserSession"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/CreateNotification", model).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        // Add these methods to your UserDemRecord.cs in the MVC project
        // Location: SuggestAFeaturesMVC.APICalling namespace

        // ✅ NEW: Get Post Owner ID
        public string GetPostOwner(string postId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = new { PostId = postId };
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetPostOwner", payload).Result;
                var jsonResult = response.Content.ReadAsStringAsync().Result;

                try
                {
                    dynamic result = JsonConvert.DeserializeObject(jsonResult);
                    if (result != null && result.success == 1 && result.data != null)
                    {
                        return result.data.ToString();
                    }
                }
                catch { }

                return null;
            }
        }

        // ✅ NEW: Get Comment Owner ID
        public string GetCommentOwner(string commentId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = new { CommentId = commentId };
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetCommentOwner", payload).Result;
                var jsonResult = response.Content.ReadAsStringAsync().Result;

                try
                {
                    dynamic result = JsonConvert.DeserializeObject(jsonResult);
                    if (result != null && result.success == 1 && result.data != null)
                    {
                        return result.data.ToString();
                    }
                }
                catch { }

                return null;
            }
        }

        public string MyPostsPrep(MyPosts _myPosts)
        {
            UserSession _currentUserObj = (UserSession)HttpContext.Current.Session["UserSession"];

            // FIX 1: Ensure UserId is added
            _myPosts.UserId = _currentUserObj.UserId;
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIBaseURL"].ToString());
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send just the Guid as JSON
            HttpResponseMessage response = client.PostAsJsonAsync("api/Home/MyPosts", _myPosts).Result;
            var jsonString = response.Content.ReadAsStringAsync().Result;

            return jsonString;
        }

        // ✅ Add this method to UserDemRecord.cs in your MVC project
        // Location: SuggestAFeaturesMVC.APICalling.UserDemRecord

        public string GetPostIdFromComment(string commentId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var payload = new { CommentId = commentId };
                HttpResponseMessage response = client.PostAsJsonAsync("api/Home/GetPostIdFromComment", payload).Result;
                var jsonResult = response.Content.ReadAsStringAsync().Result;

                try
                {
                    dynamic result = JsonConvert.DeserializeObject(jsonResult);
                    if (result != null && result.success == 1 && result.data != null)
                    {
                        return result.data.ToString();
                    }
                }
                catch { }

                return null;
            }
        }

    }
}
