// _PartialHeader.js (USES SHARED SIGNALR CONNECTION)

// Logged-in user ID coming from Razor/session
var loggedUserId = window.sessionUserId || "";
console.log("[Header] Logged-in user ID:", loggedUserId);

// Current badge count in memory (start at 0)
var headerBadgeCount = 0;

// --------------------------------------------------
// IMPORTANT: We'll hook into the EXISTING SignalR connection
// from the main chat instead of creating a new one
// --------------------------------------------------

// Wait for jQuery and SignalR to be ready
$(document).ready(function () {
    console.log("[Header] Initializing header badge system");

    // Load initial unread count immediately
    loadHeaderUnreadCount();

    // Try to attach to SignalR immediately if it exists
    attemptSignalRSetup();

    // Also check every 100ms for faster detection (reduced from 500ms)
    var signalrCheckInterval = setInterval(function () {
        attemptSignalRSetup();
    }, 100);

    // Clear interval once connected
    function attemptSignalRSetup() {
        if (typeof $.connection !== 'undefined' && $.connection.chatHub) {
            console.log("[Header] ✓ Found SignalR chatHub!");
            clearInterval(signalrCheckInterval);

            // Hook into the existing receiveMessage event immediately
            setupSignalRListener();

            // If connection is already established, we're good
            if ($.connection.hub.state === $.signalR.connectionState.connected) {
                console.log("[Header] ✓ SignalR already connected!");
            } else {
                console.log("[Header] Waiting for SignalR to connect...");
                // Listen for when connection completes
                $.connection.hub.stateChanged(function (change) {
                    if (change.newState === $.signalR.connectionState.connected) {
                        console.log("[Header] ✓ SignalR connected!");
                    }
                });
            }

            return true;
        }
        return false;
    }

    // Timeout after 5 seconds (reduced from 10)
    setTimeout(function () {
        clearInterval(signalrCheckInterval);
        if (typeof $.connection === 'undefined' || !$.connection.chatHub) {
            console.warn("[Header] SignalR connection not found after 5s, using polling fallback");
            // Fallback: Poll every 20 seconds
            setInterval(function () {
                loadHeaderUnreadCount(true);
            }, 20000);
        }
    }, 5000);
});

// --------------------------------------------------
// Set up SignalR listener on existing connection
// --------------------------------------------------
function setupSignalRListener() {
    // Get reference to existing chat hub
    var chatHub = $.connection.chatHub;

    if (!chatHub) {
        console.error("[Header] chatHub not found!");
        return;
    }

    console.log("[Header] Setting up receiveMessage listener on existing connection");

    // Store original receiveMessage handler if it exists
    var originalReceiveMessage = chatHub.client.receiveMessage;

    // Wrap the original handler to add our badge update logic
    chatHub.client.receiveMessage = function (conversationId, fromUserId, toUserId, text, dateSent, firstName, lastName, imageData, imageExt, bio) {
        console.log("[Header] SignalR receiveMessage intercepted:", {
            conversationId,
            fromUserId,
            toUserId,
            loggedUserId
        });

        // Call original handler first (for main chat functionality)
        if (originalReceiveMessage) {
            originalReceiveMessage.apply(this, arguments);
        }

        // Check if this message is for the logged-in user
        if (toUserId && loggedUserId && toUserId.toLowerCase() === loggedUserId.toLowerCase()) {
            console.log("[Header] ✓ New message for logged user - Updating badge INSTANTLY");

            // INSTANT UPDATE: Increment badge count immediately (no delay!)
            headerBadgeCount++;
            updateHeaderBadge(headerBadgeCount);

            console.log("[Header] Badge incremented to:", headerBadgeCount);

            // Sync with server after 500ms (reduced from 1000ms)
            setTimeout(function () {
                console.log("[Header] Syncing with server...");
                loadHeaderUnreadCount(true);
            }, 500);
        } else {
            console.log("[Header] ✗ Message not for this user (fromUserId=" + fromUserId + ", toUserId=" + toUserId + ")");
        }
    };

    console.log("[Header] ✓ SignalR listener configured successfully");
}

// --------------------------------------------------
// Load unread conversation count from API
// --------------------------------------------------
function loadHeaderUnreadCount(forceUpdateBadge) {
    console.log("[Header] Loading unread conversation count for user:", loggedUserId);

    if (!loggedUserId) {
        console.warn("[Header] No logged user ID available");
        return;
    }

    $.ajax({
        url: '/Home/GetUserConversation',
        type: 'POST',
        data: { UserId: loggedUserId },
        success: function (response) {
            try {
                console.log("[Header] GetUserConversation RAW response:", response);
                console.log("[Header] Response type:", typeof response);

                // Parse response if it's a string
                var data = (typeof response === "string") ? JSON.parse(response) : response;
                console.log("[Header] Parsed data:", data);

                // Extract conversations array
                var conversations = data.data || data.Data || [];
                console.log("[Header] Conversations array:", conversations);
                console.log("[Header] Is array?", Array.isArray(conversations));
                console.log("[Header] Conversations length:", conversations.length);

                var totalUnread = 0;

                if (!Array.isArray(conversations)) {
                    console.error("[Header] Invalid response format - conversations is not an array:", conversations);
                    return;
                }

                // Calculate total unread messages
                conversations.forEach(function (c, index) {
                    console.log("[Header] Processing conversation", index + 1, "of", conversations.length);
                    console.log("[Header] Conversation object:", c);

                    // Try both property name variations
                    var unreadCount = c.UnreadCount || c.unreadCount || 0;

                    console.log("[Header] Conversation:", c.ConversationId, "UnreadCount:", unreadCount);

                    if (unreadCount > 0) {
                        totalUnread += unreadCount;
                        console.log("[Header] ✓ Added", unreadCount, "to total. New total:", totalUnread);
                    } else {
                        console.log("[Header] ○ Skipping (unread = 0)");
                    }
                });

                // Always update badge count from server response
                headerBadgeCount = totalUnread;

                console.log("[Header] ========================================");
                console.log("[Header] ✓ FINAL Total unread messages:", totalUnread);
                console.log("[Header] ========================================");
                console.log("[Header] Calling updateHeaderBadge with:", headerBadgeCount);
                updateHeaderBadge(headerBadgeCount);

            } catch (ex) {
                console.error("[Header] ✗ Unread calculation error:", ex);
            }
        },
        error: function (xhr, status, err) {
            console.error("[Header] ✗ Unread API failed:", {
                status: status,
                error: err,
                response: xhr.responseText
            });

            // Optional: Retry after a delay (but don't retry indefinitely)
            if (forceUpdateBadge) {
                console.log("[Header] Will retry in 5 seconds...");
                setTimeout(function () {
                    loadHeaderUnreadCount(false); // Don't force retry again
                }, 5000);
            }
        }
    });
}

// --------------------------------------------------
// Update header badge
// --------------------------------------------------
function updateHeaderBadge(count) {
    var badge = $("#msgBadge");

    console.log("[Header] updateHeaderBadge called with count:", count);
    console.log("[Header] Badge element found:", badge.length > 0 ? "YES" : "NO");

    if (badge.length === 0) {
        console.error("[Header] ✗ #msgBadge element NOT FOUND in DOM!");
        return;
    }

    if (count > 0) {
        badge.text(count);
        badge.show();
        badge.css('display', 'inline-block'); // Force display
        console.log("[Header] ✓ Badge shown with count:", count);
        console.log("[Header] Badge visibility:", badge.is(':visible'));
    } else {
        badge.hide();
        console.log("[Header] ✓ Badge hidden (no unread messages)");
    }
}