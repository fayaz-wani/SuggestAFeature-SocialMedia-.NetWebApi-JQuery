// ==========================
// PAGE TOGGLE LOGIC
// ==========================
$(function () {

    $('#show_register').click(function () {
        $('#Divlogin').hide();
        $('#DivSignup').show();
        return false;
    });

    $('#loginhere, #GoToLoginPage').click(function () {
        $('#Divlogin').show();
        $('#DivSignup').hide();
        $('div#myModalCommonSignup').modal('hide');
        return false;
    });

    $('#NotGoToLoginPage').click(function () {
        $('#Divlogin').hide();
        $('#DivSignup').show();
        $('div#myModalCommonSignup').modal('hide');
        return false;
    });

    $('.sub-btn').click(function () {
        $(this).next('.sub-menu').slideToggle();
    });
});

// ==========================
// HIDE ERROR MSG ON TYPE
// ==========================
$("input").keyup(function () {
    $('#firstmsg,#emailmsg,#pwdmsg,#confirmpwdmsg,#pwdmsg1,#emailmsg1').hide();
});

// ==========================
// SIGNUP
// ==========================
$(document).on("click", "#submitBtn", function () {

    var checkorNot = $("#termCondition").is(":checked");

    if ($("#firstName").val().trim() === '') {
        $('#firstmsg').text('Enter first name.').show();
        $("#firstName").focus();
        return false;
    }

    if ($("#firstName").val().length < 3) {
        $('#firstmsg').text('First name should contain atleast 3 characters.').show();
        return false;
    }

    if ($("#email").val().trim() === '') {
        $('#emailmsg').text('Enter your email.').show();
        return false;
    }

    if (!ValidateEmail($("#email").val())) {
        $('#emailmsg').text('Invalid email address!').show();
        return false;
    }

    if ($("#pwd").val().length < 6) {
        $('#pwdmsg').text('Password length must be of 6 characters.').show();
        return false;
    }

    if ($("#confirmpwd").val() !== $("#pwd").val()) {
        $('#confirmpwdmsg').text('Passwords are not matching.').show();
        return false;
    }

    if (!checkorNot) {
        $('#boxmsg').text('Please accept the privacy policy.').show();
        return false;
    }

    // ✅ SHOW GLOBAL LOADER
    showLoader();

    $.ajax({
        type: "POST",
        url: "/User/SaveUser",
        data: JSON.stringify({
            FirstName: $("#firstName").val().trim(),
            LastName: $("#lastName").val().trim(),
            EmailId: $("#email").val().trim(),
            Pwd: $("#pwd").val().trim(),
            ConfirmPwd: $("#confirmpwd").val().trim(),
            TermCondition: checkorNot
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            hideLoader();

            if (data.success == "0") {
                $('#myFieldComman').text(data.message);
                $('div#myModalCommon').modal('show');
            } else {
                $('#myFieldCommanSignup').text(data.message);
                $('div#myModalCommonSignup').modal('show');
            }
        },
        error: function () {
            hideLoader();
            alert("Something went wrong");
        }
    });
});

// ==========================
// LOGIN
// ==========================
$(document).on("click", "#btn1", function () {

    if ($("#emailLogin").val().trim() === '') {
        $('#emailmsg1').text('Enter your email.').show();
        return false;
    }

    if (!ValidateEmail($("#emailLogin").val())) {
        $('#emailmsg1').text('Invalid email address!').show();
        return false;
    }

    if ($("#pwdLogin").val().length < 6) {
        $('#pwdmsg1').text('Password length must be of 6 characters.').show();
        return false;
    }

    // ✅ SHOW GLOBAL LOADER
    showLoader();

    $.ajax({
        type: "POST",
        url: "/User/UserLogin",
        data: JSON.stringify({
            RememberMe: $("#check1").is(":checked"),
            EmailId: $("#emailLogin").val().trim(),
            Pwd: $("#pwdLogin").val().trim()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.success == "1") {
                window.location.href = "/User/Index";
            } else {
                hideLoader();
                $('#myFieldComman').text(data.message);
                $('div#myModalCommon').modal('show');
            }
        },
        error: function () {
            hideLoader();
            alert("Login failed");
        }
    });
});

// ==========================
// PASSWORD TOGGLE
// ==========================
$(document).on("click", "#eye", function () {
    let input = $('#pwdLogin');
    input.attr('type', input.is(':password') ? 'text' : 'password');
    $('#eye').toggleClass('fa-eye fa-eye-slash');
});

// ==========================
// HELPERS
// ==========================
function ValidateEmail(email) {
    var expr = /^([\w-\.]+)@(([\w-]+\.)+)([a-zA-Z]{2,4})$/;
    return expr.test(email);
}

function showLoader() {
    $("#globalLoader").fadeIn(200);
}

function hideLoader() {
    $("#globalLoader").fadeOut(200);
}

// Always hide loader when page loads (including browser back)
$(window).on("load pageshow", function () {
    hideLoader();
});
