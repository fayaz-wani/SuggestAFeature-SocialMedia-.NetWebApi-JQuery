using DBAccess;
using Newtonsoft.Json;
using SuggestAFeaturesAPI.Models;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SuggestFeaturesAPI.DataBaseAccess
{
    public class UserDemRecord
    {
        private static readonly Lazy<UserDemRecord> lazy = new Lazy<UserDemRecord>(() => new UserDemRecord());
        public static UserDemRecord Instance => lazy.Value;

        private DAL _DAL;
        ApiResponse apiResponse;
        public UserDemRecord()
        {
            _DAL = new DAL();
        }

        public ApiResponse AddUser(UserDetails user)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                user.UserId = Guid.NewGuid().ToString();
                DAL _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[6];
                _SqlParameter[0] = new SqlParameter("@UserId", user.UserId);
                _SqlParameter[1] = new SqlParameter("@FirstName", user.FirstName);
                _SqlParameter[2] = new SqlParameter("@LastName", user.LastName);
                _SqlParameter[3] = new SqlParameter("@EmailId", user.EmailId);
                _SqlParameter[4] = new SqlParameter("@Pwd", user.Pwd);
                _SqlParameter[5] = new SqlParameter("@TermCondition", user.TermCondition);

                DataTable dt = _DAL.ExecuteCommand("usp_AddUser", CommandType.StoredProcedure, _SqlParameter);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = Convert.ToInt16(dt.Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(dt.Rows[0]["MSG"]);

                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }
        #region Login Details
        public ApiResponse User_Login(LoginDetails user)
        {
            apiResponse = new ApiResponse();
            try
            {
                SqlParameter[] _SqlParameter = new SqlParameter[2];
                _SqlParameter[0] = new SqlParameter("@EmailId", user.EmailId);
                _SqlParameter[1] = new SqlParameter("@Pwd", user.Pwd);
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[usp_UserLogin]", CommandType.StoredProcedure, _SqlParameter);

                if (ds.Tables.Count > 1)
                {
                    apiResponse.success = Convert.ToInt16(ds.Tables[0].Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(ds.Tables[0].Rows[0]["MSG"]);

                    ds.Tables[0].TableName = "LoginResponse";
                    ds.Tables[1].TableName = "UserDetails";
                    apiResponse.data = ds;
                }
                else if (ds.Tables.Count == 1)
                {
                    apiResponse.success = Convert.ToInt16(ds.Tables[0].Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(ds.Tables[0].Rows[0]["MSG"]);
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {

                apiResponse.success = 0;
                apiResponse.message = "something went wrong";
            }
            return apiResponse;
        }
        #endregion

        public ApiResponse AddPost(PostDetails posts)
        {
            apiResponse = new ApiResponse();
            try
            {
                byte[] imageData = null;

                // Check if there is a Base64 image string
                if (!string.IsNullOrEmpty(posts.ImageBs64))
                {
                    imageData = Convert.FromBase64String(posts.ImageBs64);
                }

                string ulTitle = posts.Title.Replace(" ", "-");

                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                SqlParameter[] _SqlParameter = new SqlParameter[9];
                _SqlParameter[0] = new SqlParameter("@UserId", posts.UserId);
                _SqlParameter[1] = new SqlParameter("@PostId", posts.PostId ?? Guid.NewGuid().ToString());
                _SqlParameter[2] = new SqlParameter("@PostContent", posts.PostContent);
                _SqlParameter[3] = new SqlParameter("@Title", posts.Title);
                _SqlParameter[4] = new SqlParameter("@Mention", posts.Mention ?? (object)DBNull.Value);
                _SqlParameter[5] = new SqlParameter("@Category", posts.Category ?? (object)DBNull.Value);
                _SqlParameter[6] = new SqlParameter("@ImageData", imageData ?? (object)DBNull.Value);
                _SqlParameter[7] = new SqlParameter("@ImageExtension", posts.ImageExtension ?? (object)DBNull.Value);
                _SqlParameter[8] = new SqlParameter("@OwnerId", posts.UserId);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_UserPost]", CommandType.StoredProcedure, _SqlParameter);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = Convert.ToInt16(dt.Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(dt.Rows[0]["MSG"]);
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }

            return apiResponse;
        }

        public ApiResponse PostCommentSetUp(PostComment _postComment)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[3];
                _SqlParameter[0] = new SqlParameter("@UserId", Guid.Parse(_postComment.UserId));
                _SqlParameter[1] = new SqlParameter("@PostId", Guid.Parse(_postComment.PostId));
                _SqlParameter[2] = new SqlParameter("@CommentText", _postComment.CommentText);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_PostComment]", CommandType.StoredProcedure, _SqlParameter);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = Convert.ToInt16(dt.Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(dt.Rows[0]["MSG"]);
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }


        public ApiResponse GetPostCommentSetUp(PostComment _postComment)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[1];
                _SqlParameter[0] = new SqlParameter("@PostId", Guid.Parse(_postComment.PostId));

                DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[usp_GetPostCommentPageWise]", CommandType.StoredProcedure, _SqlParameter);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    apiResponse.success = 1;
                    apiResponse.message = "";
                    apiResponse.data = ds.Tables[0];

                    // ----- Minimal change: get total comments -----
                    int totalComments = 0;
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        var val = ds.Tables[1].Rows[0]["TotalComments"];
                        if (val != DBNull.Value)
                        {
                            totalComments = Convert.ToInt32(val);
                        }
                    }
                    apiResponse.TotalCount = totalComments;  // assuming ApiResponse has TotalCount property
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "No comments found";
                    apiResponse.data = null;
                    apiResponse.TotalCount = 0;
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                apiResponse.TotalCount = 0;
            }
            return apiResponse;
        }



        //public ApiResponse GetPostCommentSetUp(string PostId,int PageIndex=1,int PageSize=5)
        //{
        //    apiResponse = new ApiResponse();
        //    try
        //    {


        //        _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        //        SqlParameter[] _SqlParameter = new SqlParameter[3];
        //        _SqlParameter[0] = new SqlParameter("@PostId", Guid.Parse(_postComment.PostId));
        //        _SqlParameter[1] = new SqlParameter("@PageIndex", _postComment.PageIndex);
        //        _SqlParameter[2] = new SqlParameter("@PageSize", _postComment.PageSize);

        //        DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[usp_GetPostCommentPageWise]", CommandType.StoredProcedure, _SqlParameter);

        //        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //        {
        //            apiResponse.success = 1;
        //            apiResponse.message = "";

        //            // Convert DataTable to a list of anonymous objects
        //            apiResponse.data = ds.Tables[0].AsEnumerable().Select(r => new
        //            {
        //                CommentId = r["CommentId"],
        //                PostId = r["PostId"],
        //                UserId = r["UserId"],
        //                UserName = r["UserName"],
        //                CommentText = r["CommentText"],
        //                SystemDateTime = r["SystemDateTime"]
        //            }).ToList();
        //        }
        //        else
        //        {
        //            apiResponse.success = 0;
        //            apiResponse.message = "No comments found";
        //            apiResponse.data = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        apiResponse.success = 0;
        //        apiResponse.message = ex.Message;
        //    }
        //    return apiResponse;
        //}

        public ApiResponse CommentReplySetup(CommentReply _reply)
        {
            var apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[3];
                _SqlParameter[0] = new SqlParameter("@CommentId", _reply.CommentId);
                _SqlParameter[1] = new SqlParameter("@UserId", _reply.UserId);
                _SqlParameter[2] = new SqlParameter("@ReplyText", _reply.ReplyText);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_CommentReply]", CommandType.StoredProcedure, _SqlParameter);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = Convert.ToInt16(dt.Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(dt.Rows[0]["MSG"]);
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }


        public ApiResponse GetCommentRepliesSetUp(int commentId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[1];
                _SqlParameter[0] = new SqlParameter("@CommentId", commentId);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_GetCommentReplies]", CommandType.StoredProcedure, _SqlParameter);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = 1;
                    apiResponse.data = dt;
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "No replies found";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }


       
        public ApiResponse AddPostLikeSetUp(PostLikeModel _like)
        {
            var apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                SqlParameter[] parameters = new SqlParameter[2];
                parameters[0] = new SqlParameter("@PostId", _like.PostId);
                parameters[1] = new SqlParameter("@UserId",_like.UserId);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_AddPostLike]", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.message = "Liked successfully";
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }

            return apiResponse;
        }


        public ApiResponse AddCommentLikeSetUp(PostLikeModel _like)
        {
            var apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[2];
                parameters[0] = new SqlParameter("@CommentId", _like.CommentId);
                parameters[1] = new SqlParameter("@UserId", _like.UserId);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_AddCommentLike]", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.message = "Liked successfully";
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }

            return apiResponse;
        }
        #region User Related Activity
        public ApiResponse UserActivitySetUp(UserActivity _userActivity)
        {
            apiResponse = new ApiResponse();
            try
            {
                byte[] imageData = null;
                if (!string.IsNullOrEmpty(_userActivity.ImageBs64))
                {
                    imageData = Convert.FromBase64String(_userActivity.ImageBs64);
                }
                SqlParameter[] _SqlParameter = new SqlParameter[10];

                _SqlParameter[0] = new SqlParameter("@UserId", _userActivity.UserId ?? (object)DBNull.Value);
                _SqlParameter[1] = new SqlParameter("@FirstName", string.IsNullOrWhiteSpace(_userActivity.FirstName) ? (object)DBNull.Value : _userActivity.FirstName);
                _SqlParameter[2] = new SqlParameter("@LastName", string.IsNullOrWhiteSpace(_userActivity.LastName) ? (object)DBNull.Value : _userActivity.LastName);
                _SqlParameter[3] = new SqlParameter("@Pwd", string.IsNullOrWhiteSpace(_userActivity.Pwd) ? (object)DBNull.Value : _userActivity.Pwd);

                // FIX: Add SqlDbType to explicitly tell SQL Server this is varbinary, not nvarchar
                _SqlParameter[4] = new SqlParameter("@ImageData",
                    string.IsNullOrWhiteSpace(_userActivity.ImageBs64) ? (object)DBNull.Value : Convert.FromBase64String(_userActivity.ImageBs64)
                )
                {
                    SqlDbType = SqlDbType.VarBinary  // ← THIS FIXES THE ERROR
                };

                _SqlParameter[5] = new SqlParameter("@ImageExtension",
                    string.IsNullOrWhiteSpace(_userActivity.ImageExtension) ? (object)DBNull.Value : _userActivity.ImageExtension
                );
                _SqlParameter[6] = new SqlParameter("@EmailId", _userActivity.EmailId ?? (object)DBNull.Value);
                _SqlParameter[7] = new SqlParameter("@Bio", string.IsNullOrWhiteSpace(_userActivity.Bio) ? (object)DBNull.Value : _userActivity.Bio);
                _SqlParameter[8] = new SqlParameter("@ActionType", _userActivity.ActionType);
                _SqlParameter[9] = new SqlParameter("@UserLocation", string.IsNullOrWhiteSpace(_userActivity.UserLocation) ? (object)DBNull.Value : _userActivity.UserLocation);


                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[UserActivity]", CommandType.StoredProcedure, _SqlParameter);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "UserDetails";
                    foreach (DataRow row in dt.Rows)
                    {
                        if (dt.Columns.Contains("ImageData") && row["ImageData"] != DBNull.Value)
                        {
                            byte[] bytes = (byte[])row["ImageData"];
                            string ext = row["ImageExtension"]?.ToString() ?? "png";
                            row["ImageData"] = $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}";
                        }
                        else
                        {
                            row["ImageData"] = ""; // fallback
                        }
                    }
                    apiResponse.success = 1;
                    apiResponse.message = ds.Tables[0].Rows[0]["MSG"].ToString();
                    apiResponse.data = ds;
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "No data found";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = "something went wrong: " + ex.Message;
            }
            return apiResponse;
        }
        #endregion

        public ApiResponse GetUserProfileSetUp(UserActivity _userActivity)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] _SqlParameter = new SqlParameter[1];



                _SqlParameter[0] = new SqlParameter("@UserId", _userActivity.UserId);
              
                DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[usp_GetUserProfile]", CommandType.StoredProcedure, _SqlParameter);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        apiResponse.success = 1;
                        apiResponse.message = "";
                        apiResponse.data = ds;
                    }
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }





        #region Get Posts pagewise and tag based
        public ApiResponse IndexPost(Indexpost _posts)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                // ✅ FIXED: Added PostId parameter (6 parameters now)
                SqlParameter[] _SqlParameter = new SqlParameter[6];
                _SqlParameter[0] = new SqlParameter("@PageIndex", _posts.PageIndex);
                _SqlParameter[1] = new SqlParameter("@PageSize", _posts.PageSize);
                _SqlParameter[2] = new SqlParameter("@Mention", _posts.Mention ?? (object)DBNull.Value);
                _SqlParameter[3] = new SqlParameter("@Category", _posts.Category ?? (object)DBNull.Value);
                _SqlParameter[4] = new SqlParameter("@UserId", _posts.UserId ?? (object)DBNull.Value);
                _SqlParameter[5] = new SqlParameter("@PostId", _posts.PostId ?? (object)DBNull.Value); // ✅ NEW

                DataSet ds = _DAL.ExecuteCommandGetDataSet("[dbo].[GetPostPageWise]", CommandType.StoredProcedure, _SqlParameter);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        apiResponse.success = 1;
                        apiResponse.message = "";
                        apiResponse.data = ds;
                    }
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }
        #endregion



        public ApiResponse AddNotificationSetUp(NotificationModel notification)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                SqlParameter[] parameters = new SqlParameter[6];
                parameters[0] = new SqlParameter("@NotificationId", notification.NotificationId);
                parameters[1] = new SqlParameter("@UserId", notification.UserId);
                parameters[2] = new SqlParameter("@SenderId", notification.SenderId);
                parameters[3] = new SqlParameter("@PostId", string.IsNullOrEmpty(notification.PostId) ? (object)DBNull.Value : Guid.Parse(notification.PostId));
                parameters[4] = new SqlParameter("@CommentId", notification.CommentId ?? (object)DBNull.Value);
                parameters[5] = new SqlParameter("@Message", notification.Message);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_AddNotification]", CommandType.StoredProcedure, parameters);

                if (dt.Rows.Count > 0)
                {
                    apiResponse.success = Convert.ToInt16(dt.Rows[0]["Success"]);
                    apiResponse.message = Convert.ToString(dt.Rows[0]["MSG"]);
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "Failed to add notification";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }

            return apiResponse;
        }
        // Fetch notifications
        // Replace GetUserNotifications in your API's UserDemRecord.cs
        // Location: SuggestFeaturesAPI.DataBaseAccess.UserDemRecord

        public ApiResponse GetUserNotifications(string userId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@UserId", userId);

                DataTable dt = _DAL.ExecuteCommand("usp_GetUserNotifications", CommandType.StoredProcedure, parameters);

                List<NotificationModel> list = new List<NotificationModel>();

                foreach (DataRow row in dt.Rows)
                {
                    // ✅ Get Link from database, with fallback logic
                    string link = row["Link"]?.ToString();

                    if (string.IsNullOrEmpty(link))
                    {
                        string postId = row["PostId"]?.ToString();
                        string senderId = row["SenderId"]?.ToString();

                        if (!string.IsNullOrEmpty(postId))
                        {
                            link = "/Home/PostDetails?id=" + postId;
                        }
                        else if (!string.IsNullOrEmpty(senderId))
                        {
                            link = "/Home/Messages";
                        }
                        else
                        {
                            link = "#";
                        }
                    }

                    // ✅ Get sender profile data
                    byte[] senderImageData = null;
                    if (row["SenderImageData"] != DBNull.Value)
                    {
                        senderImageData = (byte[])row["SenderImageData"];
                    }

                    list.Add(new NotificationModel
                    {
                        NotificationId = row["NotificationId"].ToString(),
                        UserId = row["UserId"].ToString(),
                        SenderId = row["SenderId"]?.ToString(),
                        PostId = row["PostId"]?.ToString(),
                        CommentId = row["CommentId"]?.ToString(),
                        Message = row["Message"].ToString(),
                        IsRead = Convert.ToBoolean(row["IsRead"]),
                        SystemDateTime = Convert.ToDateTime(row["SystemDateTime"]),
                        Link = link,
                        // ✅ NEW: Sender info
                        SenderFirstName = row["SenderFirstName"]?.ToString(),
                        SenderLastName = row["SenderLastName"]?.ToString(),
                        SenderImageData = senderImageData,
                        SenderImageExtension = row["SenderImageExtension"]?.ToString()
                    });
                }

                apiResponse.success = 1;
                apiResponse.data = list;

                System.Diagnostics.Debug.WriteLine($"✅ GetUserNotifications: Returning {list.Count} notifications with sender info");
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ GetUserNotifications error: {ex.Message}");
            }
            return apiResponse;
        }

        public ApiResponse MarkNotificationsRead(string userId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@UserId", userId);

                DataTable dt = _DAL.ExecuteCommand("usp_MarkNotificationsRead", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.message = "Marked read";
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }

        // Mark all notifications read for user
        public ApiResponse CreateNotification(string userId, string senderId, string postId, string commentId, string message,string link)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[6];
   
                parameters[0] = new SqlParameter("@UserId", userId);
                parameters[1] = new SqlParameter("@SenderId", senderId);
                parameters[2] = new SqlParameter("@PostId", (object)postId ?? DBNull.Value);
                parameters[3] = new SqlParameter("@CommentId", (object)commentId ?? DBNull.Value);
                parameters[4] = new SqlParameter("@Message", message);
                parameters[5] = new SqlParameter("@Link", link);

                DataTable dt = _DAL.ExecuteCommand("usp_CreateNotification", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.message = "Notification saved";
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }


    public ApiResponse CreateConversationSetUp(CreateConversation _createConversation)
    {
        apiResponse = new ApiResponse();
        try
        {
            _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

            // Prepare parameters for SP
            SqlParameter[] parameters = new SqlParameter[3];
            parameters[0] = new SqlParameter("@UserId1", new Guid(_createConversation.UserId1));
            parameters[1] = new SqlParameter("@UserId2", new Guid(_createConversation.UserId2));
            parameters[2] = new SqlParameter("@ConversationId", SqlDbType.UniqueIdentifier);
            parameters[2].Direction = ParameterDirection.Output;

            // Execute SP
            _DAL.ExecuteCommand("usp_CreateConversation", CommandType.StoredProcedure, parameters);

            // Get the ConversationId returned by SP
            Guid conversationId = (Guid)parameters[2].Value;

            // Return success
            apiResponse.success = 1;
            apiResponse.data = new { ConversationId = conversationId };
        }
        catch (Exception ex)
        {
            apiResponse.success = 0;
            apiResponse.message = ex.Message;
        }
        return apiResponse;
    }


        public ApiResponse SendMessageSetUp(SendMessage _sendMessage)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[4];
                parameters[0] = new SqlParameter("@FromUserId", _sendMessage.FromUserId);
                parameters[1] = new SqlParameter("@ToUserId", _sendMessage.ToUserId);
                parameters[2] = new SqlParameter("@Text", _sendMessage.Text);
                parameters[3] = new SqlParameter("@ConversationId", _sendMessage.ConversationId);


                DataTable dt = _DAL.ExecuteCommand("usp_SendMessage", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }
        public ApiResponse GetUserConversationSetUp(GetUserConversation _getUserConversation)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@UserId", _getUserConversation.UserId);
       


                DataTable dt = _DAL.ExecuteCommand("usp_GetUserConversations", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }
        public ApiResponse GetConversationMessagesSetUp(GetConversationMessages _getConversationMessages)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
   
                parameters[0] = new SqlParameter("@ConversationId", _getConversationMessages.ConversationId);


                DataTable dt = _DAL.ExecuteCommand("usp_GetConversationMessages", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }

        public ApiResponse MarkMessagesReadSetUp(GetUserConversation _getUserConversation)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[2];

                parameters[0] = new SqlParameter("@ConversationId", _getUserConversation.ConversationId);
                parameters[1] = new SqlParameter("@UserId", _getUserConversation.UserId);



                DataTable dt = _DAL.ExecuteCommand("usp_MarkMessagesRead", CommandType.StoredProcedure, parameters);

                apiResponse.success = 1;
                apiResponse.data = dt;
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
            }
            return apiResponse;
        }
        // Add these methods to your UserDemRecord.cs in the API project
        // Location: SuggestFeaturesAPI.DataBaseAccess namespace

        // ✅ Get Post Owner from PostDetails table
        public ApiResponse GetPostOwnerSetUp(string postId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@PostId", Guid.Parse(postId));

                DataTable dt = _DAL.ExecuteCommand("usp_GetPostOwner", CommandType.StoredProcedure, parameters);

                if (dt.Rows.Count > 0 && dt.Rows[0]["OwnerId"] != DBNull.Value)
                {
                    apiResponse.success = 1;
                    apiResponse.data = dt.Rows[0]["OwnerId"].ToString();
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "Post owner not found";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ GetPostOwnerSetUp error: {ex.Message}");
            }
            return apiResponse;
        }

        // ✅ Get Comment Owner from PostComments table
        public ApiResponse GetCommentOwnerSetUp(string commentId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@CommentId", int.Parse(commentId));

                DataTable dt = _DAL.ExecuteCommand("usp_GetCommentOwner", CommandType.StoredProcedure, parameters);

                if (dt.Rows.Count > 0 && dt.Rows[0]["UserId"] != DBNull.Value)
                {
                    apiResponse.success = 1;
                    apiResponse.data = dt.Rows[0]["UserId"].ToString();
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "Comment owner not found";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ GetCommentOwnerSetUp error: {ex.Message}");
            }
            return apiResponse;
        }

        // Add this to your UserDemRecord.cs file (replace existing MyPostsSetUp method)

        // Add this to your UserDemRecord.cs file (replace existing MyPostsSetUp method)

        public ApiResponse MyPostsSetUp(MyPosts _myPosts)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                byte[] imageData = null;
                if (!string.IsNullOrEmpty(_myPosts.ImageBs64))
                {
                    imageData = Convert.FromBase64String(_myPosts.ImageBs64);
                }

                SqlParameter[] _SqlParameter = new SqlParameter[9];
                _SqlParameter[0] = new SqlParameter("@UserId", _myPosts.UserId ?? "");
                _SqlParameter[1] = new SqlParameter("@ActionType", _myPosts.ActionType ?? "");
                _SqlParameter[2] = new SqlParameter("@PostId", _myPosts.PostId ?? (object)DBNull.Value);
                _SqlParameter[3] = new SqlParameter("@Title", _myPosts.Title ?? (object)DBNull.Value);
                _SqlParameter[4] = new SqlParameter("@PostContent", _myPosts.PostContent ?? (object)DBNull.Value);
                _SqlParameter[5] = new SqlParameter("@Mention", _myPosts.Mention ?? (object)DBNull.Value);
                _SqlParameter[6] = new SqlParameter("@Category", _myPosts.Category ?? (object)DBNull.Value);
                _SqlParameter[7] = new SqlParameter("@ImageData", imageData ?? (object)DBNull.Value) { SqlDbType = SqlDbType.VarBinary };
                _SqlParameter[8] = new SqlParameter("@ImageExtension", _myPosts.ImageExtension ?? (object)DBNull.Value);

                DataTable dt = _DAL.ExecuteCommand("[dbo].[usp_MyPosts]", CommandType.StoredProcedure, _SqlParameter);

                if (_myPosts.ActionType == "GetUserPosts")
                {
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        apiResponse.success = 1;
                        apiResponse.message = "Posts loaded";
                        apiResponse.data = dt;
                        apiResponse.TotalCount = dt.Rows.Count;
                    }
                    else
                    {
                        apiResponse.success = 0;
                        apiResponse.message = "No posts found";
                        apiResponse.data = null;
                        apiResponse.TotalCount = 0;
                    }
                }
                else if (_myPosts.ActionType == "DELETE" || _myPosts.ActionType == "UpdatePost")
                {
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        apiResponse.success = Convert.ToInt32(dt.Rows[0]["Success"]);
                        apiResponse.message = dt.Rows[0]["MSG"].ToString();
                        apiResponse.data = null;
                        apiResponse.TotalCount = 0;
                    }
                    else
                    {
                        apiResponse.success = 0;
                        apiResponse.message = "Operation failed";
                        apiResponse.data = null;
                        apiResponse.TotalCount = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                apiResponse.data = null;
                apiResponse.TotalCount = 0;
            }

            return apiResponse;
        }

        // ✅ Add this method to UserDemRecord.cs in your API project
        // Location: SuggestFeaturesAPI.DataBaseAccess.UserDemRecord

        public ApiResponse GetPostIdFromCommentSetUp(string commentId)
        {
            apiResponse = new ApiResponse();
            try
            {
                _DAL = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@CommentId", int.Parse(commentId));

                DataTable dt = _DAL.ExecuteCommand("usp_GetPostIdFromComment", CommandType.StoredProcedure, parameters);

                if (dt.Rows.Count > 0 && dt.Rows[0]["PostId"] != DBNull.Value)
                {
                    apiResponse.success = 1;
                    apiResponse.data = dt.Rows[0]["PostId"].ToString();
                }
                else
                {
                    apiResponse.success = 0;
                    apiResponse.message = "PostId not found for this comment";
                }
            }
            catch (Exception ex)
            {
                apiResponse.success = 0;
                apiResponse.message = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ GetPostIdFromCommentSetUp error: {ex.Message}");
            }
            return apiResponse;
        }

    }
}
