(function () {
  var ta = document.getElementById("fb-text");
  var counter = document.getElementById("fb-counter");
  if (ta && counter) {
    ta.addEventListener("input", function () {
      counter.textContent = ta.value.length + " van 200 tekens";
    });
  }
})();