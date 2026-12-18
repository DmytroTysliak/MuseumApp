const API_URL = "/api/exhibits";
const gallery = document.getElementById("gallery");
const form = document.getElementById("exhibit-form");
const message = document.getElementById("form-message");

// 1) GET: отримання списку експонатів
async function loadExhibits() {
  try {
    const response = await fetch(API_URL);
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    renderGallery(await response.json());
  } catch (err) {
    gallery.innerHTML = `<p class="status error">Не вдалося завантажити експонати: ${escapeHtml(err.message)}</p>`;
  }
}

function renderGallery(exhibits) {
  if (exhibits.length === 0) {
    gallery.innerHTML = `<p class="status">Експонатів ще немає. Додайте перший за допомогою форми нижче.</p>`;
    return;
  }
  gallery.innerHTML = exhibits.map(e => `
    <article class="exhibit">
      <div class="frame"><img src="${escapeHtml(e.photoUrl)}" alt="${escapeHtml(e.title)}" loading="lazy"></div>
      <div class="placard">
        <h3>${escapeHtml(e.title)}</h3>
        <p class="author">${escapeHtml(e.author)}</p>
        <p class="period">Виставка: ${escapeHtml(e.exhibitionPeriod)}</p>
        <div class="tags">${(e.tags || []).map(t => `<span>${escapeHtml(t)}</span>`).join("")}</div>
      </div>
    </article>`).join("");
}

// 2) POST: додавання експонату. JS-масив tags -> List<string> у C#
form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const data = new FormData(form);
  const exhibit = {
    title: data.get("title").trim(),
    author: data.get("author").trim(),
    exhibitionPeriod: data.get("period").trim(),
    photoUrl: data.get("photo").trim(),
    tags: data.get("tags").split(",").map(t => t.trim()).filter(Boolean)
  };
  const button = form.querySelector("button");
  button.disabled = true;
  setMessage("", "");
  try {
    const response = await fetch(API_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(exhibit)
    });
    if (!response.ok) throw new Error(await response.text() || `HTTP ${response.status}`);
    form.reset();
    setMessage("Експонат збережено.", "ok");
    await loadExhibits();
  } catch (err) {
    setMessage(`Не вдалося зберегти: ${err.message}`, "error");
  } finally {
    button.disabled = false;
  }
});

function setMessage(text, kind) { message.textContent = text; message.className = kind; }

function escapeHtml(v) {
  return String(v ?? "").replace(/[&<>"']/g, c => ({ "&":"&amp;", "<":"&lt;", ">":"&gt;", '"':"&quot;", "'":"&#39;" }[c]));
}

loadExhibits();
