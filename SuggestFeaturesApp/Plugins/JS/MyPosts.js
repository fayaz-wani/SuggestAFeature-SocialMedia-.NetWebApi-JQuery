var sessionUserId = session || '';
var commentPageSize = 5;
var editingPostId = null;
var editBlogImage = ''; // Store edited image

// ==============================
// PAGE LOAD
// ==============================
$(document).ready(function () {
    console.log('=== MYPOSTS PAGE LOAD ===');
    $('#showmorepost').hide();
    loadMyPosts(1, 10);
});

// ==============================
// IMAGE UPLOAD FOR EDIT
// ==============================
$(document).on('change', '#editImageUpload', function (e) {
    if (this.files && this.files[0]) {
        var FR = new FileReader();
        FR.onload = function (e) {
            editBlogImage = e.target.result;
            $('#editImagePreview').attr('src', editBlogImage).show();
        };
        FR.readAsDataURL(this.files[0]);
    }
});

// ==============================
// CLICK: LOAD MORE POSTS
// ==============================
$(document).on('click', '#showmorepost', function () {
    var nextPage = parseInt($(this).attr('startindex')) || 1;
    $("#showmorepost").hide();
    $("#loadMoreLoader").show();
    loadMyPosts(nextPage, 10);
});

// ==============================
// LOAD MY POSTS
// ==============================
function loadMyPosts(PageIndex, PageSize) {
    if (PageIndex === 1) {
        $("#postcontainer").html("");
        $("#postcontainermsg1").html("");
    }
    $("#loader").show();

    var req = {
        UserId: sessionUserId,
        ActionType: "GetUserPosts",
        PageIndex: PageIndex,
        PageSize: PageSize
    };

    $.ajax({
        type: "POST",
        url: "/Home/MyPosts",
        data: JSON.stringify(req),
        contentType: "application/json; charset=utf-8",
        cache: false,
        success: function (raw) {
            $("#loader").hide();
            var data = (typeof raw === "string") ? JSON.parse(raw) : raw;

            if (data.success === 1 && data.data) {
                var posts = Array.isArray(data.data) ? data.data :
                    (data.data.Table || data.data.Table0 || []);

                if (posts.length === 0) {
                    handle_no_rows();
                    return;
                }

                var html = "";
                posts.forEach(row => html += createMyPostHTML(row));

                if (PageIndex === 1) $("#postcontainer").html(html);
                else $("#postcontainer").append(html);

                BindShowMoreLess();

                let totalPosts = data.TotalCount || posts.length;
                $("#totalposts").html(totalPosts);

                if (posts.length < PageSize) {
                    $('#showmorepost').hide();
                } else {
                    $('#showmorepost').show().attr("startindex", PageIndex + 1);
                }
            } else {
                handle_no_rows();
            }
            $("#loadMoreLoader").hide();
        },
        error: function (err) {
            console.error(err);
            handle_no_rows();
        }
    });
}

function handle_no_rows() {
    $("#postcontainer").html("");
    $("#postcontainermsg1").html("<h4>No posts found!</h4>");
    $("#totalposts").html("0");
    $('#showmorepost').hide();
    $("#loader").hide();
    $("#loadMoreLoader").hide();
}

// ==============================
// CREATE POST HTML
// ==============================
function createMyPostHTML(row) {
    var userName = `${escapeHtml(row.FirstName || "")} ${escapeHtml(row.LastName || "")}`;
    var profileImg = row.ProfileImageData && row.ProfileImageData !== "" && row.ProfileImageData !== "null"
        ? `<img src="data:image/${row.ProfileImageExtension || 'png'};base64,${row.ProfileImageData}" 
                 class="profile-thumb"
                 onclick="window.location.href='/User/SeeUserProfile/${row.UserId}'">`
        : `<div class="profile-thumb" 
                 style="background:#007bff; color:#fff; display:flex; align-items:center; justify-content:center; font-weight:bold;">
                 ${(row.FirstName || 'U').charAt(0).toUpperCase()}
           </div>`;

    var postImg = row.ImageData || row.PostImageData
        ? `data:image/${row.ImageExtension || row.PostImageExtension};base64,${row.ImageData || row.PostImageData}`
        : '../images/thumbnail.png';

    var mentionsHtml = '';
    if (row.Mention && row.Mention.trim() !== '') {
        var mentionsArray = row.Mention.split(',').map(m => m.trim());
        mentionsHtml = '<div class="post-mentions">Mentions: ';
        mentionsHtml += mentionsArray.map(m => `<a href="javascript:void(0);" style="color:#007bff;">${escapeHtml(m)}</a>`).join(', ');
        mentionsHtml += '</div>';
    }

    // Store full post data in data attributes
    var postDataJson = JSON.stringify({
        PostId: row.PostId,
        Title: row.Title || '',
        PostContent: row.PostContent || '',
        Category: row.Category || '',
        Mention: row.Mention || '',
        ImageData: row.ImageData || row.PostImageData || '',
        ImageExtension: row.ImageExtension || row.PostImageExtension || ''
    });

    return `
    <div class="post-card" data-post="${row.PostId}" 
         data-post-info='${escapeHtml(postDataJson)}'>
        <div class="row">
            <div class="col-sm-3">
                <img class="post-thumb" src="${postImg}" alt="post image">
            </div>
            <div class="col-sm-9">
                <div class="user-header">
                    <div style="display:flex; align-items:flex-start; gap:10px;">
                        ${profileImg}
                        <div style="display:flex; flex-direction:column;">
                            <span style="font-weight:bold; cursor:pointer;" onclick="window.location.href='/User/SeeUserProfile/${row.UserId}'">
                                ${userName}
                            </span>
                            <span style="font-size:0.85em; color:gray;">${escapeHtml(row.Bio || '')}</span>
                        </div>
                    </div>
                    <div style="display:flex; align-items:center; gap:5px;">
                        <span style="font-size:0.85em; color:gray;">${escapeHtml(row.TimeAgo || '')}</span>
<div class="dropdown post-action-dropdown">
    <button class="post-dropdown-btn" type="button" data-toggle="dropdown">
        <i class="fa fa-ellipsis-v"></i>
    </button>

    <ul class="dropdown-menu dropdown-menu-right post-dropdown-menu">
        <li class="menu-item">
            <a class="edit-post-btn" href="javascript:void(0);" data-post="${row.PostId}">
                <span class="icon-circle edit-icon">
                    <i class="fa fa-edit"></i>
                </span>
                <span>Edit Post</span>
            </a>
        </li>

        <li class="menu-separator"></li>

        <li class="menu-item">
            <a class="delete-post-btn" href="javascript:void(0);" data-post="${row.PostId}">
                <span class="icon-circle delete-icon">
                    <i class="fa fa-trash"></i>
                </span>
                <span>Delete Post</span>
            </a>
        </li>
    </ul>
</div>
                    </div>
                </div>

                <h5>${escapeHtml(row.Title || '')}</h5>
                <p class="description addReadMore showlesscontent">${escapeHtml(row.PostContent || '')}</p>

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
                        <textarea class="form-control comment-input" placeholder="Write a comment..." rows="2"></textarea>
                        <button class="btn btn-primary btn-sm submit-comment" data-post="${row.PostId}">Post</button>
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
// EDIT POST (SHOW MODAL)
// ==============================
$(document).on("click", ".edit-post-btn", function (e) {
    e.preventDefault();
    e.stopPropagation();

    console.log("Edit button clicked");

    var postId = $(this).data("post");
    var postCard = $(this).closest(".post-card");
    var postInfoJson = postCard.attr('data-post-info');

    try {
        var postInfo = JSON.parse(postInfoJson);

        // Fill modal fields
        $("#editPostId").val(postInfo.PostId);
        $("#editTitle").val(postInfo.Title);
        $("#editPostContent").val(postInfo.PostContent);
        $("#editMention").val(postInfo.Mention);
        $("#editCategoryDropdown").val(postInfo.Category);

        // Show existing image if available
        if (postInfo.ImageData) {
            var imgSrc = `data:image/${postInfo.ImageExtension};base64,${postInfo.ImageData}`;
            $('#editImagePreview').attr('src', imgSrc).show();
            editBlogImage = imgSrc; // Store existing image
        } else {
            $('#editImagePreview').hide();
            editBlogImage = '';
        }

        // Clear file input
        $('#editImageUpload').val('');

        // Clear error messages
        $('#editTitlemsg, #editImagemsg, #editCategorymsg, #editPostcontentmsg').hide().html('');

        console.log("Modal data filled:", postInfo);

        // Show modal with fallback
        if (typeof $.fn.modal !== 'undefined') {
            $('#updatePostModal').modal('show');
        } else {
            // Manual fallback
            $('#updatePostModal').css('display', 'block').addClass('in');
            $('body').addClass('modal-open');
            if ($('.modal-backdrop').length === 0) {
                $('<div class="modal-backdrop fade in"></div>').appendTo('body');
            }
        }
        console.log("✅ Modal shown successfully");

    } catch (err) {
        console.error("Error parsing post data:", err);
        alert("Error loading post data");
    }
});

// ==============================
// UPDATE POST
// ==============================
$(document).on("click", "#updatePost", function () {
    var postId = $("#editPostId").val();
    var title = $("#editTitle").val().trim();
    var content = $("#editPostContent").val().trim();
    var mention = $("#editMention").val().trim();
    var category = $("#editCategoryDropdown").val().trim();

    // Validation
    var hasError = false;

    if (title === '') {
        $('#editTitlemsg').show().html('Enter post title.');
        $("#editTitle").focus();
        hasError = true;
    } else {
        $('#editTitlemsg').hide();
    }

    if (content === '') {
        $('#editPostcontentmsg').show().html('Enter post content.');
        $("#editPostContent").focus();
        hasError = true;
    } else {
        $('#editPostcontentmsg').hide();
    }

    if (category === '') {
        $('#editCategorymsg').show().html('Select a category.');
        $("#editCategoryDropdown").focus();
        hasError = true;
    } else {
        $('#editCategorymsg').hide();
    }

    if (hasError) return;

    // Prepare image data
    var imageExtension = '';
    var imageBs64 = '';

    if (editBlogImage && editBlogImage !== '') {
        imageExtension = editBlogImage.split(',')[0].split('/')[1].split(';')[0];
        imageBs64 = editBlogImage.substring(editBlogImage.lastIndexOf(",") + 1);
    }

    var data = {
        PostId: postId,
        UserId: sessionUserId,
        Title: title,
        PostContent: content,
        Mention: mention,
        Category: category,
        ImageBs64: imageBs64,
        ImageExtension: imageExtension,
        ActionType: "UpdatePost"
    };

    console.log("Sending update data:", data);

    $.ajax({
        type: "POST",
        url: "/Home/MyPosts",
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            console.log("Update response:", response);

            if (response.success === 1) {
                alert(response.message || "Post updated successfully!");

                // Hide modal with fallback
                if (typeof $.fn.modal !== 'undefined') {
                    $('#updatePostModal').modal('hide');
                } else {
                    $('#updatePostModal').css('display', 'none').removeClass('in');
                    $('body').removeClass('modal-open');
                    $('.modal-backdrop').remove();
                }

                // Clear form
                $("#editPostId, #editTitle, #editPostContent, #editMention, #editCategoryDropdown").val('');
                $('#editImagePreview').hide();
                editBlogImage = '';

                // Reload posts
                $("#postcontainer").html("");
                loadMyPosts(1, 10);
            } else {
                alert(response.message || "Failed to update post");
            }
        },
        error: function (err) {
            console.error("Error updating post:", err);
            alert("Failed to update post. Please try again.");
        }
    });
});

// ==============================
// CANCEL/CLOSE MODAL
// ==============================
$(document).on("click", "#updatePostModal .close, #updatePostModal [data-dismiss='modal']", function () {
    if (typeof $.fn.modal !== 'undefined') {
        $('#updatePostModal').modal('hide');
    } else {
        $('#updatePostModal').css('display', 'none').removeClass('in');
        $('body').removeClass('modal-open');
        $('.modal-backdrop').remove();
    }

    // Clear form
    $("#editPostId, #editTitle, #editPostContent, #editMention, #editCategoryDropdown").val('');
    $('#editImagePreview').hide();
    editBlogImage = '';
});

// ==============================
// DELETE POST
// ==============================
$(document).on("click", ".delete-post-btn", function (e) {
    e.preventDefault();
    e.stopPropagation();

    var postId = $(this).data("post");
    $('#deletePostId').val(postId);

    // EXACT SAME pattern as Edit modal
    if (typeof $.fn.modal !== 'undefined') {
        $('#deletePostModal').modal('show');
    } else {
        $('#deletePostModal').css('display', 'block').addClass('in');
        $('body').addClass('modal-open');

        if ($('.modal-backdrop').length === 0) {
            $('<div class="modal-backdrop fade in"></div>').appendTo('body');
        }
    }
});

$(document).on("click", "#confirmDeletePost", function () {

    var postId = $('#deletePostId').val();

    $.ajax({
        type: "POST",
        url: "/Home/MyPosts",
        data: JSON.stringify({
            PostId: postId,
            UserId: sessionUserId,
            ActionType: "DELETE"
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {

            if (res.success === 1) { // lowercase success

                // Close delete confirmation modal
                if (typeof $.fn.modal !== 'undefined') {
                    $('#deletePostModal').modal('hide');
                } else {
                    $('#deletePostModal')
                        .css('display', 'none')
                        .removeClass('in');
                    $('body').removeClass('modal-open');
                    $('.modal-backdrop').remove();
                }

                // Set backend message in modal
                $('#deleteSuccessMsg').text(res.message || "Post deleted successfully!");

                // Show success modal
                $('#deleteSuccessModal').modal('show');


            } else {
                alert(res.message || "Failed to delete post");
            }
        },
        error: function () {
            alert("Error deleting post");
        }
    });
});

// ==============================
// COMMENTS (TOGGLE)
// ==============================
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
            } else {
                container.find(".comments-list").html("<div>No comments yet.</div>");
            }
        }
    });
}

function createCommentHTML(c) {
    let profileHtml = "";
    if (c.ProfileImageData && c.ProfileImageData !== "" && c.ProfileImageData !== "null") {
        profileHtml = `<img src="data:image/${c.ProfileImageExtension || "png"};base64,${c.ProfileImageData}"
                 style="width:32px; height:32px; border-radius:50%; object-fit:cover; margin-right:8px;">`;
    } else {
        let letter = (c.FirstName || c.UserName || "U").charAt(0).toUpperCase();
        profileHtml = `<div style="width:32px; height:32px; border-radius:50%; background:#007bff; color:#fff;
                display:flex; align-items:center; justify-content:center; font-weight:bold; margin-right:8px; font-size:14px;">
                ${letter}</div>`;
    }

    return `
        <div class="comment-item" data-comment="${c.CommentId}" style="margin-bottom:10px;">
            <div style="display:flex; align-items:flex-start;">
                ${profileHtml}
                <div style="flex:1;">
                    <strong>${c.UserName}</strong>: ${c.CommentText}
                    <div style="margin-top:4px;">
                        <button class="reply-btn btn btn-link btn-sm" data-comment="${c.CommentId}">Reply</button>
                        <button class="comment-like-btn btn btn-link btn-sm" data-comment="${c.CommentId}">
                            <i class="fa-regular fa-heart"></i>  Like (<span class="like-count">${c.TotalLikes || 0}</span>)
                        </button>
                    </div>
                    <div class="replies-list" style="margin-left:20px; margin-top:5px;"></div>
                    <div class="reply-box" style="display:none; margin-left:20px; margin-top:5px;">
                        <textarea class="form-control reply-input" placeholder="Write a reply..." rows="2"></textarea>
                        <button class="btn btn-primary btn-sm send-reply" data-comment="${c.CommentId}">Send</button>
                    </div>
                </div>
            </div>
        </div>`;
}

$(document).on("click", ".submit-comment", function () {
    var postId = $(this).data("post");
    var input = $(this).closest(".add-comment-box").find(".comment-input");
    var text = input.val().trim();
    if (!text) return alert("Please enter a comment.");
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
            }
        }
    });
});

$(document).on("click", ".post-like-btn", function () {
    var postId = $(this).data("post");
    if (!sessionUserId) {
        alert("Please login to like.");
        return;
    }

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

// ==============================
// READ MORE / LESS
// ==============================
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


// Open Edit Modal and Initialize Summernote inside it
$('#updatePostModal').on('shown.bs.modal', function () {

    // Destroy previous instance to avoid duplicates
    $('#editPostContent').summernote('destroy');

    // Initialize again AFTER modal becomes visible
    $('#editPostContent').summernote({
        height: 150,
        minHeight: 120,
        maxHeight: 300,
        focus: true,
        placeholder: 'Write your description...',
        toolbar: [
            ['style', ['bold', 'italic', 'underline', 'clear']],
            ['para', ['ul', 'ol', 'paragraph']],
            ['insert', ['link']],
            ['view', ['fullscreen', 'codeview']]
        ]
    });
});
