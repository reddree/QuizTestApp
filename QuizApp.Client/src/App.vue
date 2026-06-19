<template>
  <!-- Современный Navbar с эффектом Glassmorphism -->
  <nav class="glass-navbar sticky-top mb-4">
    <div class="container d-flex justify-content-between align-items-center py-3">
      <a class="navbar-brand fw-bold fs-4 text-primary-custom d-flex align-items-center gap-2" href="#" @click="currentView = 'list'">
        <i class="bi bi-layers-fill"></i> QuizApp
      </a>
      <div class="d-flex gap-3 nav-links">
        <a href="#" :class="{ active: currentView === 'list' }" @click.prevent="currentView = 'list'">Тесты</a>
        <a href="#" :class="{ active: currentView === 'add' }" @click.prevent="currentView = 'add'; resetForm()">Создать</a>
        <a href="#" :class="{ active: currentView === 'history' }" @click.prevent="currentView = 'history'">История</a>
      </div>
    </div>
  </nav>

  <div class="container mb-5">
    <input type="file" ref="fileInput" class="d-none" accept=".txt" @change="handleFileUpload">

    <!-- Плавный переход между экранами -->
    <transition name="fade" mode="out-in">
      
      <!-- ЭКРАН 1: СПИСОК ТЕСТОВ -->
      <div v-if="currentView === 'list'" key="list">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h2 class="fw-bold m-0">Доступные тесты</h2>
          <button class="btn btn-custom-outline" @click="fileInput.click()">
            <i class="bi bi-upload"></i> Импорт TXT
          </button>
        </div>
        
        <div v-if="quizzes.length > 0" class="row mt-3 g-4">
          <div v-for="quiz in quizzes" :key="quiz.id" class="col-md-6 col-lg-4">
            <div class="modern-card h-100 d-flex flex-column">
              <div class="card-body-custom flex-grow-1">
                <h5 class="fw-bold mb-2">{{ quiz.title }}</h5>
                <p class="text-muted small mb-4 line-clamp-2">{{ quiz.description || 'Описание отсутствует' }}</p>
                <div class="d-flex flex-wrap gap-2 mb-4">
                  <span class="modern-badge">
                    <i class="bi bi-clock"></i> {{ quiz.durationHours || 0 }}ч {{ quiz.durationMinutes || 0 }}м
                  </span>
                  <span class="modern-badge highlight">
                    <i class="bi bi-star-fill text-warning"></i> {{ getQuizMaxPoints(quiz) }} баллов
                  </span>
                </div>
              </div>
              <div class="card-footer-custom d-flex justify-content-between align-items-center">
                <button class="btn btn-custom-primary px-4" @click="startQuiz(quiz)">Пройти</button>
                <div class="action-buttons">
                  <button class="icon-btn text-warning" @click="editQuiz(quiz)"><i class="bi bi-pencil-fill"></i></button>
                  <button class="icon-btn text-danger" @click="deleteQuiz(quiz.id)"><i class="bi bi-trash-fill"></i></button>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div v-else class="empty-state">
          <div class="empty-icon"><i class="bi bi-inboxes"></i></div>
          <h4 class="fw-bold mt-3">Тестов пока нет</h4>
          <p class="text-muted">Создайте свой первый квиз прямо сейчас.</p>
          <button class="btn btn-custom-primary btn-lg mt-2" @click="currentView = 'add'; resetForm()">
            <i class="bi bi-plus-lg"></i> Создать тест
          </button>
        </div>
      </div>

      <!-- ЭКРАН 2: СОЗДАНИЕ/РЕДАКТИРОВАНИЕ -->
      <div v-else-if="currentView === 'add'" key="add" class="modern-card p-4 p-md-5 mx-auto" style="max-width: 800px;">
        <div class="d-flex justify-content-between align-items-center mb-4 pb-3 border-bottom">
          <h2 class="fw-bold m-0">{{ newQuiz.id ? 'Редактировать тест' : 'Создать тест' }}</h2>
          <button v-if="!newQuiz.id" class="btn btn-custom-outline btn-sm" @click="fileInput.click()">
            <i class="bi bi-upload"></i> Импорт TXT
          </button>
        </div>

        <div class="form-group mb-4">
          <label class="form-label fw-semibold">Название теста</label>
          <input v-model="newQuiz.title" class="modern-input" placeholder="Например: Тест по истории">
        </div>
        
        <div class="form-group mb-4">
          <label class="form-label fw-semibold">Описание</label>
          <textarea v-model="newQuiz.description" class="modern-input" rows="3" placeholder="О чем этот тест?"></textarea>
        </div>
        
        <div class="timer-settings p-3 mb-5 rounded">
          <h6 class="fw-bold mb-3 d-flex align-items-center gap-2"><i class="bi bi-hourglass-split"></i> Лимит времени</h6>
          <div class="row g-3">
            <div class="col-6">
              <label class="small text-muted mb-1">Часы</label>
              <input type="number" v-model.number="newQuiz.durationHours" class="modern-input" min="0">
            </div>
            <div class="col-6">
              <label class="small text-muted mb-1">Минуты</label>
              <input type="number" v-model.number="newQuiz.durationMinutes" class="modern-input" min="0" max="59">
            </div>
          </div>
        </div>
        
        <h4 class="fw-bold mb-4">Вопросы</h4>
        
        <!-- Карточка вопроса -->
        <transition-group name="fade">
          <div v-for="(q, qIndex) in newQuiz.questions" :key="qIndex" class="question-edit-card mb-4">
            <div class="d-flex justify-content-between align-items-center mb-3">
              <span class="question-number">Вопрос {{ qIndex + 1 }}</span>
              <button class="btn btn-sm btn-outline-danger rounded-pill" :disabled="newQuiz.questions.length <= 1" @click="removeQuestion(qIndex)">
                <i class="bi bi-trash"></i>
              </button>
            </div>

            <input v-model="q.text" class="modern-input mb-3" placeholder="Введите текст вопроса...">
            
            <div class="row g-3 mb-4">
              <div class="col-md-6">
                <label class="small text-muted mb-1">Тип ответа:</label>
                <select v-model="q.type" class="modern-input form-select">
                  <option value="single">Один вариант</option>
                  <option value="multiple">Несколько вариантов</option>
                  <option value="text">Текстовый ответ</option>
                </select>
              </div>
              <div class="col-md-6">
                <label class="small text-muted mb-1">Сложность:</label>
                <select v-model="q.difficulty" class="modern-input form-select">
                  <option value="лёгкий">Лёгкий (1 балл)</option>
                  <option value="средний">Средний (2 балла)</option>
                  <option value="сложный">Сложный (3 балла)</option>
                </select>
              </div>
            </div>

            <div v-if="q.type !== 'text'" class="options-container">
              <label class="small text-muted mb-2">Варианты ответов (отметьте правильные):</label>
              <div v-for="(opt, oIndex) in q.options" :key="oIndex" class="d-flex align-items-center gap-2 mb-2">
                <div class="custom-check">
                  <input :type="q.type === 'single' ? 'radio' : 'checkbox'" :name="'q'+qIndex" :checked="q.correctIndices.map(Number).includes(oIndex)" @change="toggleCorrect(q, oIndex)">
                </div>
                <input v-model="opt.text" class="modern-input flex-grow-1" placeholder="Вариант ответа">
                <button class="btn text-danger p-2" type="button" :disabled="q.options.length <= 1" @click="removeOption(q, oIndex)"><i class="bi bi-x-lg"></i></button>
              </div>
              <button class="btn btn-sm btn-light text-primary fw-semibold mt-2" @click="q.options.push({text: ''})">+ Добавить вариант</button>
            </div>
            <div v-else>
              <label class="small text-muted mb-1">Точный правильный ответ:</label>
              <input v-model="q.correctAnswer" class="modern-input" placeholder="Введите ответ...">
            </div>
          </div>
        </transition-group>

        <div class="d-flex flex-column flex-md-row gap-3 mt-5">
          <button class="btn btn-light fw-bold flex-grow-1 py-3" @click="addQuestionField">
            <i class="bi bi-plus-circle"></i> Добавить вопрос
          </button>
          <button class="btn btn-custom-primary fw-bold flex-grow-1 py-3" @click="saveQuiz">
            <i class="bi bi-check2-circle"></i> Сохранить тест
          </button>
        </div>
      </div>

      <!-- ЭКРАН 3: ПРОХОЖДЕНИЕ ТЕСТА -->
      <div v-else-if="currentView === 'quiz'" key="quiz" class="modern-card mx-auto p-0 overflow-hidden" style="max-width: 700px;">
        <!-- Хедер плеера -->
        <div class="quiz-header text-white p-4 text-center position-relative">
          <h4 class="fw-bold mb-1">{{ activeQuiz.title }}</h4>
          <div class="timer-badge">
            <i class="bi bi-stopwatch"></i> {{ Math.floor(timeLeft / 60) }}:{{ (timeLeft % 60).toString().padStart(2, '0') }}
          </div>
        </div>
        
        <!-- Прогресс -->
        <div class="progress custom-progress rounded-0" style="height: 6px;">
          <div class="progress-bar" role="progressbar" :style="{ width: progressPercentage + '%' }"></div>
        </div>

        <div class="p-4 p-md-5">
          <div class="d-flex justify-content-between align-items-center mb-4">
            <span class="badge bg-light text-dark border px-3 py-2 rounded-pill fw-normal">Вопрос {{ currentQ + 1 }} из {{ activeQuiz.questions.length }}</span>
            <span class="badge" :class="getDifficultyClass(activeQuiz.questions[currentQ].difficulty)">
              {{ activeQuiz.questions[currentQ].difficulty }}
            </span>
          </div>

          <h3 class="fw-bold mb-4 line-height-base">{{ activeQuiz.questions[currentQ].text }}</h3>

          <!-- Варианты ответов -->
          <div class="answer-options mt-4">
            <div v-if="activeQuiz.questions[currentQ].type === 'single'" class="d-grid gap-3">
              <button v-for="(opt, i) in activeQuiz.questions[currentQ].options" :key="i" 
                      class="btn answer-btn" 
                      :class="{'selected': userAnswers[currentQ]?.map(Number).includes(i)}" 
                      @click="userAnswers[currentQ] = [i]">
                <span class="answer-letter">{{ String.fromCharCode(65 + i) }}</span>
                {{ opt }}
              </button>
            </div>
            
            <div v-else-if="activeQuiz.questions[currentQ].type === 'multiple'" class="d-grid gap-3">
              <div v-for="(opt, i) in activeQuiz.questions[currentQ].options" :key="i" 
                   class="answer-btn checkbox-btn"
                   :class="{'selected': userAnswers[currentQ]?.map(Number).includes(i)}"
                   @click="toggleMultiple(i)">
                <div class="custom-check me-3">
                  <input type="checkbox" :checked="userAnswers[currentQ]?.map(Number).includes(i)" readonly>
                </div>
                {{ opt }}
              </div>
            </div>
            
            <div v-else class="mt-4">
              <input v-model="userAnswers[currentQ]" class="modern-input form-control-lg text-center" placeholder="Введите ваш ответ здесь...">
            </div>
          </div>

          <!-- Навигация -->
          <div class="d-flex justify-content-between mt-5 pt-4 border-top">
            <button class="btn btn-light fw-bold px-4" :disabled="currentQ === 0" @click="currentQ--">
              <i class="bi bi-arrow-left"></i> Назад
            </button>
            <button v-if="currentQ < activeQuiz.questions.length - 1" class="btn btn-custom-primary fw-bold px-4" @click="currentQ++">
              Далее <i class="bi bi-arrow-right"></i>
            </button>
            <button v-else class="btn btn-success fw-bold px-4 pulse-btn" @click="finishQuiz">
              Завершить
            </button>
          </div>
        </div>
      </div>

      <!-- ЭКРАН 4: РЕЗУЛЬТАТЫ -->
      <div v-else-if="currentView === 'result'" key="result" class="modern-card text-center p-5 mx-auto" style="max-width: 700px;">
        <div class="result-icon mb-3">
          <i class="bi bi-trophy-fill text-warning"></i>
        </div>
        <h2 class="fw-bold mb-4">Тест завершен!</h2>
        
        <div class="score-circle mx-auto mb-4">
          <span class="score-text">{{ testResult.scorePercent }}<small>%</small></span>
        </div>
        
        <div class="row g-3 mb-4 text-start">
          <div class="col-sm-6">
            <div class="stat-box">
              <span class="text-muted small">Набрано баллов</span>
              <h4 class="m-0 fw-bold">{{ testResult.earnedPoints }} <span class="fs-6 fw-normal text-muted">/ {{ testResult.totalPoints }}</span></h4>
            </div>
          </div>
          <div class="col-sm-6">
            <div class="stat-box">
              <span class="text-muted small">Время</span>
              <h5 class="m-0 fw-bold text-truncate">{{ testResult.timeSpent }}</h5>
            </div>
          </div>
        </div>

        <div class="d-flex flex-column flex-sm-row gap-3 justify-content-center mt-4">
          <button class="btn btn-light fw-bold px-4 py-2" @click="showDetails = !showDetails">
            {{ showDetails ? 'Скрыть разбор' : 'Смотреть ошибки' }} 
          </button>
          <button class="btn btn-custom-primary fw-bold px-4 py-2" @click="currentView = 'list'">Вернуться к списку</button>
        </div>

        <!-- Детальный разбор -->
        <transition name="fade">
          <div v-if="showDetails" class="mt-5 text-start border-top pt-4">
            <h5 class="fw-bold mb-4">Детальный разбор:</h5>
            <div v-for="(item, idx) in testResult.details" :key="idx" class="result-detail-card mb-3" :class="item.isCorrect ? 'correct' : (item.isPartial ? 'partial' : 'wrong')">
              <div class="d-flex justify-content-between align-items-start mb-2">
                <span class="fw-semibold">Вопрос {{ idx + 1 }}: {{ item.text }}</span>
                <span class="badge rounded-pill" :class="item.isCorrect ? 'bg-success' : (item.isPartial ? 'bg-warning text-dark' : 'bg-danger')">
                  {{ item.earnedPoints }} / {{ item.points }} б.
                </span>
              </div>
              <div class="result-answers">
                <p class="mb-1 small">Ваш ответ: <strong :class="item.isCorrect ? 'text-success' : (item.isPartial ? 'text-warning' : 'text-danger')">{{ item.userAnsText }}</strong></p>
                <p class="mb-0 small text-muted" v-if="!item.isCorrect">Правильный: <strong>{{ item.correctAnsText }}</strong></p>
              </div>
            </div>
          </div>
        </transition>
      </div>

      <!-- ЭКРАН 5: ИСТОРИЯ -->
      <div v-else-if="currentView === 'history'" key="history" class="modern-card p-4 mx-auto" style="max-width: 800px;">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h2 class="fw-bold m-0">Ваша история</h2>
          <button v-if="history.length > 0" class="btn btn-sm btn-outline-danger" @click="clearHistory">
            Очистить
          </button>
        </div>
        
        <div v-if="history.length === 0" class="empty-state py-4">
          <i class="bi bi-clock-history fs-1 text-muted mb-2"></i>
          <p class="text-muted m-0">История прохождений пуста.</p>
        </div>
        
        <div v-else class="history-list">
          <div v-for="(item, i) in history" :key="i" class="history-item">
            <div class="d-flex justify-content-between align-items-md-center flex-column flex-md-row gap-2">
              <div>
                <h6 class="fw-bold mb-1">{{ item.title }}</h6>
                <div class="text-muted small"><i class="bi bi-calendar3"></i> {{ item.date }}</div>
              </div>
              <div class="d-flex gap-2 align-items-center">
                <span class="modern-badge"><i class="bi bi-hourglass-split"></i> {{ item.duration }}</span>
                <span class="badge bg-primary rounded-pill px-3 py-2 fs-6">{{ item.score }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </transition>
  </div>
</template>

<script setup>
import { ref, onMounted, computed, onUnmounted } from 'vue'

const currentView = ref('list'); 
const quizzes = ref([]); 
const activeQuiz = ref(null);
const currentQ = ref(0); 
const userAnswers = ref({}); 
const timeLeft = ref(300); 
let timer = null;

const history = ref(JSON.parse(localStorage.getItem('quizHistory') || '[]'));
const testResult = ref({ scorePercent: 0, correctCount: 0, totalQuestions: 0, totalPoints: 0, earnedPoints: 0, details: [], timeSpent: '' });
const showDetails = ref(false);

const newQuiz = ref({ title: '', description: '', durationHours: 0, durationMinutes: 5, questions: [{ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' }] })
const fileInput = ref(null);

const resetForm = () => { newQuiz.value = { title: '', description: '', durationHours: 0, durationMinutes: 5, questions: [{ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' }] } }
const addQuestionField = () => newQuiz.value.questions.push({ text: '', type: 'single', difficulty: 'средний', options: [{text:''}], correctIndices: [], correctAnswer: '' })

const getDifficultyClass = (diff) => {
  if(diff === 'лёгкий') return 'bg-success-subtle text-success';
  if(diff === 'сложный') return 'bg-danger-subtle text-danger';
  return 'bg-warning-subtle text-warning-dark';
}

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

const handleFileUpload = (event) => {
  const file = event.target.files[0];
  if (!file) return;

  const reader = new FileReader();
  reader.onload = (e) => {
    try {
      const parsedQuiz = parseTxtToQuiz(e.target.result);
      if (!parsedQuiz.title || parsedQuiz.questions.length === 0) {
        alert('Ошибка импорта: неверный формат файла.');
        return;
      }
      newQuiz.value = parsedQuiz;
      currentView.value = 'add';
      event.target.value = '';
    } catch (err) {
      alert('Ошибка при разборе файла: ' + err.message);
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

    if (line.startsWith('Название:')) quiz.title = line.replace('Название:', '').trim();
    else if (line.startsWith('Описание:')) quiz.description = line.replace('Описание:', '').trim();
    else if (line.startsWith('Часы:')) quiz.durationHours = parseInt(line.replace('Часы:', '').trim()) || 0;
    else if (line.startsWith('Минуты:')) quiz.durationMinutes = parseInt(line.replace('Минуты:', '').trim()) || 0;
    else if (line.startsWith('Вопрос:')) {
      if (currentQuestion) quiz.questions.push(currentQuestion);
      currentQuestion = { text: line.replace('Вопрос:', '').trim(), type: 'single', difficulty: 'средний', options: [], correctIndices: [], correctAnswer: '' };
    } 
    else if (currentQuestion) {
      if (line.startsWith('Тип:')) currentQuestion.type = line.replace('Тип:', '').trim();
      else if (line.startsWith('Сложность:')) currentQuestion.difficulty = line.replace('Сложность:', '').trim();
      else if (line.startsWith('Ответ:')) currentQuestion.correctAnswer = line.replace('Ответ:', '').trim();
      else if (line.startsWith('+') || line.startsWith('-')) {
        const isCorrect = line.startsWith('+');
        currentQuestion.options.push({ text: line.substring(1).trim() });
        if (isCorrect) currentQuestion.correctIndices.push(currentQuestion.options.length - 1);
      }
    }
  }
  if (currentQuestion) quiz.questions.push(currentQuestion);
  return quiz;
};

const startQuiz = (quiz) => { 
  activeQuiz.value = quiz; 
  currentQ.value = 0; 
  userAnswers.value = {}; 
  showDetails.value = false;
  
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
  const detailsList = [];

  activeQuiz.value.questions.forEach((q, index) => {
    const userAns = userAnswers.value[index];
    let isCorrect = false, isPartial = false, userAnsText = '', correctAnsText = '', questionEarnedPoints = 0;
    const pointsWeight = getQuestionPoints(q.difficulty);
    totalPoints += pointsWeight;

    if (q.type === 'single') {
      const userIdx = userAns ? userAns[0] : null;
      isCorrect = userIdx !== null && Number(userIdx) === Number(q.correctIndices[0]);
      userAnsText = userIdx !== null && q.options[Number(userIdx)] ? q.options[Number(userIdx)] : 'Нет ответа';
      correctAnsText = q.options[Number(q.correctIndices[0])] || 'Не указан';
      if (isCorrect) questionEarnedPoints = pointsWeight;
    } 
    else if (q.type === 'multiple') {
      const uAnsArr = userAns || [], cAnsArr = q.correctIndices || [];
      userAnsText = uAnsArr.map(i => q.options[Number(i)]).join(', ') || 'Нет ответа';
      correctAnsText = cAnsArr.map(i => q.options[Number(i)]).join(', ');

      if (cAnsArr.length > 0) {
        const correctSelected = uAnsArr.filter(v => cAnsArr.map(Number).includes(Number(v))).length;
        let share = correctSelected / cAnsArr.length;
        if (uAnsArr.length === q.options.length && q.options.length > cAnsArr.length) share = 0; // Античит
        questionEarnedPoints = Math.round(share * pointsWeight * 100) / 100;
        if (questionEarnedPoints === pointsWeight) isCorrect = true;
        else if (questionEarnedPoints > 0) isPartial = true;
      }
    } 
    else if (q.type === 'text') {
      isCorrect = (userAns || '').toString().trim().toLowerCase() === (q.correctAnswer || '').toString().trim().toLowerCase();
      userAnsText = userAns || 'Нет ответа';
      correctAnsText = q.correctAnswer;
      if (isCorrect) questionEarnedPoints = pointsWeight;
    }

    if (isCorrect) correctCount++;
    earnedPoints += questionEarnedPoints;

    detailsList.push({ text: q.text, userAnsText, correctAnsText, isCorrect, isPartial, points: pointsWeight, earnedPoints: questionEarnedPoints });
  });

  earnedPoints = Math.round(earnedPoints * 100) / 100;
  const scorePercent = totalPoints > 0 ? Math.round((earnedPoints / totalPoints) * 100) : 0;
  const secondsSpent = (activeQuiz.value?.totalTimeAllocated || 300) - timeLeft.value;
  const timeSpentString = `${Math.floor(secondsSpent / 3600)}ч ${Math.floor((secondsSpent % 3600) / 60)}м ${secondsSpent % 60}с`;
  
  testResult.value = { scorePercent, correctCount, totalQuestions: activeQuiz.value.questions.length, totalPoints, earnedPoints, details: detailsList, timeSpent: timeSpentString };
  
  history.value.unshift({
    title: activeQuiz.value?.title || 'Без названия',
    date: new Date().toLocaleString('ru-RU', {day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute:'2-digit'}),
    duration: timeSpentString,
    score: `${scorePercent}%`
  });
  localStorage.setItem('quizHistory', JSON.stringify(history.value));
  currentView.value = 'result'; 
}

const clearHistory = () => {
  if (confirm('Удалить историю?')) { history.value = []; localStorage.removeItem('quizHistory'); }
}

const editQuiz = (quiz) => { 
  newQuiz.value = JSON.parse(JSON.stringify(quiz)); 
  newQuiz.value.questions = newQuiz.value.questions.map(q => ({ ...q, options: (q.options || []).map(text => ({ text })) })); 
  currentView.value = 'add';
}

const deleteQuiz = async (id) => { if(confirm('Удалить тест?')) { await fetch(`http://localhost:5207/api/quizzes/${id}`, { method: 'DELETE' }); fetchQuizzes(); } }

const saveQuiz = async () => { 
  if (!newQuiz.value.title.trim()) return alert('Укажите название теста.');
  const url = newQuiz.value.id ? `http://localhost:5207/api/quizzes/${newQuiz.value.id}` : 'http://localhost:5207/api/quizzes'; 
  try {
    const res = await fetch(url, { 
      method: newQuiz.value.id ? 'PUT' : 'POST', 
      headers: { 'Content-Type': 'application/json' }, 
      body: JSON.stringify({
        ...newQuiz.value, 
        questions: newQuiz.value.questions.map(q => ({ ...q, options: q.type === 'text' ? [] : q.options.map(o => o.text) }))
      }) 
    }); 
    if (!res.ok) throw new Error('Ошибка сервера');
    currentView.value = 'list'; 
    fetchQuizzes();
  } catch (err) { alert('Ошибка сохранения: ' + err.message); }
}

const fetchQuizzes = async () => { try { const res = await fetch('http://localhost:5207/api/quizzes'); if (res.ok) quizzes.value = await res.json(); } catch(e){} }

const progressPercentage = computed(() => {
  if (!activeQuiz.value || activeQuiz.value.questions.length === 0) return 0;
  const answered = activeQuiz.value.questions.filter((q, i) => userAnswers.value[i] !== undefined && userAnswers.value[i] !== null && userAnswers.value[i].length !== 0).length;
  return Math.round((answered / activeQuiz.value.questions.length) * 100);
});

onMounted(fetchQuizzes)
onUnmounted(() => { if(timer) clearInterval(timer) }) // Очистка таймера при закрытии
</script>

<style scoped>
/* СТИЛИ КОМПОНЕНТА */

/* Navbar */
.glass-navbar {
  background: rgba(255, 255, 255, 0.7);
  backdrop-filter: blur(12px);
  -webkit-backdrop-filter: blur(12px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.5);
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.03);
}
.text-primary-custom { color: var(--primary-color) !important; }
.nav-links a {
  text-decoration: none;
  color: #64748b;
  font-weight: 500;
  padding: 0.5rem 1rem;
  border-radius: 8px;
  transition: all 0.2s ease;
}
.nav-links a:hover, .nav-links a.active {
  background: rgba(79, 70, 229, 0.1);
  color: var(--primary-color);
}

/* Cards */
.modern-card {
  background: var(--card-bg);
  border-radius: 20px;
  border: 1px solid rgba(255,255,255, 0.8);
  box-shadow: 0 10px 30px rgba(0,0,0, 0.05);
  transition: transform 0.3s ease, box-shadow 0.3s ease;
}
.modern-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 15px 35px rgba(0,0,0, 0.08);
}
.card-body-custom { padding: 1.5rem; }
.card-footer-custom { padding: 1rem 1.5rem; background: transparent; border-top: 1px solid #f1f5f9; }

/* Buttons & Inputs */
.btn-custom-primary {
  background: var(--primary-color);
  color: white;
  border: none;
  border-radius: 10px;
  transition: all 0.2s ease;
}
.btn-custom-primary:hover { background: var(--primary-hover); transform: scale(1.02); }
.btn-custom-outline {
  background: transparent;
  border: 2px solid var(--primary-color);
  color: var(--primary-color);
  border-radius: 10px;
  font-weight: 600;
}
.btn-custom-outline:hover { background: var(--primary-color); color: white; }
.icon-btn { background: transparent; border: none; font-size: 1.2rem; transition: transform 0.2s; }
.icon-btn:hover { transform: scale(1.2); }
.modern-input {
  width: 100%; padding: 0.75rem 1rem; border: 1px solid #cbd5e1; border-radius: 10px; background: white; transition: border-color 0.2s, box-shadow 0.2s;
}
.modern-input:focus { outline: none; border-color: var(--primary-color); box-shadow: 0 0 0 4px rgba(79, 70, 229, 0.1); }

/* Badges */
.modern-badge {
  background: #f1f5f9; color: #475569; padding: 0.4rem 0.8rem; border-radius: 8px; font-size: 0.85rem; font-weight: 500;
}
.modern-badge.highlight { background: #fffbeb; color: #b45309; }

/* Empty State */
.empty-state { text-align: center; padding: 4rem 2rem; background: white; border-radius: 20px; border: 1px dashed #cbd5e1; }
.empty-icon i { font-size: 4rem; color: #e2e8f0; }

/* Edit View */
.timer-settings { background: #f8fafc; border: 1px solid #e2e8f0; }
.question-edit-card { background: white; border: 1px solid #e2e8f0; border-radius: 16px; padding: 1.5rem; position: relative; }
.question-number { font-weight: 700; color: #94a3b8; text-transform: uppercase; font-size: 0.8rem; letter-spacing: 1px; }

/* Quiz Player */
.quiz-header { background: linear-gradient(135deg, var(--primary-color), #8b5cf6); border-radius: 20px 20px 0 0; }
.timer-badge { background: rgba(0,0,0,0.2); backdrop-filter: blur(5px); padding: 5px 15px; border-radius: 20px; display: inline-block; font-weight: bold; margin-top: 10px; }
.custom-progress { background: #e2e8f0; }
.custom-progress .progress-bar { background: var(--primary-color); transition: width 0.5s cubic-bezier(0.4, 0, 0.2, 1); }
.answer-btn {
  display: flex; align-items: center; width: 100%; text-align: left; padding: 1rem 1.5rem; border: 2px solid #e2e8f0; border-radius: 12px; background: white; font-weight: 500; transition: all 0.2s;
}
.answer-btn:hover { border-color: #a5b4fc; background: #fefeff; }
.answer-btn.selected { border-color: var(--primary-color); background: rgba(79, 70, 229, 0.05); }
.answer-letter { background: #f1f5f9; color: #64748b; width: 30px; height: 30px; border-radius: 8px; display: flex; align-items: center; justify-content: center; font-weight: bold; margin-right: 15px; }
.answer-btn.selected .answer-letter { background: var(--primary-color); color: white; }
.pulse-btn { animation: pulse 2s infinite; }
@keyframes pulse { 0% { box-shadow: 0 0 0 0 rgba(34, 197, 94, 0.4); } 70% { box-shadow: 0 0 0 10px rgba(34, 197, 94, 0); } 100% { box-shadow: 0 0 0 0 rgba(34, 197, 94, 0); } }

/* Results */
.score-circle { width: 150px; height: 150px; border-radius: 50%; background: conic-gradient(var(--primary-color) var(--p), #e2e8f0 0); display: flex; align-items: center; justify-content: center; border: 10px solid white; box-shadow: 0 5px 15px rgba(0,0,0,0.1); }
.score-text { font-size: 3rem; font-weight: 800; color: var(--primary-color); }
.stat-box { background: #f8fafc; padding: 1rem; border-radius: 12px; border: 1px solid #e2e8f0; }
.result-detail-card { padding: 1rem; border-radius: 12px; border-left: 5px solid; background: #f8fafc; }
.result-detail-card.correct { border-left-color: #10b981; }
.result-detail-card.partial { border-left-color: #f59e0b; }
.result-detail-card.wrong { border-left-color: #ef4444; }

/* Colors helpers */
.bg-success-subtle { background-color: #d1fae5; }
.text-success { color: #059669; }
.bg-warning-subtle { background-color: #fef3c7; }
.text-warning-dark { color: #d97706; }
.bg-danger-subtle { background-color: #fee2e2; }
.text-danger { color: #dc2626; }
.line-clamp-2 { display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }

/* History */
.history-item { padding: 1rem 0; border-bottom: 1px solid #e2e8f0; }
.history-item:last-child { border-bottom: none; }
</style>