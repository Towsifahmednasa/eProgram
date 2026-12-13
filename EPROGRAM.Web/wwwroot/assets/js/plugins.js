(function () {
  var hasToast = !!document.querySelector("[toast-list]");
  var hasChoices = !!document.querySelector("[data-choices]");
  var hasProvider = !!document.querySelector("[data-provider]");

  if (hasToast) {
    document.writeln("<script type='text/javascript' src='https://cdn.jsdelivr.net/npm/toastify-js'><\/script>");
  }

  if (hasChoices) {
    document.writeln("<script type='text/javascript' src='/assets/libs/choices.js/public/assets/scripts/choices.min.js'><\/script>");
  }

  if (hasProvider) {
    document.writeln("<script type='text/javascript' src='/assets/libs/flatpickr/flatpickr.min.js'><\/script>");
  }
})();
