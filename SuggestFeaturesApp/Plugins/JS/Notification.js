// Notification.js - WITH POST NAVIGATION

var notifUserId = window.sessionUserId || "";
var notifBadgeCount = 0;
var notificationCache = [];

$(document).ready(function () {
    if (!notifUserId) {
        console.log("❌ [Notif] No userId found");
        return;
    }

    console.log("✅ [Notif] Initializing for user:", notifUserId);

    // ✅ Helper: Update badge
    function updateBadge(count) {
        const $badge = $('#notifBadge');
        notifBadgeCount = count;

        if (count > 0) {
            $badge.text(count).show().css('display', 'inline-block');
        } else {
            $badge.text('0').hide();
        }
    }

    // ✅ Format time properly
    function formatDateTime(dateStr) {
        try {
            let date = new Date(dateStr);
            if (isNaN(date.getTime())) {
                date = new Date(dateStr.replace(' ', 'T'));
            }
            if (isNaN(date.getTime())) {
                return 'Recently';
            }

            const now = new Date();
            const diffMs = now - date;
            const diffMins = Math.floor(diffMs / 60000);

            if (diffMins < 1) return 'Just now';
            if (diffMins < 60) return `${diffMins} min${diffMins > 1 ? 's' : ''} ago`;

            const diffHours = Math.floor(diffMins / 60);
            if (diffHours < 24) return `${diffHours} hour${diffHours > 1 ? 's' : ''} ago`;

            const diffDays = Math.floor(diffHours / 24);
            if (diffDays < 7) return `${diffDays} day${diffDays > 1 ? 's' : ''} ago`;

            return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' });
        } catch (e) {
            console.error("Date parse error:", e, dateStr);
            return 'Recently';
        }
    }

    // ✅ Helper: Escape HTML
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    function getProfileImageHtml(notification) {
        // ✅ FIXED: Use SenderImageDataBase64 property
        let img = notification.SenderImageDataBase64 || notification.SenderImageData;

        if (!img || typeof img !== "string" || img.length < 30) {
            const firstName = notification.SenderFirstName || "U";
            const firstLetter = firstName.charAt(0).toUpperCase();

            return `
            <div style="width:40px; height:40px; border-radius:50%; 
                background:#007bff; color:#fff; display:flex; 
                align-items:center; justify-content:center; 
                font-weight:bold; margin-right:12px; font-size:18px;">
                ${firstLetter}
            </div>`;
        }

        if (!img.startsWith("data:image")) {
            const ext = notification.SenderImageExtension || "png";
            img = `data:image/${ext};base64,${img}`;
        }

        return `
        <img src="${img}" 
             style="width:40px; height:40px; border-radius:50%; 
                    object-fit:cover; margin-right:12px;">
        `;
    }

    // ✅ UPDATED: Add notification with proper link handling
    function addNotificationToUI(notification, prepend = true) {
        const isUnread = !notification.IsRead;
        const postId = notification.PostId || '';

        // ✅ Build link: if PostId exists, go to Index with that postId
        let link = '#';
        if (postId) {
            link = `/User/Index?postId=${postId}`;
        } else if (notification.Link) {
            link = notification.Link;
        }

        const displayTime = formatDateTime(notification.SystemDateTime);
        const profileImage = getProfileImageHtml(notification);

        const $item = $(`
    <div class="notif-item ${isUnread ? 'unread' : ''}" 
         data-id="${notification.NotificationId}"
         data-link="${link}"
         style="display:flex; align-items:center; cursor:pointer;">
        ${profileImage}
        <div style="flex:1;">
            <div style="color:#333;">${escapeHtml(notification.Message)}</div>
            <small style="color:#999; font-size:12px;">${displayTime}</small>
        </div>
    </div>
`);

        // Add click handler for navigation
        $item.on('click', function () {
            const targetLink = $(this).attr('data-link');
            if (targetLink && targetLink !== '#') {
                // Force full page reload to the target URL
                window.location.href = targetLink;
            }
        });
        if (prepend) {
            if ($('#notifListRoot .notif-item').length === 1 &&
                $('#notifListRoot .notif-item').text().trim() === 'No notifications') {
                $('#notifListRoot').empty();
            }
            $('#notifListRoot').prepend($item);
        } else {
            $('#notifListRoot').append($item);
        }
    }

    // ✅ Rebuild UI from cache
    function rebuildNotificationUI() {
        console.log("🔄 [Notif] Rebuilding UI from cache:", notificationCache.length);

        $('#notifListRoot').empty();

        if (notificationCache.length === 0) {
            $('#notifListRoot').append('<div class="notif-item">No notifications</div>');
            updateBadge(0);
            return;
        }

        notificationCache.forEach(n => addNotificationToUI(n, false));

        const unreadCount = notificationCache.filter(n => !n.IsRead).length;
        updateBadge(unreadCount);
    }

    // ✅ Mark as read
    function markNotificationsRead() {
        $.ajax({
            url: '/Home/MarkNotificationsRead',
            type: 'POST',
            success: function () {
                console.log("✅ [Notif] Marked as read");
                notificationCache.forEach(n => n.IsRead = true);
                $('#notifListRoot .notif-item').removeClass('unread');
                updateBadge(0);
            },
            error: function (xhr, status, err) {
                console.error("❌ [Notif] Mark read failed:", err);
            }
        });
    }

    // ✅ Load notifications from server
    function loadNotifications(isSync = false) {
        console.log(isSync ? "🔄 [Notif] Syncing..." : "📥 [Notif] Loading...");

        $.ajax({
            url: '/Home/GetNotifications',
            type: 'GET',
            dataType: 'json',
            success: function (data) {
                console.log("✅ [Notif] Received:", data);

                if (!data || data.length === 0) {
                    notificationCache = [];
                    rebuildNotificationUI();
                    return;
                }

                notificationCache = data;

                if (!isSync) {
                    rebuildNotificationUI();
                } else {
                    const unreadCount = data.filter(n => !n.IsRead).length;
                    updateBadge(unreadCount);
                }
            },
            error: function (xhr, status, err) {
                console.error("❌ [Notif] Load failed:", err, xhr.responseText);
            }
        });
    }

    loadNotifications();

    // ✅ Set up SignalR listener
    function setupSignalRListener() {
        if (typeof $.connection === 'undefined' || !$.connection.chatHub) {
            console.warn("[Notif] ⚠️ SignalR not available, using polling");
            setInterval(() => loadNotifications(true), 30000);
            return;
        }

        var chatHub = $.connection.chatHub;
        console.log("[Notif] ✅ Setting up SignalR listener");

        chatHub.client.receiveNotification = function (notification) {
            console.log("🔔 [Notif] RECEIVED:", notification);

            if (notification.UserId && notifUserId &&
                notification.UserId.toLowerCase() === notifUserId.toLowerCase()) {

                console.log("[Notif] ✅ For this user!");

                notificationCache.unshift(notification);

                if ($('#notifListRoot .notif-item').length === 1 &&
                    $('#notifListRoot .notif-item').text().trim() === 'No notifications') {
                    $('#notifListRoot').empty();
                }

                addNotificationToUI(notification, true);

                notifBadgeCount++;
                updateBadge(notifBadgeCount);

                console.log("[Notif] 🎉 Badge updated to:", notifBadgeCount);

                setTimeout(() => loadNotifications(true), 1000);
            } else {
                console.log("[Notif] ⚠️ Not for this user");
            }
        };

        console.log("[Notif] ✅ SignalR listener configured");
    }

    setTimeout(setupSignalRListener, 1000);

    // ✅ Panel toggling
    $('#notifIcon').on('click', function (e) {
        e.stopPropagation();

        const $panel = $('#notifPanel');
        const wasVisible = $panel.is(':visible');

        $('#profilePanel').hide();
        $panel.toggle();

        if (!wasVisible && $panel.is(':visible')) {
            console.log("📂 [Notif] Panel opened - rebuilding from cache");
            rebuildNotificationUI();
            setTimeout(markNotificationsRead, 500);
        }
    });

    $('#profileArea').on('click', function (e) {
        e.stopPropagation();
        $('#profilePanel').toggle();
        $('#notifPanel').hide();
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('#notifIcon, #notifPanel, #profileArea, #profilePanel').length) {
            $('#notifPanel, #profilePanel').hide();
        }
    });

    console.log("✅ [Notif] Initialization complete");
});