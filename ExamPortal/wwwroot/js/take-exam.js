// Exam screen: countdown timer + automatic saving of answers with AJAX
// Texts come from data attributes of #examForm
var form = $("#examForm");
var remaining = parseInt(form.data("remaining"));
var attemptId = form.data("attempt");
var token = $("#antiForgery input[name='__RequestVerificationToken']").val();

function tick() {
    var m = Math.floor(remaining / 60), s = remaining % 60;
    $("#timer").text(form.data("timer-label") + " " + m + ":" + (s < 10 ? "0" : "") + s);
    if (remaining <= 0) { form.submit(); return; }
    remaining--;
    setTimeout(tick, 1000);
}
tick();

// When an option is selected the answer is saved to the server immediately
$(".answer-option").on("change", function () {
    var radio = $(this);
    var status = $("#status-" + radio.data("question"));
    status.text(form.data("saving")).attr("class", "small text-muted");
    $.ajax({
        url: "/Attempt/SaveAnswer",
        type: "POST",
        data: { attemptId: attemptId, questionId: radio.data("question"), option: radio.val() },
        headers: { "RequestVerificationToken": token },
        success: function () { status.text(form.data("saved")).attr("class", "small text-success"); },
        error: function (xhr) {
            var message = xhr.responseJSON && xhr.responseJSON.message ? xhr.responseJSON.message : form.data("failed");
            status.text(message).attr("class", "small text-danger");
        }
    });
});
