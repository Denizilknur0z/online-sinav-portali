// SignalR: bir öğrenci sınavı bitirince yönetici panelinde canlı bildirim gösterir
var connection = new signalR.HubConnectionBuilder().withUrl("/resultHub").build();

connection.on("AttemptSubmitted", function (student, exam, score, total) {
    var item = $("<div class='alert alert-info'></div>")
        .text(student + " \"" + exam + "\" sınavını bitirdi: " + score + " / " + total);
    $("#liveResults").prepend(item);
});

connection.start();
