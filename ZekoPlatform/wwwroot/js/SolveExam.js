
document.addEventListener("DOMContentLoaded", function () {

    const questions = Array.from(
        document.querySelectorAll(".question-card")
    );

    const examForm = document.getElementById("examForm");

    const timerElement = document.getElementById("timer");

    const previousBtn = document.getElementById("previousBtn");

    const nextBtn = document.getElementById("nextBtn");

    const submitBtn = document.getElementById("submitBtn");

    const currentQuestionElement =
        document.getElementById("currentQuestion");

    const progressFill =
        document.getElementById("progressFill");

    const motivationText =
        document.getElementById("motivationText");


    // Result page: no timer or navigation is needed.
    if (!timerElement) {
        return;
    }

    if (!examForm || questions.length === 0) {
        console.error("Exam elements are missing.");
        return;
    }


    // =================================
    // QUESTION NAVIGATION
    // =================================

    let currentIndex = 0;

    function showQuestion(index) {

        if (index < 0 || index >= questions.length) {
            return;
        }

        currentIndex = index;

        questions.forEach(function (question, i) {

            question.style.display =
                i === currentIndex ? "block" : "none";

        });

        currentQuestionElement.textContent =
            currentIndex + 1;

        const progress =
            ((currentIndex + 1) / questions.length) * 100;

        progressFill.style.width = progress + "%";

        previousBtn.disabled = currentIndex === 0;

        if (currentIndex === questions.length - 1) {

            nextBtn.style.display = "none";

            submitBtn.style.display = "block";

        } else {

            nextBtn.style.display = "block";

            submitBtn.style.display = "none";

        }

        updateMotivation();

    }


    previousBtn.addEventListener("click", function () {

        showQuestion(currentIndex - 1);

    });


    nextBtn.addEventListener("click", function () {

        showQuestion(currentIndex + 1);

    });


    // =================================
    // MOTIVATION MESSAGES
    // =================================

    function updateMotivation() {

        const messages = [

            "شد حيلك يا بطل! 💪",

            "ركز في السؤال كويس! 🎯",

            "أنت تقدر تعملها! ⭐",

            "استمر، أنت ممتاز! 🔥",

            "فاضل القليل، كمل! 🚀"

        ];

        motivationText.textContent =
            messages[currentIndex % messages.length];

    }


    // =================================
    // TIMER
    // =================================

    let remainingSeconds = Number(
        timerElement.dataset.remainingSeconds
    );

    if (!Number.isFinite(remainingSeconds)) {
        remainingSeconds = 0;
    }

    remainingSeconds = Math.max(
        0,
        Math.floor(remainingSeconds)
    );

    let timerInterval = null;

    let isSubmitting = false;


    function submitExamAutomatically() {

        if (isSubmitting) {
            return;
        }

        isSubmitting = true;

        clearInterval(timerInterval);

        submitBtn.disabled = true;

        submitBtn.textContent = "Submitting...";

        examForm.requestSubmit();

    }


    function updateTimer() {

        const minutes = Math.floor(
            remainingSeconds / 60
        );

        const seconds = remainingSeconds % 60;


        timerElement.textContent =
            String(minutes).padStart(2, "0") +
            ":" +
            String(seconds).padStart(2, "0");


        if (remainingSeconds <= 300) {

            timerElement.classList.add("danger");

        }


        if (remainingSeconds <= 0) {

            timerElement.textContent = "00:00";

            submitExamAutomatically();

            return;

        }

        remainingSeconds--;

    }


    updateTimer();


    if (remainingSeconds > 0) {

        timerInterval = setInterval(updateTimer, 1000);

    }


    // =================================
    // MANUAL SUBMISSION
    // =================================

    examForm.addEventListener("submit", function (event) {

        if (isSubmitting) {
            return;
        }

        isSubmitting = true;

        clearInterval(timerInterval);

        submitBtn.disabled = true;

        submitBtn.textContent = "Submitting...";

    });


    // =================================
    // INITIALIZE
    // =================================

    showQuestion(0);

});
