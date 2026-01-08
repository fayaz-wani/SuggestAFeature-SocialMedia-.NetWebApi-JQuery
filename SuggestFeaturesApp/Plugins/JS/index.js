// index.js — WITH SINGLE POST LOADING FROM NOTIFICATION

var sessionUserId = session || '';
var blogImage = '';
var commentPageSize = 5;

// ==============================
// PAGE LOAD
// ==============================
$(document).ready(function () {
    $('#showmorepost').hide();
    $('#ulId li a[value="home"]').parent().addClass('active');

    // ✅ CHECK: if URL has postId parameter, load only that post
    var urlParams = new URLSearchParams(window.location.search);
    var postId = urlParams.get('postId');

    if (postId) {
        console.log("🎯 Loading specific post:", postId);
        load_single_post(postId);
    } else {
        load_posts_data(1, 10, null, null);
    }
});

// ==============================
// ✅ NEW: LOAD SINGLE POST BY ID
// ==============================
function load_single_post(postId) {
    $("#loader").show();
    $("#postcontainer").html("");
    $("#postcontainermsg1").html("");
    $('#showmorepost').hide();

    // Use existing API but filter by PostId
    var req = {
        PageIndex: 1,
        PageSize: 1,
        Category: null,
        Mention: null,
        UserId: null,
        PostId: postId  // ✅ NEW PARAMETER
    };

    $.ajax({
        type: "POST",
        url: "/User/Indexpost",
        data: JSON.stringify(req),
        contentType: "application/json; charset=utf-8",
        cache: false,
        success: function (raw) {
            $("#loader").hide();
            var data = (typeof raw === "string") ? JSON.parse(raw) : raw;
            var payload = data.data || data || {};
            var posts = payload.Table || payload.Table0 || [];

            if (!Array.isArray(posts) || posts.length === 0) {
                $("#postcontainermsg1").html("<h4>Post not found!</h4>");
                return;
            }

            var html = createPostHTML(posts[0]);
            $("#postcontainer").html(html);
            BindShowMoreLess();

            // ✅ Add "Back to All Posts" button
            $("#postcontainer").prepend(`
                <div style="margin-bottom:15px;">
                    <button class="btn btn-sm btn-primary" onclick="window.location.href='/User/Index'">
                        ← Back to All Posts
                    </button>
                </div>
            `);

            // ✅ Auto-expand comments
            setTimeout(function () {
                $(`#comments-${postId}`).show();
                loadComments(postId, 1);
            }, 500);
        },
        error: function (err) {
            console.error(err);
            $("#loader").hide();
            $("#postcontainermsg1").html("<h4>Error loading post!</h4>");
        }
    });
}

// ==============================
// CLICK: LOAD MORE POSTS
// ==============================
$(document).on('click', '#showmorepost', function () {
    var nextPage = parseInt($(this).attr('startindex')) || 1;
    $("#showmorepost").hide();
    $("#loadMoreLoader").show();
    var activeLi = $('#ulId li.active a');
    var category = activeLi.attr("data-category") || null;
    var mention = null;
    var val = activeLi.attr("value");
    if (val && val.trim().toLowerCase() !== "home") mention = val.trim();
    if (category) mention = null;
    load_posts_data(nextPage, 10, category, mention);
});

// ==============================
// CLICK: CATEGORY / MENTION / HOME
// ==============================
$(document).on("click", ".categorySearch, #ulId li a", function () {
    $("#ulId li").removeClass("active");
    $(this).parent().addClass("active");

    var value = $(this).attr("value") ? $(this).attr("value").trim() : "";
    var category = $(this).attr("data-category") ? $(this).attr("data-category").trim() : null;
    var mention = null;

    if (value.toLowerCase() === "home") category = mention = null;
    else if (!category) mention = value;

    $("#postcontainer").html("");
    $("#postcontainermsg1").html("");
    $('#showmorepost').attr("startindex", 1).hide();

    load_posts_data(1, 10, category, mention);
});

// ==============================
// LOAD POSTS
// ==============================
function load_posts_data(PageIndex, PageSize, Category, Mention, UserId) {
    if (PageIndex === 1) {
        $("#postcontainer").html("");
        $("#postcontainermsg1").html("");
    }
    $("#loader").show();
    var req = { PageIndex, PageSize, Category, Mention, UserId };

    $.ajax({
        type: "POST",
        url: "/User/Indexpost",
        data: JSON.stringify(req),
        contentType: "application/json; charset=utf-8",
        cache: false,
        success: function (raw) {
            $("#loader").hide();
            var data = (typeof raw === "string") ? JSON.parse(raw) : raw;
            var payload = data.data || data || {};
            var posts = payload.Table || payload.Table0 || [];

            if (!Array.isArray(posts) || posts.length === 0) return handle_no_rows();

            var html = "";
            posts.forEach(row => html += createPostHTML(row));

            if (PageIndex === 1) $("#postcontainer").html(html);
            else $("#postcontainer").append(html);

            BindShowMoreLess();

            let totalPosts = parseInt(posts[0].TotalCountComputed || posts[0].TotalCount) || 0;
            $("#totalposts").html(totalPosts);

            let pageCount = parseInt(payload.Table1?.[0]?.PageCount) || Math.ceil(totalPosts / PageSize);
            if (totalPosts <= PageSize || PageIndex >= pageCount) $('#showmorepost').hide();
            else $('#showmorepost').show().attr("startindex", PageIndex + 1);
            $("#loadMoreLoader").hide();
        },
        error: function (err) { console.error(err); handle_no_rows(); }
    });
}

function handle_no_rows() {
    $("#postcontainer").html("");
    $("#postcontainermsg1").html("<h4>No posts available!</h4>");
    $("#totalposts").html("0");
    $('#showmorepost').hide();
    $("#loader").hide();
}

// ==============================
// CREATE POST HTML
// ==============================
function createPostHTML(row) {
    var userName = `${escapeHtml(row.FirstName || "")} ${escapeHtml(row.LastName || "")}`;

    var profileImg = "";
    if (row.ProfileImageData && row.ProfileImageData !== "" && row.ProfileImageData !== "null") {
        profileImg =
            `<img src="data:image/${row.ProfileImageExtension || 'png'};base64,${row.ProfileImageData}" 
                  alt="profile"
                  style="width:40px; height:40px; border-radius:50%; object-fit:cover; cursor:pointer;"
                  onclick="window.location.href='/User/SeeUserProfile/${row.UserId}'">`;
    } else {
        var firstLetter = (row.FirstName || "U").charAt(0).toUpperCase();
        profileImg =
            `<div onclick="window.location.href='/User/SeeUserProfile/${row.UserId}'"
                  style="width:40px; height:40px; border-radius:50%; background-color:#007bff; color:#fff;
                         display:flex; align-items:center; justify-content:center; 
                         font-weight:bold; cursor:pointer; font-size:16px;">
                 ${firstLetter}
             </div>`;
    }

    var postImg = row.PostImageData
        ? `data:image/${row.PostImageExtension};base64,${row.PostImageData}`
        : '../images/thumbnail.png';

    var mentionsHtml = '';
    if (row.Mention && row.Mention.trim() !== '') {
        var mentionsArray = row.Mention.split(',').map(m => m.trim());
        mentionsHtml = '<div class="post-mentions" style="margin-top:5px; font-size:0.9em;">Mentions: ';
        mentionsHtml += mentionsArray.map(m =>
            `<a href="javascript:void(0);" class="mention-link" 
                data-mention="${escapeHtml(m)}" style="color:#007bff">
                ${escapeHtml(m)}
             </a>`
        ).join(', ');
        mentionsHtml += '</div>';
    }

    return `
    <div class="card-block padd-x mar-bottom post-card" data-post="${row.PostId}">
        <div class="row">
            <!-- Increased column from col-sm-2 to col-sm-3 for bigger image -->
            <div class="col-sm-3 col-md-3">
                <figure>
                    <img class="post-thumb" src="${postImg}" alt="thumb" style="height:200px; object-fit:cover;">
                </figure>
            </div>
            <div class="col-sm-9 col-md-9">
                <div style="display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:5px;">
                    <div style="display:flex; align-items:flex-start;">
                        ${profileImg}
                        <div style="margin-left:10px; display:flex; flex-direction:column;">
                            <span style="font-weight:bold; cursor:pointer;"
                                  onclick="window.location.href='/User/SeeUserProfile/${row.UserId}'">
                                  ${userName}
                            </span>
                            <a href="javascript:void(0);" 
                               style="font-size:0.9em; color:#555; text-decoration:none;">
                               ${escapeHtml(row.Bio || "")}
                            </a>
                        </div>
                    </div>
                    <span style="font-size:0.8em; color:gray;">${escapeHtml(row.TimeAgo || "")}</span>
                </div>

                <h5>${escapeHtml(row.Title || "")}</h5>
                <p class="description addReadMore showlesscontent">
                    ${escapeHtml(row.PostContent || "")}
                </p>

                ${mentionsHtml}

                <div class="post-action-bar">
                    <button class="post-like-btn btn btn-sm" data-post="${row.PostId}">
                        <i class="fa-regular fa-heart"></i> Like (<span class="like-count">${row.TotalLikes || 0}</span>)
                    </button>
                    <button class="toggle-comments btn btn-sm" data-post="${row.PostId}" id="comment-btn-${row.PostId}">
                        <i class="fa-regular fa-comment"></i> Comment (${row.TotalComments || 0})
                    </button>
                    <button class="share-btn btn btn-sm" data-post="${row.PostId}">
                        <i class="fa-solid fa-share"></i> Share
                    </button>
                </div>

                <div class="comments-box" id="comments-${row.PostId}" style="display:none; margin-top:10px;">
                    <div class="add-comment-box">
                        <textarea class="form-control comment-input" placeholder="Write a comment..."></textarea>
                        <button class="btn btn-primary btn-sm submit-comment" data-post="${row.PostId}">
                            Post
                        </button>
                    </div>
                    <div class="comments-list" id="comment-list-${row.PostId}" style="margin-top:5px;"></div>
                </div>
            </div>
        </div>
    </div>`;
}

function escapeHtml(str) {
    return String(str || "").replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

// ==============================
// REST OF THE CODE (COMMENTS, LIKES, ETC.)
// ==============================
function openForm() { $("#myForm").show(); }
function closeForm() { $("#myForm").hide(); }

$(document).on("click", ".toggle-comments", function () {
    var postId = $(this).data("post");
    var container = $("#comments-" + postId);
    container.toggle();
    if (container.is(":visible") && container.find(".comments-list").children().length === 0) {
        loadComments(postId, 1);
    }
});

function loadComments(postId, pageIndex) {
    $.ajax({
        type: "POST",
        url: "/Home/GetPostComment",
        data: JSON.stringify({ PostId: postId, PageIndex: pageIndex, PageSize: commentPageSize }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            var response = (typeof res === "string") ? JSON.parse(res) : res;
            var container = $("#comments-" + postId);

            if (response.success === 1 && response.data) {
                var comments = response.data;
                var totalComments = parseInt(response.TotalCount) || comments.length;

                var html = "";
                comments.forEach(c => {
                    if (!c.Replies) c.Replies = [];
                    html += createCommentHTML(c);
                });

                if (pageIndex === 1) container.find(".comments-list").html(html);
                else container.find(".comments-list").append(html);

                $("#comment-btn-" + postId).text(`💬 Comment (${totalComments})`);

                if (pageIndex * commentPageSize < totalComments) {
                    if (!container.find(".load-more-comments").length) {
                        container.append(`<button class="btn btn-sm btn-light load-more-comments" data-post="${postId}" data-page="${pageIndex + 1}">Load more comments</button>`);
                    } else {
                        container.find(".load-more-comments").attr("data-page", pageIndex + 1);
                    }
                } else {
                    container.find(".load-more-comments").remove();
                }
            } else {
                container.find(".comments-list").html("<div>No comments yet.</div>");
            }
        },
        error: function () { console.error("Unable to load comments."); }
    });
}

function createCommentHTML(c) {
    let profileHtml = "";
    if (c.ProfileImageData && c.ProfileImageData !== "" && c.ProfileImageData !== "null") {
        profileHtml = `
            <img src="data:image/${c.ProfileImageExtension || "png"};base64,${c.ProfileImageData}"
                 style="width:32px; height:32px; border-radius:50%; object-fit:cover; margin-right:8px;">
        `;
    } else {
        let letter = (c.FirstName || c.UserName || "U").charAt(0).toUpperCase();
        profileHtml = `
            <div style="width:32px; height:32px; border-radius:50%;
                background:#007bff; color:#fff; display:flex; 
                align-items:center; justify-content:center;
                font-weight:bold; margin-right:8px; font-size:14px;">
                ${letter}
            </div>
        `;
    }

    let repliesHtml = "";
    if (c.Replies && c.Replies.length > 0) {
        c.Replies.forEach((r, i) => {
            let replyProfile = "";
            if (r.ProfileImageData) {
                replyProfile = `<img src="data:image/${r.ProfileImageExtension || "png"};base64,${r.ProfileImageData}" style="width:26px; height:26px; border-radius:50%; object-fit:cover; margin-right:6px;">`;
            } else {
                let replyLetter = (r.FirstName || r.UserName || "U").charAt(0).toUpperCase();
                replyProfile = `<div style="width:26px; height:26px; border-radius:50%; background:#007bff; color:#fff; display:flex; align-items:center; justify-content:center; font-weight:bold; margin-right:6px; font-size:12px;">${replyLetter}</div>`;
            }

            repliesHtml += `<div class="comment-reply-item ${i > 0 ? "hidden-reply" : ""}" style="${i > 0 ? "display:none;" : ""} margin-top:5px;"><div style="display:flex; align-items:center;">↳ ${replyProfile}<strong>${r.UserName}</strong>: ${r.ReplyText}</div></div>`;
        });

        if (c.Replies.length > 1) {
            repliesHtml += `<button class="show-more-replies btn btn-link btn-sm" data-comment="${c.CommentId}">Show more replies (${c.Replies.length - 1})</button>`;
        }
    }

    return `
        <div class="comment-item" data-comment="${c.CommentId}" style="margin-bottom:10px;">
            <div style="display:flex; align-items:flex-start;">
                ${profileHtml}
                <div style="flex:1;">
                    <strong>${c.UserName}</strong>: ${c.CommentText}
                    <div style="margin-top:4px;">
                        <button class="reply-btn btn btn-link btn-sm" data-comment="${c.CommentId}">Reply</button>
                        <button class="comment-like-btn btn btn-link btn-sm" data-comment="${c.CommentId}"><i class="fa-regular fa-heart"></i>
                            Like (<span class="like-count">${c.TotalLikes || 0}</span>)
                        </button>
                    </div>
                    <div class="replies-list" style="margin-left:20px; margin-top:5px;">${repliesHtml}</div>
                    <div class="reply-box" style="display:none; margin-left:20px; margin-top:5px;">
                        <textarea class="form-control reply-input" placeholder="Write a reply..."></textarea>
                        <button class="btn btn-primary btn-sm send-reply" data-comment="${c.CommentId}">Send</button>
                    </div>
                </div>
            </div>
        </div>
    `;
}

$(document).on("click", ".load-more-comments", function () {
    var postId = $(this).data("post");
    var nextPage = $(this).data("page");
    loadComments(postId, nextPage);
});

$(document).on("click", ".reply-btn", function () {
    var commentId = $(this).data("comment");
    $(this).closest(".comment-item").find(".reply-box").toggle();
});

// ✅ UPDATE: Pass PostId when replying to comments and liking comments

// ==========================================
// SEND REPLY - Pass PostId
// ==========================================
$(document).on("click", ".send-reply", function () {
    var commentId = $(this).data("comment");
    var replyBox = $(this).closest(".reply-box");
    var text = replyBox.find(".reply-input").val().trim();

    // ✅ Get PostId from the post card
    var postId = $(this).closest(".post-card").data("post");

    if (!text) return alert("Enter a reply.");
    if (!sessionUserId) return alert("Please login.");

    $.ajax({
        type: "POST",
        url: "/Home/CommentReply",
        data: JSON.stringify({
            CommentId: commentId,
            UserId: sessionUserId,
            ReplyText: text,
            PostId: postId  // ✅ Pass PostId
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.success === 1) {
                replyBox.find(".reply-input").val('');
                loadReplies(commentId);
            } else {
                alert(res.message || "Unable to post reply.");
            }
        },
        error: function () { alert("Error posting reply."); }
    });
});

// ==========================================
// COMMENT LIKE - Pass PostId
// ==========================================
$(document).on("click", ".comment-like-btn", function () {
    var commentId = $(this).data("comment");

    // ✅ Get PostId from the post card
    var postId = $(this).closest(".post-card").data("post");

    if (!sessionUserId) { alert("Please login to like."); return; }

    $.ajax({
        type: "POST",
        url: "/Home/AddCommentLike",
        data: JSON.stringify({
            CommentId: commentId,
            UserId: sessionUserId,
            PostId: postId  // ✅ Pass PostId
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.success === 1 && res.data && res.data.length > 0) {
                $(`button.comment-like-btn[data-comment='${commentId}'] .like-count`).text(res.data[0].TotalLikes);
            }
        },
        error: function () { alert("Unable to like comment."); }
    });
});
function loadReplies(commentId) {
    $.ajax({
        type: "POST",
        url: "/Home/GetCommentReply",
        data: JSON.stringify({ CommentId: commentId }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            var response = (typeof res === "string") ? JSON.parse(res) : res;
            var container = $(`.comment-item[data-comment="${commentId}"] .replies-list`);
            container.html("");

            if (response.success === 1 && response.data.length > 0) {
                container.append(`<div class="comment-reply-item">↳ <strong>${response.data[0].UserName}</strong>: ${response.data[0].ReplyText}</div>`);
                if (response.data.length > 1) {
                    response.data.slice(1).forEach(r => {
                        container.append(`<div class="comment-reply-item hidden-reply" style="display:none;">↳ <strong>${r.UserName}</strong>: ${r.ReplyText}</div>`);
                    });
                    container.append(`<button class="show-more-replies btn btn-link btn-sm" data-comment="${commentId}">Show more replies (${response.data.length - 1})</button>`);
                }
            }
        },
        error: function () { console.error("Unable to load replies."); }
    });
}

$(document).on("click", ".show-more-replies", function () {
    var container = $(this).closest(".replies-list");
    container.find(".hidden-reply").slideDown();
    $(this).remove();
});


$(document).on("click", ".submit-comment", function () {
    var postId = $(this).data("post");
    var input = $(this).closest(".add-comment-box").find(".comment-input");
    var text = input.val().trim();

    if (!text) return alert("Enter a comment.");
    if (!sessionUserId) return alert("Please login.");

    $.ajax({
        type: "POST",
        url: "/Home/PostComment",
        data: JSON.stringify({ PostId: postId, UserId: sessionUserId, CommentText: text }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.success === 1) {
                input.val('');
                loadComments(postId, 1);
            } else alert(res.message || "Unable to comment.");
        }
    });
});

function showHide(shID) {
    if (document.getElementById(shID)) {
        if (document.getElementById(shID + '-show').style.display != 'none') {
            document.getElementById(shID + '-show').style.display = 'none';
            document.getElementById(shID).style.display = 'block';
        }
        else {
            document.getElementById(shID + '-show').style.display = 'inline-block';
            document.getElementById(shID).style.display = 'none';
        }
    }
}

BindShowMoreLess();
function BindShowMoreLess() {
    $(".addReadMore").each(function () {
        var carLmt = 280;
        var readMoreTxt = " ... Read More";
        var readLessTxt = " Read Less";

        if ($(this).find(".firstSec").length) return;
        var allstr = $(this).text();
        if (allstr.length > carLmt) {
            var firstSet = allstr.substring(0, carLmt);
            var secdHalf = allstr.substring(carLmt, allstr.length);
            var strtoadd = firstSet + "<span class='SecSec'>" + secdHalf + "</span><span class='readMore' title='Click to Show More'>" + readMoreTxt + "</span><span class='readLess' title='Click to Show Less'>" + readLessTxt + "</span>";
            $(this).html(strtoadd);
        }
    });
}

$(document).on("click", ".readMore,.readLess", function () {
    $(this).closest(".addReadMore").toggleClass("showlesscontent showmorecontent");
});

$(document).on("click", ".post-like-btn", function () {
    var postId = $(this).data("post");
    if (!sessionUserId) { alert("Please login to like."); return; }

    $.ajax({
        type: "POST",
        url: "/Home/AddPostLike",
        data: JSON.stringify({ PostId: postId, UserId: sessionUserId }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.success === 1 && res.data && res.data.length > 0) {
                $(`button.post-like-btn[data-post='${postId}'] .like-count`).text(res.data[0].TotalLikes);
            }
        }
    });
});

$(document).on("click", ".mention-link", function () {
    var mention = $(this).data("mention");
    $("#ulId li").removeClass("active");
    $("#postcontainer").html("");
    $("#postcontainermsg1").html("");
    $('#showmorepost').attr("startindex", 1).hide();
    load_posts_data(1, 10, null, mention);
});

$(document).on('change', '#imageUpload', function (e) {
    if (this.files && this.files[0]) {
        var FR = new FileReader();
        FR.onload = function (e) {
            blogImage = e.target.result;
            document.getElementById('imagePreview').src = blogImage;
        };
        FR.readAsDataURL(this.files[0]);
    }
});

$(document).on("click", "#post", function () {
    var postContent = $('div.note-editable').text().trim();
    var title = $("#title").val().trim();
    var mention = $("#textarea").val().trim();
    var category = $("#categoryDropdown").val().trim();

    var ImageExtension = '';
    var ImageBs64 = '';
    if (blogImage != '') {
        ImageExtension = blogImage.split(',')[0].split('/')[1].split(';')[0];
        ImageBs64 = blogImage.substring(blogImage.lastIndexOf(",") + 1);
    }

    if (title === '') { $('#titlemsg').show().html('Enter post title.'); $("#title").focus(); return false; } else { $('#titlemsg').hide(); }
    if (postContent === '') { $('#postcontentmsg').show().html('Enter post content.'); $("#PostContent").focus(); return false; } else { $('#postcontentmsg').hide(); }
    if (category === '') { $('#categorymsg').show().html('Select a category.'); $("#categoryDropdown").focus(); return false; } else { $('#categorymsg').hide(); }

    var data = { 'Title': title, 'PostContent': postContent, 'Mention': mention, 'Category': category, 'ImageBs64': ImageBs64, 'ImageExtension': ImageExtension };

    $.ajax({
        type: "POST",
        url: "/Home/UserPost",
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            $("#example").hide();
            load_posts_data(1, 10, null, null);
        },
        error: function (err) { console.error("Error posting:", err); }
    });
});