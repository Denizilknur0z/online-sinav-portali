// AJAX: clicking a .toggle-button changes the state on the server without reloading the page
// data-url: request address, data-id: record id, data-on / data-off: button texts
$(document).on("click", ".toggle-button", function () {
    var button = $(this);
    $.ajax({
        url: button.data("url"),
        type: "POST",
        data: { id: button.data("id") },
        headers: { "RequestVerificationToken": $("#antiForgery input[name='__RequestVerificationToken']").val() },
        success: function (result) {
            if (result.value) {
                button.text(button.data("on")).removeClass("btn-secondary").addClass("btn-success");
            } else {
                button.text(button.data("off")).removeClass("btn-success").addClass("btn-secondary");
            }
        },
        error: function () {
            alert($("#antiForgery").data("error"));
        }
    });
});
