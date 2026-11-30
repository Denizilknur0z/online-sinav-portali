// AJAX: Aktif/Pasif butonuna basılınca sayfa yenilenmeden sunucuya istek gönderir.
$(".durum-butonu").on("click", function () {
    var buton = $(this);
    var sinavId = buton.data("id");
    var token = $("#csrfForm input[name='__RequestVerificationToken']").val();

    $.ajax({
        url: "/Sinav/AktifPasifYap",
        type: "POST",
        data: { id: sinavId },
        headers: { "RequestVerificationToken": token },
        success: function (sonuc) {
            // Sunucudan gelen { aktifMi: true/false } cevabına göre butonu güncelle
            if (sonuc.aktifMi) {
                buton.text("Aktif").removeClass("btn-secondary").addClass("btn-success");
            } else {
                buton.text("Pasif").removeClass("btn-success").addClass("btn-secondary");
            }
        },
        error: function () {
            alert("Durum değiştirilemedi.");
        }
    });
});
