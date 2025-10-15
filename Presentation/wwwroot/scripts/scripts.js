"use strict";

$(() => {
  const input = document.querySelector("#phone");
  if (input) {
    window.intlTelInput(input, {
      autoHideDialCode: false,
      initialCountry: "eg",
      preferredCountries: [],
      separateDialCode: true,
    });
  }
});
