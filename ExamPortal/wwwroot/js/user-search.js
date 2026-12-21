// AJAX search: the user table updates while typing, without reloading the page
var searchTimer;
function loadUsers() {
    $.get("/User/Index", { search: $("#search").val(), role: $("#role").val() }, function (html) {
        $("#userTable").html(html);
    }).fail(function () {
        $("#userTable").html("<div class='alert alert-danger'>" + $("#antiForgery").data("error") + "</div>");
    });
}
$("#search").on("input", function () {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(loadUsers, 300);
});
$("#role").on("change", loadUsers);
