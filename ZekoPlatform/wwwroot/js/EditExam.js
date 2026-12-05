
document.addEventListener("DOMContentLoaded", function () {

    const questionsContainer = document.getElementById("questionsContainer");
    const addQuestionButton = document.getElementById("addQuestion");
    const questionTemplate = document.getElementById("questionTemplate");
    const emptyMessage = document.getElementById("emptyMessage");
    const numberOfQuestionsInput = document.getElementById("numberOfQuestions");
    const examForm = document.getElementById("examForm");

    const MAX_QUESTIONS = 100;

    // Update question numbers and input names
    function updateQuestions() {

        const questionCards = questionsContainer.querySelectorAll(".question-card");

        questionCards.forEach((card, index) => {

            const title = card.querySelector(".question-header h4");

            if (title) {
                title.textContent = `Question ${index + 1}`;
            }

            // Update input names and IDs
            card.querySelectorAll("[name], [id]").forEach(element => {

                if (element.hasAttribute("name")) {

                    const oldName = element.getAttribute("name");

                    const newName = oldName.replace(
                        /Questions\[\d+\]/g,
                        `Questions[${index}]`
                    );

                    element.setAttribute("name", newName);
                }

                if (element.hasAttribute("id")) {

                    const oldId = element.getAttribute("id");

                    const newId = oldId.replace(
                        /Questions_\d+__/g,
                        `Questions_${index}__`
                    );

                    element.setAttribute("id", newId);
                }
            });

            // Update radio button group names
            card.querySelectorAll("[data-radio]").forEach(radio => {

                radio.name = `Questions[${index}].CorrectChoiceIndex`;

            });

            // Update choice letters
            card.querySelectorAll(".choice-letter").forEach((letter, choiceIndex) => {

                letter.textContent = "ABCD"[choiceIndex];

            });

        });

        // Update total number of questions
        if (numberOfQuestionsInput) {
            numberOfQuestionsInput.value = questionCards.length;
        }

        // Show or hide empty message
        emptyMessage.style.display =
            questionCards.length === 0 ? "block" : "none";

        // Disable add button at maximum
        addQuestionButton.disabled = questionCards.length >= MAX_QUESTIONS;

        addQuestionButton.style.opacity =
            addQuestionButton.disabled ? "0.5" : "1";

        addQuestionButton.style.cursor =
            addQuestionButton.disabled ? "not-allowed" : "pointer";
    }

    // Add new question
    addQuestionButton.addEventListener("click", function () {

        const currentQuestions =
            questionsContainer.querySelectorAll(".question-card").length;

        if (currentQuestions >= MAX_QUESTIONS) {
            alert("You cannot add more than 100 questions.");
            return;
        }

        const newQuestion = questionTemplate.content.cloneNode(true);

        questionsContainer.appendChild(newQuestion);

        updateQuestions();

        // Focus on new question text
        const allQuestions =
            questionsContainer.querySelectorAll(".question-card");

        const lastQuestion = allQuestions[allQuestions.length - 1];

        const questionInput =
            lastQuestion.querySelector(".question-input");

        if (questionInput) {
            questionInput.focus();
        }

        lastQuestion.scrollIntoView({
            behavior: "smooth",
            block: "center"
        });
    });

    // Remove question using event delegation
    questionsContainer.addEventListener("click", function (event) {

        const removeButton = event.target.closest(".remove-question");

        if (!removeButton) {
            return;
        }

        const questionCard = removeButton.closest(".question-card");

        if (!questionCard) {
            return;
        }

        const confirmed = confirm(
            "Are you sure you want to remove this question?"
        );

        if (!confirmed) {
            return;
        }

        questionCard.remove();

        updateQuestions();
    });

    // Validate exam before submission
    examForm.addEventListener("submit", function (event) {

        const questionCards =
            questionsContainer.querySelectorAll(".question-card");

        if (questionCards.length === 0) {
            event.preventDefault();

            alert("Please add at least one question.");

            return;
        }

        let valid = true;

        questionCards.forEach((card, index) => {

            const questionText =
                card.querySelector(".question-input");

            const degreeInput =
                card.querySelector(".degree-input");

            const choices =
                card.querySelectorAll(".choice-input");

            const correctAnswer =
                card.querySelector(
                    'input[type="radio"][name="Questions[' +
                    index +
                    '].CorrectChoiceIndex"]:checked'
                );

            if (!questionText || !questionText.value.trim()) {
                valid = false;
            }

            if (!degreeInput ||
                !degreeInput.value ||
                Number(degreeInput.value) <= 0) {
                valid = false;
            }

            if (choices.length !== 4) {
                valid = false;
            }

            choices.forEach(choice => {
                if (!choice.value.trim()) {
                    valid = false;
                }
            });

            if (!correctAnswer) {
                valid = false;
            }

        });

        if (!valid) {
            event.preventDefault();

            alert(
                "Please complete all questions, enter four choices, " +
                "and select one correct answer for each question."
            );
        }

    });

    // Initial setup
    updateQuestions();

});
