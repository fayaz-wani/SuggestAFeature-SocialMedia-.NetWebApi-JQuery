using System;

namespace SuggestAFeaturesApp.Models
{

    public class UserDetails
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public string Pwd { get; set; }
        public string ConfirmPwd { get; set; }
        public bool TermCondition { get; set; }
    }


    public class LoginDetails
    {
        public string EmailId { get; set; }
        public string Pwd { get; set; }
        public bool RememberMe { get; set; }
    }
    public class ApiResponse
    {
        public int success { get; set; }
        public string message { get; set; }
        public object data { get; set; }
        public string Token { get; set; }
        public int TotalCount { get; set; }
    }
    public class NotificationModel
    {
        public string NotificationId { get; set; }
        public string UserId { get; set; }
        public string SenderId { get; set; }
        public string PostId { get; set; }
        public string CommentId { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public string Link { get; set; }
        public DateTime SystemDateTime { get; set; }
        // ✅ NEW: Sender profile information
        public string SenderFirstName { get; set; }
        public string SenderLastName { get; set; }
        public byte[] SenderImageData { get; set; }
        public string SenderImageExtension { get; set; }
        [Newtonsoft.Json.JsonIgnore] // Don't serialize the byte array
        public string SenderImageDataBase64 { get; set; }
    }

    // Helper model for API call to get notifications by UserId
    public class UserIdModel
    {
        public string UserId { get; set; }
    }
    public class UserSession
    {
        public string UserName { get; set; }
        public string EmailId { get; set; }
        public string UserId { get; set; }
        public string SessionKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public string Token { get; set; }
        public string ImageUrl { get; set; }
        public byte[] ImageData { get; set; }          // store the binary image
        public string ImageExtension { get; set; }
        public string UserLocation { get; set; }


    }

    public class PostDetails
    {
        public string PostId { get; set; }            // Unique ID for the post
        public string UserId { get; set; }            // ID of the user who posted
        public string OwnerId { get; set; }
        public string PostContent { get; set; }       // Text content of the post
        public string Title { get; set; }             // Post title
        public string Mention { get; set; }           // Mention/tagged users
        public string Category { get; set; }          // Category (optional)
        public string ImageBs64 { get; set; }
        public byte[] ImageData { get; set; }         // Image stored as byte array
        public string ImageExtension { get; set; }    // File extension (png, jpg, etc.)
        public string UrlTitle { get; set; }          // SEO-friendly URL title
        public string SystemDateTime { get; set; }  // Creation date of the post

        public int TotalCount { get; set; }
    }

    public class PostComment
    {
        public int CommentId { get; set; }               // Primary Key
        public string PostId { get; set; }                // FK to PostDetails
        public string UserId { get; set; }                // FK to UserDetails
        public string CommentText { get; set; }         // Comment content
        public DateTime SystemDateTime { get; set; }    // Timestamp
        public string UserName { get; set; }        // FirstName + LastName
        public string TimeAgo { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }

        public string PostOwnerId { get; set; }
        public string OwnerId { get; set; }


    }
    public class GetPostComments
    {
        public int CommentId { get; set; }           // Comment primary key
        public string PostId { get; set; }            // Post uniqueidentifier
        public string UserId { get; set; }            // User uniqueidentifier
        public string UserName { get; set; }        // FirstName + LastName
        public string CommentText { get; set; }     // Comment content
        public DateTime SystemDateTime { get; set; } // Comment timestamp

        public string TimeAgo { get; set; }

    }

    public class CommentReply
    {
        public string PostId { get; set; }
        public int ReplyId { get; set; }             // Primary key
        public string CommentId { get; set; }           // FK to PostComments
        public string UserId { get; set; }           // FK to UserDetails
        public string ReplyText { get; set; }        // Reply content
        public DateTime SystemDateTime { get; set; } // Timestamp
        public string UserName { get; set; }
        // FirstName + LastName

        public string CommentOwnerId { get; set; }
    }

    public class PostLikeModel
    {
        public string PostId { get; set; }
        public string UserId { get; set; }

        public string CommentId { get; set; }
        public string PostOwnerId { get; set; }
        public string OwnerId { get; set; }
    }

    public class Indexpost
    {
        public string UserImageData { get; set; }
        public string UserImageExtension { get; set; }
        public byte[] ImageData { get; set; }          // store the binary image
        public string ImageExtension { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
        public string PageCount { get; set; }
        public string Mention { get; set; }
        public string Category { get; set; }

        public int TotalCount { get; set; }
        public string Bio { get; set; }

        public string UserId { get; set; }
        public string PostId { get; set; }
        public string CommentId { get; set; }           // FK to PostComments



    }

    public class DBRelatedAcivity
    {
        public string ActionType { get; set; }
        public string OrgnizationId { get; set; }
        public string CreatedBy { get; set; }
    }
    public class UserActivity : DBRelatedAcivity
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Pwd { get; set; }
        public string Title { get; set; }
        public byte[] ImageData { get; set; }
        public string Mention { get; set; }

        public string PostContent { get; set; }
        public string TotalCount { get; set; }
        public string PostId { get; set; }
        public string ImageBs64 { get; set; }
        public string ImageExtension { get; set; }
        public string PageIndex { get; set; }
        public string Bio { get; set; }
        public string PageSize { get; set; }
        public string PageCount { get; set; }
        public string EmailId { get; set; }
        public byte[] UserProfileImageData { get; set; }          // store the binary image
        public string UserProfileImageExtension { get; set; }
        public string UserLocation { get; set; }

    }
    public class CreateConversation
    {
        public string UserId1 { get; set; }  // Current logged-in user
        public string UserId2 { get; set; }  // The user to start chat with
        public string ConversationId { get; set; }

    }
    public class CreateConversationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ConversationId { get; set; }

    }
    public class SendMessage
    {
        public string FromUserId { get; set; }      // Logged-in user
        public string ToUserId { get; set; }    // The user they are messaging
        public string Text { get; set; }       // Message content
        public string ConversationId { get; set; }

    }

    public class GetUserConversation
    {
        public string UserId { get; set; }

        public string ConversationId { get; set; }
        public string OtherUserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte[] ImageData { get; set; }
        public string ImageExtension { get; set; }
        public string LastMessage { get; set; }
        public DateTime? LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
    }

    //public class GetConversationMessages
    //{
    //    public string ConversationId { get; set; }

    //    public string MessageId { get; set; }
    //    public string FromUserId { get; set; }
    //    public string ToUserId { get; set; }
    //    public string FirstName { get; set; }
    //    public string LastName { get; set; }
    //    public byte[] ImageData { get; set; }
    //    public string ImageExtension { get; set; }
    //    public string Text { get; set; }
    //    public DateTime DateSent { get; set; }
    //    public bool IsRead { get; set; }
    //}
    public class GetConversationMessages
    {
        public string ConversationId { get; set; }
        public string MessageId { get; set; }
        public string FromUserId { get; set; }
        public string ToUserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte[] ImageData { get; set; }
        public string ImageExtension { get; set; }
        public string Text { get; set; }
        public DateTime DateSent { get; set; }
        public bool IsRead { get; set; }
    }
    public class MyPosts
    {
        public string PostId { get; set; }            // Unique ID for the post
        public string UserId { get; set; }            // ID of the user who posted
        public string OwnerId { get; set; }
        public string PostContent { get; set; }       // Text content of the post
        public string Title { get; set; }             // Post title
        public string Mention { get; set; }           // Mention/tagged users
        public string Category { get; set; }          // Category (optional)
        public string ImageBs64 { get; set; }
        public byte[] ImageData { get; set; }         // Image stored as byte array
        public string ImageExtension { get; set; }    // File extension (png, jpg, etc.)
        public string UrlTitle { get; set; }          // SEO-friendly URL title
        public string SystemDateTime { get; set; }  // Creation date of the post

        public int TotalCount { get; set; }
        public string ActionType { get; set; }

    }
}