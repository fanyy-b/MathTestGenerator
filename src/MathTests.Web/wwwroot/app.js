let currentTest = null;
const $ = id => document.getElementById(id);
const show = (id, visible = true) => $(id).classList.toggle("hidden", !visible);

$("generate").addEventListener("click", async () => {
  const count = Number($("count").value);
  if (!Number.isInteger(count) || count < 1 || count > 100) {
    alert("Zadejte počet příkladů od 1 do 100.");
    return;
  }
  const response = await fetch("/api/tests", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ type: $("testType").value, questionCount: count })
  });
  const data = await response.json();
  if (!response.ok) { alert(data.message || "Test se nepodařilo vytvořit."); return; }
  currentTest = data;
  $("problems").innerHTML = data.questions.map(q =>
    '<div class="problem"><span class="num">' + q.number + '.</span><span class="expression">' +
    q.minuend + ' − ' + q.subtrahend + ' =</span><span class="blank"></span></div>'
  ).join("");
  $("answerInputs").innerHTML = data.questions.map(q =>
    '<div class="answer-item"><label for="answer-' + q.number + '">' + q.number + '. příklad</label>' +
    '<input id="answer-' + q.number + '" type="number" inputmode="numeric" aria-label="Výsledek příkladu ' + q.number + '"></div>'
  ).join("");
  show("worksheet");
  show("checkPanel", false);
  show("results", false);
  show("ocrStatus", false);
  $("photo").value = "";
  window.scrollTo({ top: $("worksheet").offsetTop - 20, behavior: "smooth" });
});

$("newTest").addEventListener("click", () => {
  currentTest = null;
  show("worksheet", false);
  show("checkPanel", false);
  window.scrollTo({ top: 0, behavior: "smooth" });
});
$("print").addEventListener("click", () => window.print());
$("goCheck").addEventListener("click", () => {
  show("checkPanel");
  window.scrollTo({ top: $("checkPanel").offsetTop - 20, behavior: "smooth" });
});

$("photo").addEventListener("change", async event => {
  const file = event.target.files[0];
  if (!file || !currentTest) return;
  $("ocrStatus").textContent = "Probíhá lokální rozpoznávání…";
  show("ocrStatus");
  const form = new FormData();
  form.append("photo", file);
  try {
    const response = await fetch("/api/tests/" + currentTest.id + "/recognize", { method: "POST", body: form });
    const data = await response.json();
    $("ocrStatus").textContent = data.message || "Rozpoznávání se nezdařilo.";
    if (data.answers?.length) {
      for (const item of data.answers) {
        const field = $("answer-" + item.questionNumber);
        if (field && item.answer !== null) field.value = item.answer;
      }
    }
  } catch {
    $("ocrStatus").textContent = "OCR služba není dostupná. Odpovědi můžete zadat ručně.";
  }
});

$("checkAnswers").addEventListener("click", async () => {
  if (!currentTest) return;
  const answers = {};
  currentTest.questions.forEach(q => {
    const value = $("answer-" + q.number).value;
    answers[q.number] = value === "" ? null : Number(value);
  });
  const response = await fetch("/api/tests/" + currentTest.id + "/check", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ answers })
  });
  const data = await response.json();
  if (!response.ok) { alert(data.message || "Kontrola se nezdařila."); return; }
  $("results").innerHTML =
    '<div class="score">' + data.percentage + ' %</div><p><strong>' + data.correct + " z " +
    data.total + "</strong> správných odpovědí · " + data.incorrect + " chybných nebo chybějících</p>" +
    data.questions.map(q =>
      '<div class="result-line"><span>' + q.number + '. příklad</span><strong class="' +
      (q.isCorrect ? "correct" : "incorrect") + '">' +
      (q.isCorrect ? "Správně" : "Chyba · správně " + q.correctAnswer) + "</strong></div>"
    ).join("");
  show("results");
  $("results").scrollIntoView({ behavior: "smooth", block: "nearest" });
});