using SuggestAFeaturesAPI.Models;
using SuggestFeaturesAPI.DataBaseAccess;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;   // ✅ Add this line
using System.Web.Http;

namespace SuggestFeaturesAPI.Controllers
{
    public class HomeController : ApiController
    {
        [HttpPost]
        [ActionName("UserActivity")]
        public HttpResponseMessage UserActivity(UserActivity _userActivity)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.UserActivitySetUp(_userActivity), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("AddPost")]
        public HttpResponseMessage AddPost(PostDetails _postDetails)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.AddPost(_postDetails), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("PostComment")]
        public HttpResponseMessage PostComment(PostComment _postComment)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.PostCommentSetUp(_postComment), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("GetPostComment")]
        public HttpResponseMessage GetPostComment(PostComment _postComment)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.GetPostCommentSetUp(_postComment), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("CommentReply")]
        public HttpResponseMessage CommentReply(CommentReply _reply)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.CommentReplySetup(_reply), Configuration.Formatters.JsonFormatter);
        }


        [HttpPost]
        [ActionName("GetCommentReplies")]
        public HttpResponseMessage GetCommentReplies(CommentReply _reply)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.GetCommentRepliesSetUp(_reply.CommentId), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("AddPostLike")]
        public HttpResponseMessage AddPostLike(PostLikeModel _like)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.AddPostLikeSetUp(_like), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("AddCommentLike")]
        public HttpResponseMessage AddCommentLike(PostLikeModel _like)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.AddCommentLikeSetUp(_like), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("AddNotification")]
        public HttpResponseMessage AddNotification(NotificationModel notification)
        {
            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.AddNotificationSetUp(notification), Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("CreateNotification")]
        public HttpResponseMessage CreateNotification([FromBody] NotificationModel model)
        {
            var res = UserDemRecord.Instance.CreateNotification(
                model.UserId,
                model.SenderId,
                model.PostId,
                model.CommentId,
                model.Message,
                model.Link
            );

            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }

        // POST api/Home/GetUserNotifications
        [HttpPost]
        [ActionName("GetUserNotifications")]
        public HttpResponseMessage GetUserNotifications([FromBody] UserIdModel user)
        {
            var res = UserDemRecord.Instance.GetUserNotifications(user.UserId);
            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }

        // POST api/Home/MarkNotificationsRead
        [HttpPost]
        [ActionName("MarkNotificationsRead")]
        public HttpResponseMessage MarkNotificationsRead([FromBody] UserIdModel user)
        {
            var res = UserDemRecord.Instance.MarkNotificationsRead(user.UserId);
            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("GetUserProfile")]
        public HttpResponseMessage GetUserProfile(UserActivity _userActivity)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.GetUserProfileSetUp(_userActivity), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("CreateConversation")]
        public HttpResponseMessage CreateConversation(CreateConversation _createConversation)
        {
            return Request.CreateResponse(HttpStatusCode.OK,
                UserDemRecord.Instance.CreateConversationSetUp(_createConversation),
                Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("SendMessage")]
        public HttpResponseMessage SendMessage(SendMessage _sendMessage)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.SendMessageSetUp(_sendMessage), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("GetUserConversation")]
        public HttpResponseMessage GetUserConversation(GetUserConversation _getUserConversation)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.GetUserConversationSetUp(_getUserConversation), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("GetConversationMessages")]
        public HttpResponseMessage GetConversationMessages(GetConversationMessages _getConversationMessages)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.GetConversationMessagesSetUp(_getConversationMessages), Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("MarkMessagesRead")]
        public HttpResponseMessage MarkMessagesRead(GetUserConversation _getUserConversation)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.MarkMessagesReadSetUp(_getUserConversation), Configuration.Formatters.JsonFormatter);
        }

        // Add these methods to your HomeController.cs in the API project
        // Location: SuggestFeaturesAPI.Controllers namespace

        [HttpPost]
        [ActionName("GetPostOwner")]
        public HttpResponseMessage GetPostOwner([FromBody] dynamic payload)
        {
            string postId = payload.PostId;
            var res = UserDemRecord.Instance.GetPostOwnerSetUp(postId);
            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }

        [HttpPost]
        [ActionName("GetCommentOwner")]
        public HttpResponseMessage GetCommentOwner([FromBody] dynamic payload)
        {
            string commentId = payload.CommentId;
            var res = UserDemRecord.Instance.GetCommentOwnerSetUp(commentId);
            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }
        [HttpPost]
        [ActionName("MyPosts")]
        public HttpResponseMessage MyPosts(MyPosts _myPosts)
        {

            return Request.CreateResponse(HttpStatusCode.OK, UserDemRecord.Instance.MyPostsSetUp(_myPosts), Configuration.Formatters.JsonFormatter);
        }

        // ✅ Add this to your HomeController in the API project
        // Location: SuggestFeaturesAPI.Controllers.HomeController

        [HttpPost]
        [ActionName("GetPostIdFromComment")]
        public HttpResponseMessage GetPostIdFromComment([FromBody] dynamic payload)
        {
            string commentId = payload.CommentId;
            var res = UserDemRecord.Instance.GetPostIdFromCommentSetUp(commentId);
            return Request.CreateResponse(HttpStatusCode.OK, res, Configuration.Formatters.JsonFormatter);
        }
    }
}
