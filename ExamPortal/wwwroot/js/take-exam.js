// Exam screen: countdown timer, progress bar, question navigation and automatic saving of answers with AJAX
// Texts come from data attributes of #examForm
var form = $("#examForm");
var remaining = parseInt(form.data("remaining"));
var attemptId = form.data("attempt");
var token = $("#antiForgery input[name='__RequestVerificationToken']").val();

function tick() {
    var m = Math.floor(remaining / 60), s = remaining % 60;
    $("#timer").text((m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s)
        .toggleClass("timer-low", remaining <= 60);   // last minute: red
    if (remaining <= 0) { form.submit(); return; }
    remaining--;
    setTimeout(tick, 1000);
}
tick();

// When an option is selected the answer is saved to the server immediately
$(".answer-option").on("change", function () {
    var radio = $(this);
    radio.closest(".opts").find(".opt").removeClass("sel");
    radio.closest(".opt").addClass("sel");
    var status = $("#status-" + radio.data("question"));
    status.text(form.data("saving")).attr("class", "save-status text-muted");
    $.ajax({
        url: "/Attempt/SaveAnswer",
        type: "POST",
        data: { attemptId: attemptId, questionId: radio.data("question"), option: radio.val() },
        headers: { "RequestVerificationToken": token },
        success: function () {
            status.text(form.data("saved")).attr("class", "save-status good");
            $("#nav-" + radio.data("question")).addClass("answered");
            updateProgress();
        },
        error: function (xhr) {
            var message = xhr.responseJSON && xhr.responseJSON.message ? xhr.responseJSON.message : form.data("failed");
            status.text(message).attr("class", "save-status bad");
        }
    });
});

// Progress bar and counter follow the number of answered questions
function updateProgress() {
    var total = $(".question-card").length;
    var answered = $(".qgrid a.answered").length;
    $("#answeredCount").text(answered);
    $("#progressBar").css("width", (total === 0 ? 0 : answered * 100 / total) + "%");
}
