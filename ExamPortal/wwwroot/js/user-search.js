// AJAX search and paging: the user table updates without reloading the page
var searchTimer;
function loadUsers(page) {
    $.get("/User/Index", { search: $("#search").val(), role: $("#role").val(), page: page || 1 }, function (html) {
        $("#userTable").html(html);
    }).fail(function () {
        $("#userTable").html("<div class='alert alert-danger'>" + $("#antiForgery").data("error") + "</div>");
    });
}
$("#search").on("input", function () {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(loadUsers, 300);
});
$("#role").on("change", function () { loadUsers(1); });

// Page links inside the table are loaded with AJAX too
$("#userTable").on("click", ".pagination a", function (event) {
    event.preventDefault();
    if (!$(this).parent().hasClass("disabled")) {
        loadUsers($(this).data("page"));
    }
});
