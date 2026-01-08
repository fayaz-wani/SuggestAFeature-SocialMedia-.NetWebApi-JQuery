using Microsoft.AspNet.SignalR;
using Newtonsoft.Json;
using SuggestAFeaturesApp.Models;
using SuggestAFeaturesMVC.APICalling;
using SuggestFeaturesApp.Hubs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuggestFeaturesApp.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult EditUserProfile()
        {
            UserSession _currentUserObj = ((UserSession)HttpContext.Session["UserSession"]);
            return View(_currentUserObj);
        }
        public string UserActivity(UserActivity _userActivity)
        {
            if (_userActivity.FirstName != null)
            {
                UserSession _currentUserObj = (UserSession)HttpContext.Session["UserSession"];

                // Update session values
                _currentUserObj.FirstName = _userActivity.FirstName;
                _currentUserObj.LastName = _userActivity.LastName;
                _currentUserObj.Bio = _userActivity.Bio;
                _currentUserObj.UserLocation = _userActivity.UserLocation;


                // Update session image if provided
                if (!string.IsNullOrEmpty(_userActivity.ImageBs64) && !string.IsNullOrEmpty(_userActivity.ImageExtension))
                {
                    try
                    {
                        byte[] imgBytes = Convert.FromBase64String(_userActivity.ImageBs64);
                        _currentUserObj.ImageData = imgBytes;
                        _currentUserObj.ImageExtension = _userActivity.ImageExtension;
                    }
                    catch
                    {
                        // Ignore invalid base64
                    }
                }

                HttpContext.Session["UserSession"] = _currentUserObj;
            }

            // Call DAL method
            return UserDemRecord.Instance.UserActivityPrep(_userActivity);
        }


        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public string UserPost(PostDetails _postDetails)
        {
            return UserDemRecord.Instance.UserPostFun(_postDetails);
        }




        // Update SendRealtimeNotification method in your MVC HomeController
        // Location: SuggestFeaturesApp.Controllers.HomeController

        private void SendRealtimeNotification(string toUserId, string message, string link)
        {
            var user = (UserSession)HttpContext.Session["UserSession"];

            try
            {
                var hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();

                // ✅ Convert image data to base64 for sending
                string imageDataBase64 = "";
                if (user?.ImageData != null && user.ImageData.Length > 0)
                {
                    imageDataBase64 = Convert.ToBase64String(user.ImageData);
                }

                var notification = new
                {
                    NotificationId = Guid.NewGuid().ToString(),
                    UserId = toUserId,
                    SenderId = user?.UserId,
                    Message = message,
                    Link = link,
                    IsRead = false,
                    SystemDateTime = DateTime.Now,
                    // ✅ NEW: Include sender profile info
                    SenderFirstName = user?.FirstName,
                    SenderLastName = user?.LastName,
                    SenderImageData = imageDataBase64,  // Base64 string for JavaScript
                    SenderImageExtension = user?.ImageExtension
                };

                hubContext.Clients.Group($"user_{toUserId}")
                    .receiveNotification(notification);

                System.Diagnostics.Debug.WriteLine($"🔔 Sent notification to user_{toUserId}: {message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Failed to send real-time notification: {ex.Message}");
            }
        }
        // ✅ FIXED: POST COMMENT - Fetches OwnerId from database
        // ✅ COMPLETE FIX: All notification methods in HomeController.cs
        // Replace ALL these methods to prevent self-notifications

        // ==========================================
        // 1. POST COMMENT
        // ==========================================
        public string PostComment(PostComment _postComment)
        {
            try
            {
                var user = (UserSession)HttpContext.Session["UserSession"];

                System.Diagnostics.Debug.WriteLine($"📝 PostComment - PostId: {_postComment.PostId}, CommentBy: {user.UserId}");

                // Save comment to database FIRST
                var result = UserDemRecord.Instance.PostCommentPrep(_postComment);

                // Fetch the post owner from database
                var postOwnerResult = UserDemRecord.Instance.GetPostOwner(_postComment.PostId);

                if (string.IsNullOrEmpty(postOwnerResult))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Could not find owner for PostId: {_postComment.PostId}");
                    return result;
                }

                // ✅ FIX: Check if commenter is the post owner
                if (user.UserId.Equals(postOwnerResult, StringComparison.OrdinalIgnoreCase))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User {user.FirstName} commented on their OWN post - skipping notification");
                    return result;
                }

                string text = $"{user.FirstName} commented on your post";
                string link = "/User/Index?postId=" + _postComment.PostId;

                System.Diagnostics.Debug.WriteLine($"✅ Sending notification: {postOwnerResult} ← {user.UserId}");

                // Save notification to database
                UserDemRecord.Instance.CreateNotification(new NotificationModel
                {
                    UserId = postOwnerResult,
                    SenderId = user.UserId,
                    PostId = _postComment.PostId,
                    Message = text,
                    Link = link
                });

                // Send real-time notification
                SendRealtimeNotification(postOwnerResult, text, link);

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ PostComment error: {ex.Message}");
                return JsonConvert.SerializeObject(new { success = 0, message = ex.Message });
            }
        }

        // ==========================================
        // 2. COMMENT REPLY
        // ==========================================
        // ✅ FIXED: CommentReply and AddCommentLike in MVC HomeController
        // Replace these methods in SuggestFeaturesApp.Controllers.HomeController

        // ==========================================
        // COMMENT REPLY - WITH POSTID LOOKUP
        // ==========================================
        public string CommentReply(CommentReply _reply)
        {
            try
            {
                var user = (UserSession)HttpContext.Session["UserSession"];

                System.Diagnostics.Debug.WriteLine($"💬 CommentReply - CommentId: {_reply.CommentId}, ReplyBy: {user.UserId}");

                // ✅ Get PostId from CommentId if not provided
                if (string.IsNullOrEmpty(_reply.PostId))
                {
                    _reply.PostId = UserDemRecord.Instance.GetPostIdFromComment(_reply.CommentId.ToString());
                    System.Diagnostics.Debug.WriteLine($"📍 Retrieved PostId: {_reply.PostId} for CommentId: {_reply.CommentId}");
                }

                // Save reply to database
                var result = UserDemRecord.Instance.CommentReplyPrep(_reply);

                // Fetch the comment owner
                var commentOwnerResult = UserDemRecord.Instance.GetCommentOwner(_reply.CommentId.ToString());

                if (string.IsNullOrEmpty(commentOwnerResult))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Could not find owner for CommentId: {_reply.CommentId}");
                    return result;
                }

                // Check if replier is the comment owner
                if (user.UserId.Equals(commentOwnerResult, StringComparison.OrdinalIgnoreCase))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User {user.FirstName} replied to their OWN comment - skipping notification");
                    return result;
                }

                // ✅ Use the retrieved PostId in the notification link
                string text = $"{user.FirstName} replied to your comment";
                string link = !string.IsNullOrEmpty(_reply.PostId)
                    ? $"/User/Index?postId={_reply.PostId}"
                    : "/User/Index";

                System.Diagnostics.Debug.WriteLine($"✅ Sending notification: {commentOwnerResult} ← {user.UserId}");
                System.Diagnostics.Debug.WriteLine($"📎 Link: {link}");

                UserDemRecord.Instance.CreateNotification(new NotificationModel
                {
                    UserId = commentOwnerResult,
                    SenderId = user.UserId,
                    PostId = _reply.PostId,
                    CommentId = _reply.CommentId.ToString(),
                    Message = text,
                    Link = link
                });

                SendRealtimeNotification(commentOwnerResult, text, link);

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ CommentReply error: {ex.Message}");
                return JsonConvert.SerializeObject(new { success = 0, message = ex.Message });
            }
        }

        // ==========================================
        // COMMENT LIKE - WITH POSTID LOOKUP
        // ==========================================
        public string AddCommentLike(PostLikeModel _like)
        {
            try
            {
                var user = (UserSession)HttpContext.Session["UserSession"];

                System.Diagnostics.Debug.WriteLine($"❤️ AddCommentLike - CommentId: {_like.CommentId}, LikedBy: {user.UserId}");

                // ✅ Get PostId from CommentId if not provided
                if (string.IsNullOrEmpty(_like.PostId))
                {
                    _like.PostId = UserDemRecord.Instance.GetPostIdFromComment(_like.CommentId);
                    System.Diagnostics.Debug.WriteLine($"📍 Retrieved PostId: {_like.PostId} for CommentId: {_like.CommentId}");
                }

                // Save like to database
                var result = UserDemRecord.Instance.AddCommentLikePrep(_like);

                // Fetch the comment owner
                var commentOwnerResult = UserDemRecord.Instance.GetCommentOwner(_like.CommentId);

                if (string.IsNullOrEmpty(commentOwnerResult))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Could not find owner for CommentId: {_like.CommentId}");
                    return result;
                }

                // Check if liker is the comment owner
                if (user.UserId.Equals(commentOwnerResult, StringComparison.OrdinalIgnoreCase))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User {user.FirstName} liked their OWN comment - skipping notification");
                    return result;
                }

                // ✅ Use the retrieved PostId in the notification link
                string text = $"{user.FirstName} liked your comment";
                string link = !string.IsNullOrEmpty(_like.PostId)
                    ? $"/User/Index?postId={_like.PostId}"
                    : "/User/Index";

                System.Diagnostics.Debug.WriteLine($"✅ Sending notification: {commentOwnerResult} ← {user.UserId}");
                System.Diagnostics.Debug.WriteLine($"📎 Link: {link}");

                UserDemRecord.Instance.CreateNotification(new NotificationModel
                {
                    UserId = commentOwnerResult,
                    SenderId = user.UserId,
                    PostId = _like.PostId,
                    CommentId = _like.CommentId,
                    Message = text,
                    Link = link
                });

                SendRealtimeNotification(commentOwnerResult, text, link);

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ AddCommentLike error: {ex.Message}");
                return JsonConvert.SerializeObject(new { success = 0, message = ex.Message });
            }
        }
        // ==========================================
        // 3. POST LIKE
        // ==========================================
        public string AddPostLike(PostLikeModel _like)
        {
            try
            {
                var user = (UserSession)HttpContext.Session["UserSession"];

                System.Diagnostics.Debug.WriteLine($"❤️ AddPostLike - PostId: {_like.PostId}, LikedBy: {user.UserId}");

                // Save like to database FIRST
                var result = UserDemRecord.Instance.AddPostLikePrep(_like);

                // Fetch the post owner from database
                var postOwnerResult = UserDemRecord.Instance.GetPostOwner(_like.PostId);

                if (string.IsNullOrEmpty(postOwnerResult))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Could not find owner for PostId: {_like.PostId}");
                    return result;
                }

                // ✅ FIX: Check if liker is the post owner
                if (user.UserId.Equals(postOwnerResult, StringComparison.OrdinalIgnoreCase))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User {user.FirstName} liked their OWN post - skipping notification");
                    return result;
                }

                string text = $"{user.FirstName} liked your post";
                string link = "/User/Index?postId=" + _like.PostId;

                System.Diagnostics.Debug.WriteLine($"✅ Sending notification: {postOwnerResult} ← {user.UserId}");

                UserDemRecord.Instance.CreateNotification(new NotificationModel
                {
                    UserId = postOwnerResult,
                    SenderId = user.UserId,
                    PostId = _like.PostId,
                    Message = text,
                    Link = link
                });

                SendRealtimeNotification(postOwnerResult, text, link);

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ AddPostLike error: {ex.Message}");
                return JsonConvert.SerializeObject(new { success = 0, message = ex.Message });
            }
        }

        // ==========================================


        // ==========================================
        // 5. SEND MESSAGE (Already correct - no change needed)
        // ==========================================
        public string SendMessage(SendMessage model)
        {
            var result = UserDemRecord.Instance.SendMessagePrep(model);
            var currentUser = (UserSession)HttpContext.Session["UserSession"];

            string firstName = currentUser?.FirstName ?? "";
            string lastName = currentUser?.LastName ?? "";
            string imageDataBase64 = "";
            string imageExt = "";
            string bio = currentUser?.Bio ?? "";

            if (currentUser?.ImageData != null && currentUser.ImageData.Length > 0)
            {
                imageDataBase64 = Convert.ToBase64String(currentUser.ImageData);
                imageExt = currentUser.ImageExtension ?? "";
            }

            var hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();

            // Send message to conversation group
            hubContext.Clients.Group(model.ConversationId)
                .receiveMessage(
                    model.ConversationId,
                    model.FromUserId,
                    model.ToUserId,
                    model.Text,
                    DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    firstName,
                    lastName,
                    imageDataBase64,
                    imageExt,
                    bio
                );

            // Send to recipient's personal group
            if (!string.IsNullOrEmpty(model.ToUserId))
            {
                hubContext.Clients.Group($"user_{model.ToUserId}")
                    .receiveMessage(
                        model.ConversationId,
                        model.FromUserId,
                        model.ToUserId,
                        model.Text,
                        DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        firstName,
                        lastName,
                        imageDataBase64,
                        imageExt,
                        bio
                    );

                // ✅ Messages should always notify (even to yourself in testing scenarios)
                // But in production, FromUserId and ToUserId should never be the same
                if (!model.FromUserId.Equals(model.ToUserId, StringComparison.OrdinalIgnoreCase))
                {
                    string notifText = $"{firstName} sent you a message";
                    string notifLink = "/Home/Messages";

                    UserDemRecord.Instance.CreateNotification(new NotificationModel
                    {
                        UserId = model.ToUserId,
                        SenderId = model.FromUserId,
                        Message = notifText,
                        Link = notifLink
                    });

                    SendRealtimeNotification(model.ToUserId, notifText, notifLink);
                }
            }

            return result;
        }

        // ✅ FIXED: GET NOTIFICATIONS
        // ✅ FIXED: GetUserNotifications in HomeController.cs
        // Replace your existing GetNotifications method with this:

        [HttpGet]
        public ActionResult GetNotifications()
        {
            var user = (UserSession)Session["UserSession"];
            if (user == null)
            {
                // Use Newtonsoft.Json to avoid maxJsonLength error
                var emptyResult = new { success = 1, data = new List<object>() };
                return Content(JsonConvert.SerializeObject(emptyResult), "application/json");
            }

            string jsonFromApi = UserDemRecord.Instance.GetUserNotificationsPrep(user.UserId);

            try
            {
                dynamic apiResp = JsonConvert.DeserializeObject(jsonFromApi);
                if (apiResp != null && apiResp.data != null)
                {
                    var dataJson = apiResp.data.ToString();
                    var notifications = JsonConvert.DeserializeObject<List<NotificationModel>>(dataJson);

                    // ✅ FIX: Convert image data to base64 string for each notification
                    foreach (var notif in notifications)
                    {
                        if (notif.SenderImageData != null && notif.SenderImageData.Length > 0)
                        {
                            notif.SenderImageDataBase64 = Convert.ToBase64String(notif.SenderImageData);
                            notif.SenderImageData = null; // Clear byte array to reduce size
                        }
                    }

                    // ✅ Use Newtonsoft.Json to serialize (no length limit)
                    var jsonResult = JsonConvert.SerializeObject(notifications);
                    return Content(jsonResult, "application/json");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ GetNotifications error: {ex.Message}");
            }

            // Fallback
            var fallbackResult = new { success = 1, data = new List<object>() };
            return Content(JsonConvert.SerializeObject(fallbackResult), "application/json");
        }


        //public string PostComment(PostComment _postComment)
        //{
        //    return UserDemRecord.Instance.PostCommentPrep(_postComment);
        //}


        //public string CommentReply(CommentReply _reply)
        //{
        //    // Create a new PostComment object with only PostId

        //    return UserDemRecord.Instance.CommentReplyPrep(_reply);
        //}
        //public string AddPostLike(PostLikeModel _like)
        //{
        //    // Create a new PostComment object with only PostId

        //    return UserDemRecord.Instance.AddPostLikePrep(_like);
        //}
        //public string AddCommentLike(PostLikeModel _like)
        //{
        //    // Create a new PostComment object with only PostId

        //    return UserDemRecord.Instance.AddCommentLikePrep(_like);
        //}
        public string GetCommentReply(CommentReply _reply)
        {
            // Create a new PostComment object with only PostId

            return UserDemRecord.Instance.GetCommentReplyPrep(_reply);
        }
        public string GetPostComment(PostComment _postComment)
        {
            // Create a new PostComment object with only PostId

            return UserDemRecord.Instance.GetPostCommentPrep(_postComment);
        }
  
        public ActionResult ChangePassword()
        {
            return View();
        }

        public ActionResult DashBoard()
        {
            return View();
        }
        public ActionResult EditPost()
        {
            return View();
        }

        public ActionResult LogOut()
        {
            Session["UserSession"] = null;
            Session.Abandon();
            return RedirectToAction("Create", "User");
        }

        public string GetUserProfile(UserActivity _userActivity)
        {
            return UserDemRecord.Instance.GetUserProfileFun(_userActivity);
        }
        // POST: /Home/MarkNotificationsRead
       
        public ActionResult MarkNotificationsRead()
        {
            var user = (UserSession)Session["UserSession"];
            if (user == null) return Json(new { success = 0 });

            var resp = UserDemRecord.Instance.MarkNotificationsReadPrep(user.UserId);
            // resp likely a JSON string; return it directly to client
            return Content(resp, "application/json");
        }
    
        public ActionResult Messages()
        {
            // Just return the view; data will load via AJAX
            return View();
        }


        public string CreateConversation(CreateConversation _createConversation)
        {
            return UserDemRecord.Instance.CreateConversationPrep(_createConversation);
        }

 

        public string GetUserConversation(GetUserConversation _getUserConversation)
        {
            return UserDemRecord.Instance.GetUserConversationPrep(_getUserConversation);
        }
        public string GetConversationMessages(GetConversationMessages _getConversationMessages)
        {
            return UserDemRecord.Instance.GetConversationMessagesPrep(_getConversationMessages);
        }

        public string MarkMessagesRead(GetUserConversation _getUserConversation)
        {
            return UserDemRecord.Instance.MarkMessagesReadPrep(_getUserConversation);
        }

        public string MyPosts(MyPosts _myPosts)
        {
            return UserDemRecord.Instance.MyPostsPrep(_myPosts);
        }

        public ActionResult MyPost()
        {
            return View();
        }
    }


 


}