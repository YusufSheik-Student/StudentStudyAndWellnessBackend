// ================== CONFIG ==================
// Base API URL (adjust to your running backend port)
const API_BASE = "https://localhost:7035/api"; // or http://localhost:5261/api

// ================== DASHBOARD ==================
async function loadDashboard() {
  const tasksContainer = document.getElementById("dashboardTasks");
  const wellnessContainer = document.getElementById("dashboardWellness");

  if (tasksContainer) {
    try {
      const res = await fetch(`${API_BASE}/tasks/1`); // assuming userId = 1
      const tasks = await res.json();
      tasksContainer.innerHTML = tasks.map(t => `
        <div class="task-card">
          <h3>${t.title}</h3>
          <p>Due: ${new Date(t.dueDate).toLocaleDateString()}</p>
        </div>
      `).join('');
    } catch (err) {
      tasksContainer.innerHTML = "<p>Could not load tasks.</p>";
    }
  }

  if (wellnessContainer) {
    try {
      const res = await fetch(`${API_BASE}/learner-mood/1`);
      const mood = await res.json();
      wellnessContainer.innerHTML = `
        <p>Mood: ${mood.currentMood}</p>
        <p>Suggested: ${mood.suggestion}</p>
      `;
    } catch (err) {
      wellnessContainer.innerHTML = "<p>Could not load wellness data.</p>";
    }
  }
}

// ================== TASKS PAGE ==================
async function loadTasksPage() {
  const tasksList = document.getElementById("tasksList");
  if (!tasksList) return;

  try {
    const res = await fetch(`${API_BASE}/tasks/1`);
    const tasks = await res.json();
    tasksList.innerHTML = tasks.map(t => `
      <div class="task-card">
        <h3>${t.title}</h3>
        <p>Due: ${new Date(t.dueDate).toLocaleDateString()}</p>
        <button onclick="editTask(${t.id})">Edit</button>
        <button onclick="deleteTask(${t.id})">Delete</button>
      </div>
    `).join('');
  } catch {
    tasksList.innerHTML = "<p>Could not load tasks.</p>";
  }
}

function editTask(id){ alert("Edit task " + id); }
function deleteTask(id){ alert("Delete task " + id); }

// ================== NOTES PAGE ==================
async function loadNotesPage() {
  const notesList = document.getElementById("notesList");
  if (!notesList) return;

  try {
    const res = await fetch(`${API_BASE}/notes/1`);
    const notes = await res.json();
    notesList.innerHTML = notes.map(n => `
      <div class="note-card">
        <h3>${n.title}</h3>
        <p>Uploaded by: ${n.author}</p>
        <p>Comment: ${n.comment}</p>
      </div>
    `).join('');
  } catch {
    notesList.innerHTML = "<p>Could not load notes.</p>";
  }
}

// ================== JOURNAL PAGE ==================
const analyzeBtn = document.getElementById('analyzeBtn');
const journalInput = document.getElementById('journalInput');
const moodResult = document.getElementById('moodResult');

if (analyzeBtn) {
  analyzeBtn.addEventListener('click', async () => {
    try {
      const res = await fetch(`${API_BASE}/journals/analyze`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userId: 1, text: journalInput.value })
      });
      const data = await res.json();
      moodResult.innerHTML = `<p>Mood: ${data.mood}</p><p>Suggested: ${data.suggestion}</p>`;
    } catch {
      moodResult.innerHTML = "<p>Could not analyze mood.</p>";
    }
  });
}

// ================== AI STUDY BUDDY ==================
const summarizeBtn = document.getElementById('summarizeBtn');
const generateFlashcardsBtn = document.getElementById('generateFlashcardsBtn');
const studyOutput = document.getElementById('studyOutput');
const fileUpload = document.getElementById('fileUpload');

if (summarizeBtn) {
  summarizeBtn.addEventListener('click', async () => {
    if (!fileUpload.files[0]) { alert("Please select a file."); return; }
    const formData = new FormData();
    formData.append("file", fileUpload.files[0]);
    formData.append("userId", 1);

    try {
      const res = await fetch(`${API_BASE}/ai-summaries/upload`, { method: 'POST', body: formData });
      const data = await res.json();
      studyOutput.innerHTML = `<h3>Summary:</h3><p>${data.summary}</p>`;
    } catch {
      studyOutput.innerHTML = "<p>Could not summarize file.</p>";
    }
  });
}

if (generateFlashcardsBtn) {
  generateFlashcardsBtn.addEventListener('click', async () => {
    try {
      const res = await fetch(`${API_BASE}/flashcards/1`);
      const cards = await res.json();
      studyOutput.innerHTML += `<h3>Flashcards:</h3><ul>${cards.map(c => `<li>Q: ${c.question} A: ${c.answer}</li>`).join('')}</ul>`;
    } catch {
      studyOutput.innerHTML += "<p>Could not generate flashcards.</p>";
    }
  });
}

// ================== CHATBOT ==================
const sendBtn = document.getElementById('sendBtn');
const chatBox = document.getElementById('chatBox');
const chatInput = document.getElementById('chatInput');

if (sendBtn) {
  sendBtn.addEventListener('click', async () => {
    const msg = chatInput.value.trim();
    if (!msg) return;

    const userP = document.createElement('p');
    userP.innerHTML = `<strong>You:</strong> ${msg}`;
    chatBox.appendChild(userP);

    try {
      const res = await fetch(`${API_BASE}/chatbot/ask`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userId: 1, message: msg })
      });
      const data = await res.json();
      const botP = document.createElement('p');
      botP.innerHTML = `<strong>Bot:</strong> ${data.reply}`;
      chatBox.appendChild(botP);
      chatInput.value = '';
      chatBox.scrollTop = chatBox.scrollHeight;
    } catch {
      const botP = document.createElement('p');
      botP.innerHTML = `<strong>Bot:</strong> Could not fetch answer.</p>`;
      chatBox.appendChild(botP);
    }
  });
}

// ================== INITIALIZE PAGES ==================
document.addEventListener("DOMContentLoaded", () => {
  loadDashboard();
  loadTasksPage();
  loadNotesPage();
});
