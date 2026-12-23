// Açık / koyu tema.
// Sayfa çizilmeden önce çalışması için <head> içinde yüklenir.
// "auto" seçiliyken bilgisayarın temasını izler, kullanıcı isterse sabitler.
(function () {
    const storageKey = 'bracket-forge-theme';
    const systemDark = window.matchMedia('(prefers-color-scheme: dark)');

    function getChoice() {
        try {
            return localStorage.getItem(storageKey) || 'auto';
        } catch {
            return 'auto'; // Tarayıcı depolamaya izin vermiyorsa
        }
    }

    function applyTheme() {
        const choice = getChoice();
        const theme = choice === 'auto'
            ? (systemDark.matches ? 'dark' : 'light')
            : choice;

        // Bootstrap 5.3 ve brand.css bu özelliğe göre renk değiştirir
        document.documentElement.setAttribute('data-bs-theme', theme);

        document.querySelectorAll('[data-theme-choice]').forEach(function (button) {
            const active = button.dataset.themeChoice === choice;
            button.classList.toggle('active', active);
            button.setAttribute('aria-pressed', active);
        });
    }

    applyTheme();

    // Bilgisayarın teması değişince site de değişsin
    systemDark.addEventListener('change', applyTheme);

    document.addEventListener('DOMContentLoaded', function () {
        applyTheme();

        document.querySelectorAll('[data-theme-choice]').forEach(function (button) {
            button.addEventListener('click', function () {
                try {
                    localStorage.setItem(storageKey, button.dataset.themeChoice);
                } catch {
                    // Kaydedilemezse otomatik temada kalır
                }

                applyTheme();
            });
        });
    });
})();
