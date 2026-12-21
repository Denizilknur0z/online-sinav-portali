// SignalR: shows a live notification on the dashboard when a student finishes an exam
// The message text comes from the data-template attribute of #liveResults
var connection = new signalR.HubConnectionBuilder().withUrl("/resultHub").build();

connection.on("AttemptSubmitted", function (student, exam, score, total) {
    var text = $("#liveResults").data("template")
        .replace("{student}", student).replace("{exam}", exam)
        .replace("{score}", score).replace("{total}", total);
    $("#liveResults").prepend($("<div class='alert alert-info'></div>").text(text));
});

connection.start();
