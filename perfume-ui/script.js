const sweetPerfumes = [
  "YSL Black Opium",
  "Lancôme La Vie Est Belle",
  "Kayali Vanilla 28"
];

const freshPerfumes = [
  "Chanel Chance Eau Fraîche",
  "Dolce & Gabbana Light Blue"
];

const list = document.getElementById("perfumeList");

document.getElementById("sweetBtn").addEventListener("click", () => {
  list.innerHTML = "";
  sweetPerfumes.forEach(p => {
    const li = document.createElement("li");
    li.textContent = p;
    list.appendChild(li);
  });
});

document.getElementById("freshBtn").addEventListener("click", () => {
  list.innerHTML = "";
  freshPerfumes.forEach(p => {
    const li = document.createElement("li");
    li.textContent = p;
    list.appendChild(li);
  });
});
