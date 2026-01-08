using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using DBAccess;
using SuggestAFeaturesApp.Models;

namespace SuggestFeaturesApp.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string conversationId, string fromUserId, string toUserId, string text)
        {
            try
            {
                Guid senderId = Guid.Parse(fromUserId);
                DAL dal = new DAL(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
                SqlParameter[] p = new SqlParameter[1];
                p[0] = new SqlParameter("@UserId", senderId);
                DataTable dt = dal.ExecuteCommand("usp_GetUserMessagesById", CommandType.StoredProcedure, p);

                string firstName = "";
                string lastName = "";
                byte[] imageData = null;
                string imageExt = "";

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    firstName = row["FirstName"]?.ToString() ?? "";
                    lastName = row["LastName"]?.ToString() ?? "";
                    if (row["ImageData"] != DBNull.Value)
                        imageData = (byte[])row["ImageData"];
                    imageExt = row["ImageExtension"]?.ToString() ?? "";
                }

                var msg = new GetConversationMessages
                {
                    ConversationId = conversationId,
                    MessageId = Guid.NewGuid().ToString(),
                    FromUserId = fromUserId,
                    ToUserId = toUserId,
                    FirstName = firstName,
                    LastName = lastName,
                    ImageData = imageData,
                    ImageExtension = imageExt,
                    Text = text,
                    DateSent = DateTime.Now,
                    IsRead = false
                };

                await Clients.Group(conversationId).ReceiveMessage(msg);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("SendMessage Error: " + ex.Message);
            }
        }

        public async Task JoinGroup(string conversationId)
        {
            if (!string.IsNullOrWhiteSpace(conversationId))
                await Groups.Add(Context.ConnectionId, conversationId);
        }

        // ✅ MINIMAL VERSION - Only adds user to personal group (NO DATABASE CALLS)
        public override async Task OnConnected()
        {
            try
            {
                var userId = Context.QueryString["userId"];
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    // ✅ This is ALL you need for new conversations to work
                    await Groups.Add(Context.ConnectionId, $"user_{userId}");
                    System.Diagnostics.Debug.WriteLine($"✅ User {userId} connected to personal group");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ OnConnected Error: {ex.Message}");
            }

            await base.OnConnected();
        }

        public override async Task OnDisconnected(bool stopCalled)
        {
            await base.OnDisconnected(stopCalled);
        }

        public override async Task OnReconnected()
        {
            try
            {
                var userId = Context.QueryString["userId"];
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    await Groups.Add(Context.ConnectionId, $"user_{userId}");
                    System.Diagnostics.Debug.WriteLine($"✅ User {userId} reconnected");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ OnReconnected Error: {ex.Message}");
            }

            await base.OnReconnected();
        }
        public async Task SendNotification(string toUserId, string message, string link)
        {
            try
            {
                var notification = new
                {
                    NotificationId = Guid.NewGuid().ToString(),
                    Message = message,
                    Link = link,
                    IsRead = false,
                    SystemDateTime = DateTime.Now
                };

                // Send to user's personal group
                await Clients.Group($"user_{toUserId}").receiveNotification(notification);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("SendNotification Error: " + ex.Message);
            }
        }

    }
}