// ==========================================
// ACCESSIBILITY SETTINGS
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const themeSelector =
        document.getElementById("themeSelector");

    const fontSizeSelector =
        document.getElementById("fontSizeSelector");

    const resetButton =
        document.getElementById("resetAccessibility");

    const root = document.documentElement;

    const validThemes = [
        "light",
        "dark",
        "high-contrast"
    ];

    const validFontSizes = [
        "100",
        "125",
        "150",
        "175",
        "200"
    ];

    // ==========================================
    // LOCAL STORAGE HELPERS
    // ==========================================

    function getPreference(key) {

        try {
            return localStorage.getItem(key);
        } catch {
            return null;
        }
    }

    function savePreference(key, value) {

        try {
            localStorage.setItem(key, value);
        } catch {
            // Settings still work for the current page.
        }
    }

    // ==========================================
    // APPLY COLOUR THEME
    // ==========================================

    function applyTheme(theme) {

        if (!validThemes.includes(theme)) {
            theme = "light";
        }

        root.setAttribute(
            "data-accessibility-theme",
            theme
        );

        root.setAttribute(
            "data-bs-theme",
            theme === "light" ? "light" : "dark"
        );

        savePreference("accessibilityTheme", theme);

        if (themeSelector) {
            themeSelector.value = theme;
        }
    }

    // ==========================================
    // APPLY FONT SIZE
    // ==========================================

    function applyFontSize(fontSize) {

        if (!validFontSizes.includes(fontSize)) {
            fontSize = "100";
        }

        root.setAttribute(
            "data-font-size",
            fontSize
        );

        savePreference(
            "accessibilityFontSize",
            fontSize
        );

        if (fontSizeSelector) {
            fontSizeSelector.value = fontSize;
        }
    }

    // ==========================================
    // LOAD SAVED PREFERENCES
    // ==========================================

    const savedTheme =
        getPreference("accessibilityTheme") || "light";

    const savedFontSize =
        getPreference("accessibilityFontSize") || "100";

    applyTheme(savedTheme);

    applyFontSize(savedFontSize);

    // ==========================================
    // THEME SELECTION
    // ==========================================

    if (themeSelector) {

        themeSelector.addEventListener("change", function () {

            applyTheme(this.value);

        });
    }

    // ==========================================
    // FONT SIZE SELECTION
    // ==========================================

    if (fontSizeSelector) {

        fontSizeSelector.addEventListener("change", function () {

            applyFontSize(this.value);

        });
    }

    // ==========================================
    // RESET ACCESSIBILITY SETTINGS
    // ==========================================

    if (resetButton) {

        resetButton.addEventListener("click", function () {

            applyTheme("light");

            applyFontSize("100");

        });
    }

     document.querySelectorAll("table tbody td")
        .forEach(function (cell) {

            cell.tabIndex = 0;

            cell.addEventListener("keydown", function (event) {

                if (event.target !== cell) {
                    return;
                }

                const row = cell.parentElement;
                const index = cell.cellIndex;

                let target = null;

                switch (event.key) {

                    case "ArrowRight":
                        target = row.cells[index + 1];
                        break;

                    case "ArrowLeft":
                        target = row.cells[index - 1];
                        break;

                    case "ArrowDown":
                        target =
                            row.nextElementSibling?.cells[index];
                        break;

                    case "ArrowUp":
                        target =
                            row.previousElementSibling?.cells[index];
                        break;
                }

                if (target) {
                    event.preventDefault();
                    target.focus();
                }
            });
        });

});
