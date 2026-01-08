$(function () {
    $('#btnValidateOTP').click(function () {
        $('#validateotpform1').hide();
        $('#resetcredentialsform2').show();
        return false;
    });
});


$("input").keyup(function () {
    $('#confirmpwdmsg2').hide();
    $('#newpwdmsg').hide();
    $('#otpmsg').hide();
    $('#emailmsg2').hide();

});
//Forgot Password Js
//GetOTP
$(document).on("click", "#ContinueFP1", function () {
    ClearForgotpasswordDetails();
    if ($("#TextBoxEmailForgotP").val().trim() == '') {
        $('#emailmsg2').show();
        $('#emailmsg2').html('Enter your email.');
        $("#TextBoxEmailForgotP").focus();
        return false;
    }
    else if ($("#TextBoxEmailForgotP").val().trim() !== '') {
        $('#emailmsg2').hide();
    }
    if (!ValidateEmail($("#TextBoxEmailForgotP").val())) {
        $("#emailmsg2").html("Invalid email address!").show();
        $("#TextBoxEmailForgotP").focus();
        return false;
    }
    else {
        $("#emailmsg2").hide();
    }

    //key :value 
    $('div.loaderdiv').fadeIn(400, function () {
        var data = {
            'EmailId': $("#TextBoxEmailForgotP").val().trim()
        };


        var stringData = JSON.stringify(data);

        $.ajax({
            type: "POST",
            url: "/Login/GetOtp",
            data: stringData,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                var message123 = $('#emailmsg2');
                if (data.success == "1") {
                    $('#TextBoxEmail1').val($('#TextBoxEmailForgotP').val()).attr('disabled', 'disabled');
                    $('div#myModalConfirmPassword').modal('show');
                    $('div#myModalForgotPassword').modal('hide');
                    $('div.loaderdiv').fadeOut();
                }
                else {
                    $('div.loaderdiv').fadeOut();
                    $('#myFieldComman').text(data.message);
                    $('div#myModalCommon').modal('show');

                }
            }
        });
    });

});

function ValidateEmail(email) {
    // Validate email format
    var expr = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
    return expr.test(email);
};

$(document).on("click", "#Savebtn", function () {
    var otp_val = $("#TextBoxOTP").val();
    if (otp_val.length == '') {
        $('#otpmsg').show();
        $('#otpmsg').html('Please fill the OTP.');
        $("#TextBoxOTP").focus();
        return false;
    }
    else {
        $('#otpmsg').hide();
    }
    if ((otp_val.length < 6) || (otp_val.length > 10)) {
        $('#otpmsg').show();
        $('#otpmsg').html(' OTP must be more than 6 digits.');
        $("#TextBoxOTP").focus();
        return false;
    }
    else {
        $('#otpmsg').hide();
    }
    var new_password_val = $("#TextBoxNewPassword").val();
    if (new_password_val.length == '') {
        $('#newpwdmsg').show();
        $('#newpwdmsg').html('Please fill the new password.');
        $("#TextBoxNewPassword").focus();
        return false;
    }
    else {
        $('#newpwdmsg').hide();
    }
    if ((new_password_val.length < 6) || (new_password_val.length > 20)) {
        $('#newpwdmsg').show();
        $('#newpwdmsg').html('Password length must be of 6 characters.');
        $("#TextBoxNewPassword").focus();
        return false;
    }
    else {
        $('#newpwdmsg').hide();
    }
    var confirm_password_val = $("#TextBoxConfirmPassword").val();
    if (confirm_password_val.length == '') {
        $('#confirmpwdmsg2').show();
        $('#confirmpwdmsg2').html('Please confirm the password.');
        $("#TextBoxConfirmPassword").focus();
        return false;
    }
    else {
        $('#confirmpwdmsg2').hide();
    }
    if ((confirm_password_val.length < 6) || (confirm_password_val.length > 20)) {
        $('#confirmpwdmsg2').show();
        $('#confirmpwdmsg2').html('Password length must be of 6 characters.');
        $('#TextBoxConfirmPassword').focus();
        return false;
    }
    else {
        $('#confirmpwdmsg2').hide();
    }
    if (confirm_password_val != new_password_val) {
        $('#confirmpwdmsg2').show();
        $('#confirmpwdmsg2').html('Password are not matching.');
        $('#TextBoxConfirmPassword').focus();
        return false;
    }
    else {
        $('#confirmpwdmsg2').hide();
    }

    if ($("#TextBoxEmail1").val().trim() == '') {
        $('#emailmodalmsg').show();
        $('#emailmodalmsg').html('Enter your email.');
        $("#TextBoxEmail1").focus();
        return false;
    }
    else if ($("#TextBoxEmail1").val().trim() !== '') {
        $('#emailmodalmsg').hide();
    }
    if (!ValidateEmail($("#TextBoxEmail1").val())) {
        $('#emailmodalmsg').html("Invalid email address!").show();
        $('#emailmodalmsg').focus();
        $('#emailmodalmsg').css('border-color', 'green');
        return false;
    }
    else {
        $('#emailmodalmsg').hide();
    }

    //key :value
    $('div.loaderdiv').fadeIn(400, function () {
        var data = {
            'OTP': $("#TextBoxOTP").val().trim(),
            'Pwd': $("#TextBoxNewPassword").val().trim(),
            'EmailId': $("#TextBoxEmail1").val().trim(),
            'ConfirmPassword': $("#TextBoxConfirmPassword").val().trim()
        };
        var stringData = JSON.stringify(data);
        $.ajax({
            type: "POST",
            url: "/Login/ResetPassword",
            data: stringData,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {

                if (data.success == "1") {
                    window.location.href = "/Login/Login";
                }
                else {
                    $('div.loaderdiv').fadeOut();
                    $('#myFieldComman').text(data.message);
                    $('div#myModalCommon').modal('show');
                }
            }
        });
    });
});

function ClearForgotpasswordDetails() {
    $('#otpmsg').hide();
    $('#newpwdmsg').hide();
    $('#confirmpwdmsg2').hide();
    $('#TextBoxOTP').val('');
    $('#TextBoxNewPassword').val('');
    $('#TextBoxConfirmPassword').val('');
}

$(document).on("click", "#TogglePasswordModal", function () {
    $('#TextBoxNewPassword').attr('type', $('#TextBoxNewPassword').is(':password') ? 'text' : 'password');
    if ($('#TextBoxNewPassword').attr('type') === 'password') {
        $('#TogglePasswordModal').removeClass('fa-eye').addClass('fa-eye-slash');
    }
    else {
        $('#TogglePasswordModal').removeClass('fa-eye-slash').addClass('fa-eye');
    }
});
