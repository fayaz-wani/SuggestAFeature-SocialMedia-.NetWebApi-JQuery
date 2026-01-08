// Helper functions
function escapeHtml(text) {
    if (text === null || typeof text === "undefined") return "";
    return String(text).replace(/[&<>"']/g, function (m) {
        return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#039;" }[m];
    });
}

function escapeAttr(val) {
    if (val === null || typeof val === "undefined") return "";
    return String(val).replace(/"/g, "&quot;").replace(/'/g, "&#039;");
}

function formatDate(dt) {
    try {
        var d = new Date(dt);
        if (isNaN(d.getTime())) return "";
        return d.toLocaleString();
    } catch (e) { return ""; }
}

function tryParseJson(s) {
    try { return JSON.parse(s); } catch (e) { return null; }
}

function scrollToBottom() {
    var $box = $("#chatMessages");
    if ($box && $box.length) $box.scrollTop($box[0].scrollHeight);
}

// State
var currentConversationId = urlConversationId || "";
var currentOtherUserId = "";
var renderedMessageIds = {}; // Track rendered messages by ID
var isSendingMessage = false; // Prevent duplicate sends

$(document).ready(function () {
    loadUserConversations();

    // conversation click
    $(document).on("click", ".conversation-item", function () {
        $(".conversation-item").removeClass("active");
        $(this).addClass("active");

        currentConversationId = $(this).data("conversationid") || "";
        currentOtherUserId = $(this).data("userid") || "";

        var user = {
            FirstName: $(this).data("firstname") || "",
            LastName: $(this).data("lastname") || "",
            ImageData: $(this).data("imagedata") || "",
            ImageExtension: $(this).data("imageextension") || "",
            Bio: $(this).data("bio") || ""
        };

        setChatHeader(user);
        loadConversationMessages(currentConversationId);

        // Clear unread badge immediately when clicking conversation
        $(this).find(".unread-badge").remove();
        
        // ✅ Also reload header badge count
        if (typeof loadHeaderUnreadCount === 'function') {
            loadHeaderUnreadCount(true);
        }
    });

    // send
    $("#sendBtn").on("click", sendMessage);
    $("#messageInput").on("keypress", function (e) {
        if (e.which === 13 && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    });
});

function loadUserConversations() {
    $.ajax({
        url: "/Home/GetUserConversation",
        type: "POST",
        data: { UserId: loggedUser },
        success: function (res) {
            var data = (typeof res === "string") ? tryParseJson(res) : res;
            if (!data) { console.error("Invalid GetUserConversation response", res); return; }
            var list = (data.success === 1 && data.data) ? data.data : (Array.isArray(data) ? data : (data.data || []));
            renderConversationList(list);
        },
        error: function (xhr, status, err) {
            console.error("GetUserConversation error:", status, err, xhr.responseText);
        }
    });
}

function renderConversationList(list) {
    var $c = $("#chatListBody");
    $c.empty();
    if (!list || list.length === 0) {
        $c.html("<div style='padding:18px;color:var(--muted)'>No conversations</div>");
        return;
    }

    list.forEach(function (row, i) {
        var firstName = row.FirstName || "";
        var lastName = row.LastName || "";
        var fullName = (firstName + " " + lastName).trim();
        var initial = fullName ? fullName.charAt(0).toUpperCase() : "U";

        var imgHtml = "";
        if (row.ImageData) {
            imgHtml = `<img class="conv-avatar" src="data:image/${row.ImageExtension};base64,${row.ImageData}" />`;
        } else {
            imgHtml = `<div class="conv-avatar-placeholder">${escapeHtml(initial)}</div>`;
        }

        var preview = escapeHtml(row.LastMessage || "No messages yet");
        var badge = (row.UnreadCount > 0) ? `<div class="unread-badge">${row.UnreadCount}</div>` : "";

        var $item = $(`
        <div class="conversation-item"
            data-conversationid="${escapeAttr(row.ConversationId || '')}"
            data-userid="${escapeAttr(row.OtherUserId || row.UserId || '')}"
            data-firstname="${escapeAttr(firstName)}"
            data-lastname="${escapeAttr(lastName)}"
            data-imagedata="${escapeAttr(row.ImageData || '')}"
            data-imageextension="${escapeAttr(row.ImageExtension || '')}"
            data-bio="${escapeAttr(row.Bio || '')}">
            ${imgHtml}
            <div class="conv-details">
                <div class="conv-name">${escapeHtml(fullName)}</div>
                <div class="conv-last">${preview}</div>
            </div>
            <div class="conv-right">${badge}</div>
        </div>
        `);

        $c.append($item);

        if (i === 0 && !currentConversationId) {
            $item.addClass("active");
            currentConversationId = row.ConversationId || "";
            currentOtherUserId = row.OtherUserId || row.UserId || "";
            setChatHeader({
                FirstName: firstName,
                LastName: lastName,
                ImageData: row.ImageData,
                ImageExtension: row.ImageExtension,
                Bio: row.Bio
            });
            setTimeout(function () {
                if (currentConversationId) loadConversationMessages(currentConversationId);
            }, 40);
        }
    });

    if (urlConversationId) {
        var target = $(`.conversation-item[data-conversationid="${urlConversationId}"]`);
        if (target.length) { target.trigger("click"); }
    }
}

function setChatHeader(user) {
    var firstName = user.FirstName || "";
    var lastName = user.LastName || "";
    var fullName = (firstName + " " + lastName).trim() || "Unknown";
    var imgHtml = "";
    if (user.ImageData) {
        imgHtml = `<img class="avatar" src="data:image/${user.ImageExtension};base64,${user.ImageData}" />`;
    } else {
        var initial = (firstName || fullName).charAt(0).toUpperCase() || "U";
        imgHtml = `<div class="avatar-placeholder">${escapeHtml(initial)}</div>`;
    }
    var bioHtml = user.Bio ? `<div class="bio">${escapeHtml(user.Bio)}</div>` : `<div class="bio" style="color:var(--muted)">Active</div>`;
    $("#chatHeader").html(`<div style="display:flex;align-items:center;gap:12px"><div>${imgHtml}</div><div class="meta"><div class="name">${escapeHtml(fullName)}</div>${bioHtml}</div></div>`);
}

function loadConversationMessages(conversationId) {
    if (!conversationId) return;

    $.ajax({
        url: "/Home/GetConversationMessages",
        type: "POST",
        data: { ConversationId: conversationId },
        success: function (res) {
            var data = tryParseJson(res) || res;
            renderedMessageIds = {}; // Reset tracked messages
            renderMessages((data.success === 1 && data.data) ? data.data : (data.data || []));

            // Mark messages as read
            markMessagesRead(conversationId);

            // Join SignalR group after messages are loaded
            if ($.connection && $.connection.chatHub && $.connection.chatHub.server.joinGroup) {
                $.connection.chatHub.server.joinGroup(conversationId);
            }
        }
    });
}

function renderMessages(list) {
    var $m = $("#chatMessages");
    $m.empty();

    if (!list || list.length === 0) {
        $m.html("<div style='padding:18px;color:var(--muted)'>Start chatting…</div>");
        return;
    }

    list.forEach(function (msg) {
        var fromId = (msg.FromUserId || "").toString();
        var mine = (fromId.toLowerCase() === (loggedUser || "").toLowerCase());

        var msgId = msg.MessageId || msg.Id || (msg.DateSent + fromId + msg.Text);
        renderedMessageIds[msgId] = true;

        var imgHtml = "";
        if (msg.ImageData) {
            imgHtml = `<img class="msg-avatar" src="data:image/${msg.ImageExtension};base64,${msg.ImageData}" />`;
        } else {
            var letter = (msg.FirstName || (mine ? sessionUserFirstName : "?")).charAt(0).toUpperCase();
            imgHtml = `<div class="msg-avatar-placeholder">${escapeHtml(letter)}</div>`;
        }

        var bubbleClass = mine ? "msg-bubble me" : "msg-bubble you";
        var bubble = `<div class="${bubbleClass}">${escapeHtml(msg.Text)}</div>`;
        var timeTxt = msg.DateSent ? formatDate(msg.DateSent) : "";
        var time = `<div class="msg-time">${escapeHtml(timeTxt)}</div>`;

        var html = mine ? `
            <div class="msg-row msg-right" data-msgid="${escapeAttr(msgId)}">
                <div class="msg-block">${bubble}${time}</div>
                ${imgHtml}
            </div>` : `
            <div class="msg-row msg-left" data-msgid="${escapeAttr(msgId)}">
                ${imgHtml}
                <div class="msg-block">${bubble}${time}</div>
            </div>`;

        $m.append(html);
    });

    scrollToBottom();
}

function renderSingleMessage(msg) {
    var fromId = (msg.FromUserId || "").toString();
    var mine = (fromId.toLowerCase() === (loggedUser || "").toLowerCase());

    var msgId = msg.MessageId || msg.Id || (msg.DateSent + fromId + msg.Text);
    if (renderedMessageIds[msgId]) {
        console.log("Message already rendered:", msgId);
        return;
    }
    renderedMessageIds[msgId] = true;

    var imgHtml = "";

    if (mine) {
        if (sessionUserImageData && sessionUserImageData.length) {
            imgHtml = `<img class="msg-avatar" src="data:image/${sessionUserImageExt};base64,${sessionUserImageData}" />`;
        } else {
            var initial = (sessionUserFirstName || "U").charAt(0).toUpperCase();
            imgHtml = `<div class="msg-avatar-placeholder">${escapeHtml(initial)}</div>`;
        }
    } else {
        var receiverImageData = msg.ProfileImageData || msg.ImageData;
        var receiverImageExt = msg.ProfileImageExtension || msg.ImageExtension;

        if (receiverImageData && receiverImageData.length) {
            imgHtml = `<img class="msg-avatar" src="data:image/${receiverImageExt};base64,${receiverImageData}" />`;
        } else {
            var initial = (msg.FirstName || "?").charAt(0).toUpperCase();
            imgHtml = `<div class="msg-avatar-placeholder">${escapeHtml(initial)}</div>`;
        }
    }

    var bubbleClass = mine ? 'msg-bubble me' : 'msg-bubble you';
    var bubble = `<div class="${bubbleClass}">${escapeHtml(msg.Text)}</div>`;
    var time = `<div class="msg-time">${formatDate(msg.DateSent)}</div>`;

    var html = mine ? `
        <div class="msg-row msg-right" data-msgid="${escapeAttr(msgId)}">
            <div class="msg-block">${bubble}${time}</div>
            ${imgHtml}
        </div>` : `
        <div class="msg-row msg-left" data-msgid="${escapeAttr(msgId)}">
            ${imgHtml}
            <div class="msg-block">${bubble}${time}</div>
        </div>`;

    $("#chatMessages").append(html);
    scrollToBottom();
}

function sendMessage() {
    console.log("sendMessage triggered");

    if (isSendingMessage) {
        console.log("Already sending message, ignoring...");
        return;
    }

    var text = $("#messageInput").val().trim();
    if (!text) return;
    if (!currentConversationId) { alert("Select a conversation first"); return; }

    $("#messageInput").val("");
    isSendingMessage = true;

    // ✅ DON'T render locally - let SignalR do it
    console.log("Sending message via AJAX...");

    $.ajax({
        url: "/Home/SendMessage",
        type: "POST",
        data: {
            ConversationId: currentConversationId,
            FromUserId: loggedUser,
            ToUserId: currentOtherUserId,
            Text: text
        },
        success: function (res) {
            console.log("SendMessage success - SignalR will render the message");
            // Don't render here - SignalR will do it
        },
        error: function (xhr, status, err) {
            console.error("SendMessage error:", status, err, xhr.responseText);
            alert("Failed to send message. Please try again.");
        },
        complete: function () {
            isSendingMessage = false;
        }
    });
}

function updateConversationListPreview(conversationId, messageText, fromUserId) {
    var item = $(`.conversation-item[data-conversationid="${conversationId}"]`);

    if (item.length) {
        item.find(".conv-last").text(messageText);

        if (fromUserId !== loggedUser && !item.hasClass("active")) {
            var badge = item.find(".unread-badge");
            if (badge.length) {
                var count = parseInt(badge.text() || "0", 10) + 1;
                badge.text(count);
            } else {
                item.find(".conv-right").html('<div class="unread-badge">1</div>');
            }
        }

        item.prependTo("#chatListBody");
    }
}

// SignalR initialization
// SignalR initialization
$(function () {
    var chatHub = $.connection.chatHub;

    chatHub.client.receiveMessage = function (conversationId, fromUserId, toUserId, text, dateSent, firstName, lastName, imageData, imageExt, bio) {
        console.log("🔔 SignalR receiveMessage:", {
            conversationId: conversationId,
            fromUserId: fromUserId,
            toUserId: toUserId,
            text: text,
            firstName: firstName || "MISSING",
            imageData: imageData ? "YES" : "NO",
            loggedUser: loggedUser,
            "Am I sender?": fromUserId === loggedUser,
            "Am I receiver?": toUserId === loggedUser
        });

        var $item = $(`.conversation-item[data-conversationid="${conversationId}"]`);

        if ($item.length) {
            console.log("✅ Conversation exists, updating...");
            $item.find(".conv-last").text(text);

            if (conversationId !== currentConversationId) {
                var badge = $item.find(".unread-badge");
                var count = parseInt(badge.text() || "0", 10) + 1;
                if (badge.length) {
                    badge.text(count);
                } else {
                    $item.find(".conv-right").html(`<div class="unread-badge">${count}</div>`);
                }
            }

            $item.prependTo("#chatListBody");
        } else {
            console.log("❌ Conversation does NOT exist - checking if should create...");
            console.log("Receiver check:", {
                toUserId: toUserId,
                loggedUser: loggedUser,
                match: toUserId && loggedUser && toUserId.toLowerCase() === loggedUser.toLowerCase()
            });

            // NEW CONVERSATION - Create item ONLY if I'm the receiver
            if (toUserId && loggedUser && toUserId.toLowerCase() === loggedUser.toLowerCase()) {
                console.log("🎉 Creating new conversation item!");

                var fullName = ((firstName || "Unknown") + " " + (lastName || "")).trim();
                var initial = fullName.charAt(0).toUpperCase() || "U";

                var imgHtml = "";
                if (imageData && imageData.length > 0) {
                    imgHtml = `<img class="conv-avatar" src="data:image/${escapeAttr(imageExt)};base64,${escapeAttr(imageData)}" />`;
                } else {
                    imgHtml = `<div class="conv-avatar-placeholder">${escapeHtml(initial)}</div>`;
                }

                var $newItem = $(`
                <div class="conversation-item"
                    data-conversationid="${escapeAttr(conversationId)}"
                    data-userid="${escapeAttr(fromUserId || '')}"
                    data-firstname="${escapeAttr(firstName || '')}"
                    data-lastname="${escapeAttr(lastName || '')}"
                    data-imagedata="${escapeAttr(imageData || '')}"
                    data-imageextension="${escapeAttr(imageExt || '')}"
                    data-bio="${escapeAttr(bio || '')}">
                    ${imgHtml}
                    <div class="conv-details">
                        <div class="conv-name">${escapeHtml(fullName)}</div>
                        <div class="conv-last">${escapeHtml(text)}</div>
                    </div>
                    <div class="conv-right"><div class="unread-badge">1</div></div>
                </div>
                `);

                $("#chatListBody").find("div[style*='No conversations']").remove();
                $("#chatListBody").prepend($newItem);
                console.log("✅ New item added to DOM");
            } else {
                console.log("⏭️ Skipping item creation (I'm the sender)");
            }
        }

        // Render message in chat if it's the active conversation
        if (conversationId === currentConversationId) {
            console.log("💬 Rendering message for active conversation");

            renderSingleMessage({
                MessageId: dateSent + fromUserId + text,
                FromUserId: fromUserId,
                Text: text,
                DateSent: dateSent,
                FirstName: firstName || "?",
                LastName: lastName || "",
                ImageData: imageData || "",
                ImageExtension: imageExt || "",
                ProfileImageData: imageData || "",
                ProfileImageExtension: imageExt || ""
            });

            if (toUserId && loggedUser && toUserId.toLowerCase() === loggedUser.toLowerCase()) {
                markMessagesRead(conversationId);
            }
        }

        if (typeof loadHeaderUnreadCount === 'function') {
            loadHeaderUnreadCount(true);
        }
    };

    // ✅ CRITICAL: Set userId BEFORE starting connection
    $.connection.hub.qs = { "userId": loggedUser };

    $.connection.hub.start().done(function () {
        console.log("✅ SignalR connected successfully with userId:", loggedUser);
        console.log("📍 Joined personal group: user_" + loggedUser);

        if (currentConversationId && chatHub.server.joinGroup) {
            chatHub.server.joinGroup(currentConversationId);
            console.log("📍 Joined conversation group:", currentConversationId);
        }
    }).fail(function (error) {
        console.error("❌ SignalR connection failed:", error);
    });
});

function markMessagesRead(conversationId) {
    if (!conversationId || !loggedUser) return;

    $.ajax({
        url: "/Home/MarkMessagesRead",
        type: "POST",
        data: {
            ConversationId: conversationId,
            UserId: loggedUser
        },
        success: function (res) {
            var item = $(`.conversation-item[data-conversationid="${conversationId}"]`);
            item.find(".unread-badge").remove();
            
            // ✅ Update header badge count
            if (typeof loadHeaderUnreadCount === 'function') {
                loadHeaderUnreadCount(true);
            }
        },
        error: function (xhr, status, err) {
            console.error("MarkMessagesRead error:", status, err);
        }
    });
}