const link = document.querySelector("[data-film]");
const dialog = document.querySelector("#film");
if (dialog && typeof dialog.showModal === "function") {
  const film = dialog.querySelector("video");
  link.addEventListener("click", event => {
    event.preventDefault();
    dialog.showModal();
    film.currentTime = 0;
    film.play().catch(() => { /* The native play control remains available. */ });
  });
  dialog.querySelector("button").addEventListener("click", () => dialog.close());
  dialog.addEventListener("close", () => { film.pause(); link.focus(); });
}
