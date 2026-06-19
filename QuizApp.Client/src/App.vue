<template>
  <nav class="navbar navbar-expand-lg navbar-dark bg-primary mb-4">
    <div class="container">
      <a class="navbar-brand" href="#" @click="currentView = 'list'">QuizApp</a>
      <div class="navbar-nav">
        <a class="nav-link" href="#" @click="currentView = 'list'">Тесты</a>
        <a class="nav-link" href="#" @click="currentView = 'add'; resetForm()">Создать тест</a>
        <a class="nav-link" href="#" @click="currentView = 'history'">История</a>
      </div>
    </div>
  </nav>

  <div class="container mb-5">
    <input type="file" ref="fileInput" class="d-none" accept=".txt" @change="handleFileUpload">

    <div v-if="currentView === 'list'">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Список тестов</h2>
        <div>
          <button class="btn btn-outline-primary" @click="fileInput.click()">
            <i class="bi bi-upload"></i> Импорт из TXT
          </button>
        </div>
      </div>
      
      <div v-if="quizzes.length > 0" class="row mt-3">
        <div v-for="quiz in quizzes" :key="quiz.id" class="col-md-4 mb-3">
          <div class="card h-100 shadow-sm">
            <div class="card-body">
              <h5 class="card-title">{{ quiz.title }}</h5>
              <p class="card-text">{{ quiz.description }}</p>
              <div class="mb-3 d-flex flex-wrap gap-2">
                <span class="badge bg-secondary">
                  <i class="bi bi-clock"></i> {{ quiz.durationHours || 0 }} ч. {{ quiz.durationMinutes || 0 }} мин.
                </span>
                <span class="badge bg-info text-dark">
                  <i class="bi bi-star-fill text-warning"></i> Макс. баллов: {{ getQuizMaxPoints(quiz) }}
                </span>
              </div>
              <div class="d-flex justify-content-between align-items-center">
                <button class="btn btn-outline-primary" @click="startQuiz(quiz)">Пройти</button>
                <div>
                  <button class="btn btn-link text-warning p-1" @click="editQuiz(quiz)"><i class="bi bi-pencil-fill"></i></button>
                  <button class="btn btn-link text-danger p-1" @click="deleteQuiz(quiz.id)"><i class="bi bi-trash-fill"></i></button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div v-else class="text-center my-5 py-5 border rounded bg-light shadow-sm">
        <i class="bi bi-clipboard-plus display-1 text-muted mb-3 d-block"></i>
        <p class="lead text-muted">Никаких тестов пока нет. Будьте первым, кто создаст тест!</p>
        <button class="btn btn-success btn-lg px-4" @click="currentView = 'add'; resetForm()">
          <i class="bi bi-plus-lg"></i> Составить тест
        </button>
      </div>
    </div>

    <div v-else-if="currentView === 'add'">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>{{ newQuiz.id ? 'Редактировать тест' : 'Создать тест' }}</h2>
        <button v-if="!newQuiz.id" class="btn btn-outline-primary" @click="fileInput.click()">
          <i class="bi bi-upload"></i> Импорт из TXT
        </button>
      </div>

      <input v-model="newQuiz.title" class="form-control mb-2" placeholder="Название теста">
      <textarea v-model="newQuiz.description" class="form-control mb-3" placeholder="Описание теста"></textarea>
      
      <div class="card mb-3 p-3 bg-light">
        <h5>Ограничение по времени на тест</h5>
        <div class="row">
          <div class="col-md-6">
            <label class="form-label text-muted small">Часы:</label>
            <input type="number" v-model.number="newQuiz.durationHours" class="form-control" min="0" placeholder="0">
          </div>
          <div class="col-md-6">
            <label class="form-label text-muted small">Минуты:</label>
            <input type="number" v-model.number="newQuiz.durationMinutes" class="form-control" min="0" max="59" placeholder="5">
          </div>
        </div>
      </div>
      
      <div v-for="(q, qIndex) in newQuiz.questions" :key="qIndex" class="card mb-3 p-3 position-relative">
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
          <span class="fw-bold text-secondary">Вопрос №{{ qIndex + 1 }}</span>
          <button class="btn btn-outline-danger btn-sm" type="button" :disabled="newQuiz.questions.length <= 1" @click="removeQuestion(qIndex)">
            <i class="bi bi-trash"></i> Удалить вопрос
          </button>
        </div>

        <input v-model="q.text" class="form-control mb-2" placeholder="Текст вопроса">
        
        <div class="row mb-2">
          <div class="col-md-6">
            <label class="form-label text-muted small">Тип вопроса:</label>
            <select v-model="q.type" class="form-select">
              <option value="single">Одиночный выбор</option>
              <option value="multiple">Множественный выбор</option>
              <option value="text">Открытый текстовый ответ</option>
            </select>
          </div>
          <div class="col-md-6">
            <label class="form-label text-muted small">Уровень сложности (вес баллов):</label>
            <select v-model="q.difficulty" class="form-select">
              <option value="лёгкий">Лёгкий (1 балл)</option>
              <option value="средний">Средний (2 балла)</option>
              <option value="сложный">Сложный (3 балла)</option>
            </select>
          </div>
        </div>

        <div v-if="q.type !== 'text'">
          <div v-for="(opt, oIndex) in q.options" :key="oIndex" class="input-group mb-1">
            <div class="input-group-text">
              <input :type="q.type === 'single' ? 'radio' : 'checkbox'" :name="'q'+qIndex" :checked="q.correctIndices.map(Number).includes(oIndex)" @change="toggleCorrect(q, oIndex)">
            </div>
            <input v-model="opt.text" class="form-control" placeholder="Вариант ответа">
            <button class="btn btn-outline-danger" type="button" :disabled="q.options.length <= 1" @click="removeOption(q, oIndex)">
              <i class="bi bi-x-lg"></i>
            </button>
          </div>
          <button class="btn btn-sm btn-info mt-1" @click="q.options.push({text: ''})">+ Добавить вариант</button>
        </div>
        <div v-else>
          <input v-model="q.correctAnswer" class="form-control" placeholder="Введите точный правильный текст ответа для проверки">
        </div>
      </div>
      <button class="btn btn-outline-secondary" @click="addQuestionField">Еще вопрос</button>
      <button class="btn btn-success ms-2" @click="saveQuiz">Сохранить и опубликовать</button>
    </div>

    <div v-else-if="currentView === 'quiz'" class="card p-4 shadow">
      <div class="progress mb-3" style="height: 25px;">
        <div class="progress-bar progress-bar-striped progress-bar-animated bg-success" role="progressbar" :style="{ width: progressPercentage + '%' }">
          {{ answeredCount }} / {{ activeQuiz.questions.length }} отвечено ({{ progressPercentage }}%)
        </div>
      </div>

      <div class="alert alert-warning text-center fw-bold">Осталось времени: {{ Math.floor(timeLeft / 60) }}:{{ (timeLeft % 60).toString().padStart(2, '0') }}</div>
      
      <div class="d-flex justify-content-between mb-3 align-items-center">
        <button class="btn btn-outline-secondary" :disabled="currentQ === 0" @click="currentQ--">← Назад</button>
        <div>
          <span class="badge bg-info text-dark me-2">Сложность: {{ activeQuiz.questions[currentQ].difficulty || 'средний' }}</span>
          <span>Вопрос {{ currentQ + 1 }} / {{ activeQuiz.questions.length }}</span>
        </div>
        <button class="btn btn-outline-secondary" :disabled="currentQ === activeQuiz.questions.length - 1" @click="currentQ++">Вперед →</button>
      </div>

      <p class="lead fw-normal p-2 border-start border-primary border-4 bg-light">{{ activeQuiz.questions[currentQ].text }}</p>

      <div v-if="activeQuiz.questions[currentQ].type === 'single'" class="d-grid gap-2">
        <button v-for="(opt, i) in activeQuiz.questions[currentQ].options" :key="i" class="btn text-start p-3 border" :class="userAnswers[currentQ]?.map(Number).includes(i) ? 'btn-success text-white' : 'btn-light'" @click="userAnswers[currentQ] = [i]">{{ opt }}</button>
      </div>
      <div v-else-if="activeQuiz.questions[currentQ].type === 'multiple'" class="mb-3">
        <div v-for="(opt, i) in activeQuiz.questions[currentQ].options" :key="i" class="form-check text-start p-3 border rounded mb-2 bg-light">
          <input class="form-check-input ms-1 me-3" type="checkbox" :checked="userAnswers[currentQ]?.map(Number).includes(i)" @change="toggleMultiple(i)"> {{ opt }}
        </div>
      </div>
      <div v-else>
        <input v-model="userAnswers[currentQ]" class="form-control form-control-lg" placeholder="Введите ваш ответ...">
      </div>

      <button class="btn btn-success w-100 mt-4 py-2 fw-bold" @click="finishQuiz">Завершить тест</button>
    </div>

    <div v-else-if="currentView === 'result'" class="card p-4 shadow border-0 text-center">
      <h2 class="mb-2">Тест завершен!</h2>
      <div class="display-2 fw-bold my-2 text-primary">{{ testResult.scorePercent }}%</div>
      <p class="fs-4 mb-1">Набрано баллов: <strong class="text-success">{{ testResult.earnedPoints }}</strong> из <strong>{{ testResult.totalPoints }}</strong></p>
      <p class="lead text-muted small">Вы полностью правильно ответили на {{ testResult.correctCount }} из {{ testResult.totalQuestions }} вопросов.</p>
      <div class="text-secondary mb-4"><i class="bi bi-stopwatch"></i> Затраченное время: {{ testResult.timeSpent }}</div>
      
      <div class="d-flex justify-content-center gap-3">
        <button class="btn btn-outline-primary px-4" @click="showDetails = !showDetails">
          {{ showDetails ? 'Скрыть подробности' : 'Подробнее' }} 
          <i class="bi ms-1" :class="showDetails ? 'bi-chevron-up' : 'bi-chevron-down'"></i>
        </button>
        <button class="btn btn-success px-4" @click="currentView = 'list'">К списку тестов</button>
      </div>

      <div v-if="showDetails" class="mt-4 text-start border-top pt-4 curtain-animation">
        <h4 class="mb-4 text-dark"><i class="bi bi-journal-check"></i> Детальный разбор вопросов:</h4>
        <div v-for="(item, idx) in testResult.details" :key="idx" class="card mb-3 border-0 shadow-sm">
          <div class="card-body rounded" :class="item.isCorrect ? 'bg-success-subtle border-start border-success border-4' : (item.isPartial ? 'bg-warning-subtle border-start border-warning border-4' : 'bg-danger-subtle border-start border-danger border-4')">
            <h5 class="card-title d-flex justify-content-between flex-wrap gap-2">
              <span>Вопрос {{ idx + 1 }}: {{ item.text }}</span>
              <span class="badge" :class="item.isCorrect ? 'bg-success' : (item.isPartial ? 'bg-warning text-dark' : 'bg-danger')">
                {{ item.earnedPoints }} б. из {{ item.points }} б. ({{ item.isCorrect ? 'Правильно' : (item.isPartial ? 'Частично' : 'Ошибка') }})
              </span>
            </h5>
            <div class="mt-2 bg-white p-3 rounded border">
              <p class="mb-2"><strong>Ваш ответ:</strong> <span :class="{'text-danger fw-bold': !item.isCorrect && !item.isPartial, 'text-warning-dark fw-bold': item.isPartial, 'text-success fw-bold': item.isCorrect}">{{ item.userAnsText }}</span></p>
              <p class="mb-0" v-if="!item.isCorrect"><strong>Правильный ответ:</strong> <span class="text-success fw-bold">{{ item.correctAnsText }}</span></p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div v-else-if="currentView === 'history'">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>История прохождения тестов</h2>
        <button v-if="history.length > 0" class="btn btn-outline-danger btn-sm" @click="clearHistory">
          <i class="bi bi-trash"></i> Очистить историю
         </button>
      </div>
      
      <div v-if="history.length === 0" class="alert alert-secondary">Вы еще не прошли ни одного теста.</div>
      <ul v-else class="list-group">
        <li v-for="(item, i) in history" :key="i" class="list-group-item d-flex justify-content-between align-items-center flex-wrap">
          <div>
            <strong class="fs-5 text-primary">{{ item.title }}</strong><br>
            <small class="text-muted"><i class="bi bi-calendar-event"></i> Дата завершения: {{ item.date }}</small>
          </div>
          <div class="text-end">
            <span class="badge bg-primary text-white fs-6 p-2 me-2">{{ item.score }}</span>
            <span class="badge bg-warning text-dark fs-6 p-2"><i class="bi bi-hourglass-split"></i> {{ item.duration }}</span>
          </div>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'

// СОСТОЯНИЕ ИНТЕРФЕЙСА
const currentView = ref('list'); 
const quizzes = ref([]); 
const activeQuiz = ref(null);
const currentQ = ref(0); 
const userAnswers = ref({}); 
const timeLeft = ref(300); 
let timer = null;

// ИСТОРИЯ И РЕЗУЛЬТАТЫ
const history = ref(JSON.parse(localStorage.getItem('quizHistory') || '[]'));
const testResult = ref({ scorePercent: 0, correctCount: 0, totalQuestions: 0, totalPoints: 0, earnedPoints: 0, details: [], timeSpent: '' });
const showDetails = ref(false);

// ДАННЫЕ ДЛЯ ФОРМЫ СОЗДАНИЯ/РЕДАКТИРОВАНИЯ
const newQuiz = ref({ title: '', description: '', durationHours: 0, durationMinutes: 5, questions: [{ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' }] })

// REFS ДЛЯ ИНПУТА
const fileInput = ref(null);

// ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ФОРМЫ
const resetForm = () => { newQuiz.value = { title: '', description: '', durationHours: 0, durationMinutes: 5, questions: [{ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' }] } }
const addQuestionField = () => newQuiz.value.questions.push({ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' })

const toggleCorrect = (q, oIndex) => { 
  if (q.type === 'single') {
    q.correctIndices = [oIndex];
  } else { 
    const mapped = q.correctIndices.map(Number);
    const i = mapped.indexOf(Number(oIndex)); 
    i > -1 ? q.correctIndices.splice(i, 1) : q.correctIndices.push(oIndex);
  } 
}

const toggleMultiple = (i) => { 
  if(!userAnswers.value[currentQ.value]) userAnswers.value[currentQ.value] = []; 
  const mapped = userAnswers.value[currentQ.value].map(Number);
  const idx = mapped.indexOf(Number(i)); 
  idx > -1 ? userAnswers.value[currentQ.value].splice(idx, 1) : userAnswers.value[currentQ.value].push(i) 
}

// СИСТЕМА ПОДПИСЕЙ И БАЛЛОВ ПО СЛОЖНОСТИ
const getQuestionPoints = (difficulty) => {
  if (difficulty === 'лёгкий') return 1;
  if (difficulty === 'сложный') return 3;
  return 2; 
}

const getQuizMaxPoints = (quiz) => {
  if (!quiz || !quiz.questions) return 0;
  return quiz.questions.reduce((sum, q) => sum + getQuestionPoints(q.difficulty), 0);
}

const removeQuestion = (qIndex) => {
  if (newQuiz.value.questions.length > 1) {
    newQuiz.value.questions.splice(qIndex, 1);
  }
}

const removeOption = (q, oIndex) => {
  q.options.splice(oIndex, 1);
  q.correctIndices = q.correctIndices
    .map(Number)
    .filter(idx => idx !== Number(oIndex))
    .map(idx => idx > Number(oIndex) ? idx - 1 : idx);
}

// ИМПОРТ ТЕСТА ИЗ TXT ФАЙЛА
const handleFileUpload = (event) => {
  const file = event.target.files[0];
  if (!file) return;

  const reader = new FileReader();
  reader.onload = (e) => {
    try {
      const text = e.target.result;
      const parsedQuiz = parseTxtToQuiz(text);
      
      if (!parsedQuiz.title) {
        alert('Ошибка импорта: В файле не найдено название теста.');
        return;
      }
      if (parsedQuiz.questions.length === 0) {
        alert('Ошибка импорта: В файле не обнаружено вопросов.');
        return;
      }

      newQuiz.value = parsedQuiz;
      currentView.value = 'add';
      event.target.value = '';
    } catch (err) {
      alert('Произошла ошибка при разборе файла: ' + err.message);
    }
  };
  reader.readAsText(file, 'UTF-8');
};

const parseTxtToQuiz = (text) => {
  const lines = text.split('\n');
  const quiz = { title: '', description: '', durationHours: 0, durationMinutes: 5, questions: [] };
  let currentQuestion = null;

  for (let i = 0; i < lines.length; i++) {
    const line = lines[i].trim();
    if (!line) continue;

    if (line.startsWith('Название:')) {
      quiz.title = line.replace('Название:', '').trim();
    } else if (line.startsWith('Описание:')) {
      quiz.description = line.replace('Описание:', '').trim();
    } else if (line.startsWith('Часы:')) {
      quiz.durationHours = parseInt(line.replace('Часы:', '').trim()) || 0;
    } else if (line.startsWith('Минуты:')) {
      quiz.durationMinutes = parseInt(line.replace('Минуты:', '').trim()) || 0;
    } 
    else if (line.startsWith('Вопрос:')) {
      if (currentQuestion) quiz.questions.push(currentQuestion);
      currentQuestion = { text: line.replace('Вопрос:', '').trim(), type: 'single', difficulty: 'средний', options: [], correctIndices: [], correctAnswer: '' };
    } 
    else if (currentQuestion) {
      if (line.startsWith('Тип:')) {
        currentQuestion.type = line.replace('Тип:', '').trim();
      } else if (line.startsWith('Сложность:')) {
        currentQuestion.difficulty = line.replace('Сложность:', '').trim();
      } else if (line.startsWith('Ответ:')) {
        currentQuestion.correctAnswer = line.replace('Ответ:', '').trim();
      } 
      else if (line.startsWith('+') || line.startsWith('-')) {
        const isCorrect = line.startsWith('+');
        const optionText = line.substring(1).trim();
        currentQuestion.options.push({ text: optionText });
        if (isCorrect) {
          currentQuestion.correctIndices.push(currentQuestion.options.length - 1);
        }
      }
    }
  }
  if (currentQuestion) quiz.questions.push(currentQuestion);
  return quiz;
};

// УПРАВЛЕНИЕ ПРОХОЖДЕНИЕМ ТЕСТА
const startQuiz = (quiz) => { 
  activeQuiz.value = quiz; 
  currentQ.value = 0; 
  userAnswers.value = {}; 
  
  const hours = quiz.durationHours || 0;
  const minutes = quiz.durationMinutes || 0;
  timeLeft.value = (hours * 3600) + (minutes * 60);
  if (timeLeft.value <= 0) timeLeft.value = 300; 
  
  activeQuiz.value.totalTimeAllocated = timeLeft.value;
  timer = setInterval(() => { if (timeLeft.value > 0) timeLeft.value--; else finishQuiz(); }, 1000); 
  currentView.value = 'quiz' 
}

const finishQuiz = () => { 
  clearInterval(timer); 
  
  let correctCount = 0;
  let totalPoints = 0;
  let earnedPoints = 0;
  const totalQuestions = activeQuiz.value.questions.length;
  const detailsList = [];

  activeQuiz.value.questions.forEach((q, index) => {
    const userAns = userAnswers.value[index];
    let isCorrect = false;
    let isPartial = false;
    let userAnsText = '';
    let correctAnsText = '';
    let questionEarnedPoints = 0;

    const pointsWeight = getQuestionPoints(q.difficulty);
    totalPoints += pointsWeight;

    if (q.type === 'single') {
      const userIdx = userAns ? userAns[0] : null;
      const correctIdx = q.correctIndices[0];
      isCorrect = userIdx !== null && Number(userIdx) === Number(correctIdx);
      userAnsText = userIdx !== null && q.options[Number(userIdx)] ? q.options[Number(userIdx)] : 'Ответ не выбран';
      correctAnsText = q.options[Number(correctIdx)] || 'Не указан';
      if (isCorrect) questionEarnedPoints = pointsWeight;
    } 
    else if (q.type === 'multiple') {
      const uAnsArr = userAns || [];
      const cAnsArr = q.correctIndices || [];
      
      userAnsText = uAnsArr.map(i => q.options[Number(i)]).join(', ') || 'Ответ не выбран';
      correctAnsText = cAnsArr.map(i => q.options[Number(i)]).join(', ');

      if (cAnsArr.length > 0) {
        // Сколько правильных вариантов выбрал пользователь (безопасное сравнение через приведение типов)
        const correctSelected = uAnsArr.filter(v => cAnsArr.map(Number).includes(Number(v))).length;
        
        // Считаем долю правильных ответов
        let share = correctSelected / cAnsArr.length;
        
        // Античит: если пользователь выделил абсолютно все чекбоксы в вопросе, то за вопрос 0 баллов
        if (uAnsArr.length === q.options.length) {
          share = 0;
        }
        
        questionEarnedPoints = Math.round(share * pointsWeight * 100) / 100;
        
        if (questionEarnedPoints === pointsWeight) {
          isCorrect = true;
        } else if (questionEarnedPoints > 0) {
          isPartial = true;
        }
      }
    } 
    else if (q.type === 'text') {
      const uText = (userAns || '').toString().trim().toLowerCase();
      const cText = (q.correctAnswer || '').toString().trim().toLowerCase();
      isCorrect = uText === cText;
      userAnsText = userAns || 'Ответ не введен';
      correctAnsText = q.correctAnswer;
      if (isCorrect) questionEarnedPoints = pointsWeight;
    }

    if (isCorrect) correctCount++;

    earnedPoints += questionEarnedPoints;

    detailsList.push({
      text: q.text,
      userAnsText,
      correctAnsText,
      isCorrect,
      isPartial,
      points: pointsWeight,
      earnedPoints: questionEarnedPoints
    });
  });

  earnedPoints = Math.round(earnedPoints * 100) / 100;
  const scorePercent = totalPoints > 0 ? Math.round((earnedPoints / totalPoints) * 100) : 0;

  const totalSecondsAllocated = activeQuiz.value?.totalTimeAllocated || 300;
  const secondsSpent = totalSecondsAllocated - timeLeft.value;
  const spentHours = Math.floor(secondsSpent / 3600);
  const spentMinutes = Math.floor((secondsSpent % 3600) / 60);
  const spentSeconds = secondsSpent % 60;
  const timeSpentString = `${spentHours} ч. ${spentMinutes} мин. ${spentSeconds} сек.`;
  
  const now = new Date();
  const dateString = now.toLocaleString('ru-RU');
  
  testResult.value = { scorePercent, correctCount, totalQuestions, totalPoints, earnedPoints, details: detailsList, timeSpent: timeSpentString };
  showDetails.value = false;

  const historyItem = {
    title: activeQuiz.value?.title || 'Без названия',
    date: dateString,
    duration: timeSpentString,
    score: `${scorePercent}% (${earnedPoints}/${totalPoints} б.)`
  };
  
  history.value.push(historyItem);
  localStorage.setItem('quizHistory', JSON.stringify(history.value));
  currentView.value = 'result'; 
}

const clearHistory = () => {
  if (confirm('Вы уверены, что хотите удалить всю историю прохождений?')) {
    history.value = [];
    localStorage.removeItem('quizHistory');
  }
}

// СВЯЗЬ С backend (C# API)
const editQuiz = (quiz) => { 
  newQuiz.value = JSON.parse(JSON.stringify(quiz)); 
  newQuiz.value.durationHours = quiz.durationHours || 0;
  newQuiz.value.durationMinutes = quiz.durationMinutes || 0;
  newQuiz.value.questions = newQuiz.value.questions.map(q => ({ 
    ...q, 
    difficulty: q.difficulty || 'средний',
    options: (q.options || []).map(text => ({ text })) 
  })); 
  currentView.value = 'add' 
}

const deleteQuiz = async (id) => { if(confirm('Удалить этот тест?')) { await fetch(`http://localhost:5207/api/quizzes/${id}`, { method: 'DELETE' }); fetchQuizzes(); } }

const saveQuiz = async () => { 
  if (!newQuiz.value.title || !newQuiz.value.title.trim()) {
    alert('Ошибка валидации: Укажите название теста.');
    return;
  }

  for (let i = 0; i < newQuiz.value.questions.length; i++) {
    const q = newQuiz.value.questions[i];
    if (!q.text || !q.text.trim()) {
      alert(`Ошибка валидации: Заполните текст вопроса №${i + 1}.`);
      return;
    }
    if (q.type === 'text') {
      if (!q.correctAnswer || !q.correctAnswer.trim()) {
        alert(`Ошибка валидации: Укажите правильный ответ для открытого вопроса №${i + 1}.`);
        return;
      }
    } else {
      if (!q.correctIndices || q.correctIndices.length === 0) {
        alert(`Ошибка валидации: Выберите хотя бы один правильный вариант ответа в вопросе №${i + 1}.`);
        return;
      }
      const hasEmptyOption = q.options.some(o => !o.text || !o.text.trim());
      if (hasEmptyOption) {
        alert(`Ошибка валидации: Заполните текстовые поля у всех вариантов ответа в вопросе №${i + 1}.`);
        return;
      }
    }
  }

  const method = newQuiz.value.id ? 'PUT' : 'POST'; 
  const url = newQuiz.value.id ? `http://localhost:5207/api/quizzes/${newQuiz.value.id}` : 'http://localhost:5207/api/quizzes'; 
  
  try {
    const response = await fetch(url, { 
      method: method, 
      headers: { 'Content-Type': 'application/json' }, 
      body: JSON.stringify({
        ...newQuiz.value, 
        questions: newQuiz.value.questions.map(q => ({ 
          ...q, 
          options: q.type === 'text' ? [] : q.options.map(o => o.text) 
        }))
      }) 
    }); 

    if (!response.ok) {
      const errorData = await response.json().catch(() => ({}));
      alert(`Ошибка сервера (${response.status}): ${errorData.message || 'Не удалось сохранить тест.'}`);
      return; 
    }

    currentView.value = 'list'; 
    fetchQuizzes();
  } catch (error) {
    alert(`Ошибка сети: Не удалось связаться с сервером API. Подробности: ${error.message}`);
  }
}

const fetchQuizzes = async () => { const res = await fetch('http://localhost:5207/api/quizzes'); if (res.ok) quizzes.value = await res.json() }

// PROGRESS BAR ВЫЧИСЛЕНИЯ
const answeredCount = computed(() => {
  if (!activeQuiz.value) return 0;
  return activeQuiz.value.questions.filter((q, index) => {
    const ans = userAnswers.value[index];
    if (ans === undefined || ans === null) return false;
    if (Array.isArray(ans)) return ans.length > 0;
    if (typeof ans === 'string') return ans.trim().length > 0;
    return true;
  }).length;
});

const progressPercentage = computed(() => {
  if (!activeQuiz.value || activeQuiz.value.questions.length === 0) return 0;
  return Math.round((answeredCount.value / activeQuiz.value.questions.length) * 100);
});

onMounted(fetchQuizzes)
</script>

<style scoped>
.curtain-animation {
  animation: slideDown 0.4s cubic-bezier(0.16, 1, 0.3, 1) forwards;
}

@keyframes slideDown {
  from { opacity: 0; transform: translateY(-20px); }
  to { opacity: 1; transform: translateY(0); }
}

.bg-success-subtle { background-color: #d1e7dd !important; color: #0f5132 !important; }
.bg-danger-subtle { background-color: #f8d7da !important; color: #842029 !important; }
.bg-warning-subtle { background-color: #fff3cd !important; color: #664d03 !important; }
.text-warning-dark { color: #664d03 !important; }
</style>