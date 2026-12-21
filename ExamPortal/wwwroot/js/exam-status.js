// Aktif/Pasif butonuna tıklanınca sayfa yenilenmeden durumu değiştirir (AJAX)
$(".status-button").on("click", function () {
    var button = $(this);
    $.ajax({
        url: "/Exam/ToggleActive",
        type: "POST",
        data: { id: button.data("id") },
        headers: { "RequestVerificationToken": $("#antiForgery input[name='__RequestVerificationToken']").val() },
        success: function (result) {
            if (result.isActive) {
                button.text("Aktif").removeClass("btn-secondary").addClass("btn-success");
            } else {
                button.text("Pasif").removeClass("btn-success").addClass("btn-secondary");
            }
        },
        error: function () {
            alert("Durum değiştirilemedi.");
        }
    });
});
