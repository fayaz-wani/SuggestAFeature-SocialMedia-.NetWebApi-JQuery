// Index Search js
$("#myInput").on("keyup", function () {
    var value = $(this).val().toLowerCase();
    $("#titlesearch  ").filter(function () {
        $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
    });

});

//DashBoard Search
$("#myInput").on("keyup", function () {
    var value = $(this).val().toLowerCase();
    $(".dashboardpostsearch").filter(function () {
        $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);

    });
});
