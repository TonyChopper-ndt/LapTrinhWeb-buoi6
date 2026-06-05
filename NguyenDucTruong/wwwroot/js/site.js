const weatherForm = document.querySelector(".weather-search");

if (weatherForm) {
    weatherForm.addEventListener("submit", function (event) {
        const input = weatherForm.querySelector("input");

        if (!input.value.trim()) {
            event.preventDefault();
            input.focus();
        }
    });
}
