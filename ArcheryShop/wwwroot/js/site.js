// Scripturi client-side generale pentru ArcusShop
document.addEventListener('DOMContentLoaded', function () {
    // Inchide automat alertele dupa 4 secunde
    var alerts = document.querySelectorAll('.alert');
    alerts.forEach(function (alertEl) {
        setTimeout(function () {
            var bsAlert = bootstrap.Alert.getOrCreateInstance(alertEl);
            if (bsAlert) bsAlert.close();
        }, 4000);
    });
});
