function getUrlVars() {
    var vars = [], hash;
    var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < hashes.length; i++) {
        hash = hashes[i].split('=');
        vars.push(hash[0]);
        vars[hash[0]] = hash[1];
    }
    return vars;
}

$(document).on("keypress", "input", function () {
    $(this).css('border-color', 'green');
});

var blogImage = ''; // holds base64 image if user selects

// ===========================================
// 🔥 UPDATE BUTTON CLICK
// ===========================================
$(document).on("click", "#UpdateBtn", function () {

    var firstName = $("#txtfirstName").val().trim();
    var lastName = $("#txtlastName").val().trim();
    var hasError = false;

    if (firstName === "") {
        $("#firstmsgedit").text("Please enter first name").show();
        $("#txtfirstName").focus();
        hasError = true;
    }

    if (!hasError && lastName === "") {
        $("#lastmsgedit").text("Please enter last name").show();
        $("#txtlastName").focus();
        hasError = true;
    }

    if (hasError) return;

    var ImageExtension = '';
    var ImageBs64 = '';

    if (blogImage !== '') {
        ImageExtension = blogImage.split(',')[0].split('/')[1].split(';')[0];
        ImageBs64 = blogImage.substring(blogImage.lastIndexOf(",") + 1);
    }

    var data = {
        FirstName: firstName,
        LastName: lastName,
        Bio: $("#txtbio").val().trim() || null,
        UserLocation: $("#txtuserlocation").val().trim() || null,
        UserId: getUrlVars()["id"] || null,
        ImageBs64: ImageBs64 || null,
        ImageExtension: ImageExtension || null,
        ActionType: 'Update'
    };

    $.ajax({
        type: "POST",
        url: "/Home/UserActivity",
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.success == 1) {
                $("#headerUserName").text(firstName + " " + lastName);
                $("#headerUserBio").text($("#txtbio").val());
                $("#headerUserLocation").text($("#txtuserlocation").val());

                if (blogImage !== '') {
                    $("#headerProfileImage").attr("src", blogImage);
                }

                blogImage = '';
                $('#myFieldComman1').text(data.message);
                $('div#myModalCommon').modal('show');
            }
            else {
                console.log("FAILED: " + res.message);
            }
        },
        error: function (xhr, status, error) {
            console.error("AJAX ERROR:", status, error, xhr.responseText);
        }
    });
});

// ===========================================
// 🔥 IMAGE UPLOAD & PREVIEW
// ===========================================
$(document).on('change', '#imageUpload', function () {
    if (this.files && this.files[0]) {
        var FR = new FileReader();
        FR.onload = function (e) {
            blogImage = e.target.result;

            $("#imageprofile").attr("src", blogImage).show();
            $("#profileFirstLetter").hide(); // hide first-letter when image uploaded
            $("#headerProfileImage").attr("src", blogImage); // live header update
        };
        FR.readAsDataURL(this.files[0]);
    }
});

// ===========================================
// Hide validation on keyup
// ===========================================
$("input").keyup(function () {
    $('#firstmsgedit').hide();
    $('#lastmsgedit').hide();
});


function refreshHeaderProfile(newImageBase64, newExt, newFirstName, newLastName) {

    var fullName = (newFirstName + " " + newLastName).trim();
    var firstLetter = (newFirstName && newFirstName.length > 0)
        ? newFirstName.substring(0, 1).toUpperCase()
        : "";

    // Update name, bio, location
    $("#headerUserName").text(fullName);
    $("#headerUserBio").text($("#txtbio").val());
    $("#headerUserLocation").text($("#txtuserlocation").val());

    // CASE 1 → USER HAS PROFILE IMAGE
    if (newImageBase64 && newExt) {

        var imgSrc = "data:image/" + newExt + ";base64," + newImageBase64;

        $("#headerProfileLetter").hide();
        $("#dropdownProfileLetter").hide();

        $("#headerProfileImage").attr("src", imgSrc).show();
        $("#dropdownProfileImage").attr("src", imgSrc).show();
    }
    else {
        // CASE 2 → FIRST LETTER ONLY
        $("#headerProfileImage").hide();
        $("#dropdownProfileImage").hide();

        $("#headerProfileLetter").text(firstLetter).show();
        $("#dropdownProfileLetter").text(firstLetter).show();
    }
}