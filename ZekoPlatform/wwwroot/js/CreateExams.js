
document.addEventListener("DOMContentLoaded", function () {

    const container = document.getElementById("questionsContainer");
    const addButton = document.getElementById("addQuestion");
    const emptyMessage = document.getElementById("emptyMessage");
    const examForm = document.getElementById("examForm");

    let questionIndex = container.querySelectorAll(".question-card").length;

    // Update question numbers and indexes
    function updateQuestions() {

        const cards = container.querySelectorAll(".question-card");

        cards.forEach((card, index) => {

            const title = card.querySelector(".question-header h4");

            if (title) {
                title.textContent = `Question ${index + 1}`;
            }

            card.querySelectorAll("[name]").forEach(input => {

                input.name = input.name.replace(
                    /Questions\[\d+\]/g,
                    `Questions[${index}]`
                );

            });

        });

        questionIndex = cards.length;

        emptyMessage.style.display =
            cards.length === 0 ? "block" : "none";
    }


    // Create new question
    addButton.addEventListener("click", function () {

        const index = questionIndex;

        const question = document.createElement("div");

        question.className = "question-card";

        question.innerHTML = `

            <div class="question-header">

                <h4>Question ${index + 1}</h4>

                <button type="button"
                        class="remove-question">
                    Remove
                </button>

            </div>

            <div class="form-group">

                <label>Question Text</label>

                <textarea
                    name="Questions[${index}].QuestionText"
                    class="form-control question-input"
                    placeholder="Write your question here..."
                    rows="3"
                    required></textarea>

            </div>

            <div class="form-group degree-group">

                <label>Question Degree</label>

                <input
                    name="Questions[${index}].Degree"
                    type="number"
                    min="1"
                    value="1"
                    class="form-control degree-input"
                    required />

            </div>

            <div class="choices-title">

                Choices

                <span>Select the correct answer</span>

            </div>

            <div class="choices-container">

                ${[0, 1, 2, 3].map((j) => `

                    <div class="choice-row">

                        <span class="choice-letter">
                            ${String.fromCharCode(65 + j)}
                        </span>

                        <input
                            name="Questions[${index}].Choices[${j}]"
                            class="form-control choice-input"
                            placeholder="Enter choice..."
                            required />

                        <label class="correct-label">

                            <input
                                type="radio"
                                name="Questions[${index}].CorrectChoiceIndex"
                                value="${j}"
                                ${j === 0 ? "checked" : ""}
                                required />

                            <span>Correct</span>

                        </label>

                    </div>

                `).join("")}

            </div>

        `;

        container.appendChild(question);

        updateQuestions();

        question.scrollIntoView({
            behavior: "smooth",
            block: "center"
        });

    });


    // Remove question
    container.addEventListener("click", function (e) {

        if (e.target.classList.contains("remove-question")) {

            const card = e.target.closest(".question-card");

            card.remove();

            updateQuestions();

        }

    });


    // Update indexes before submitting
    examForm.addEventListener("submit", function (e) {

        updateQuestions();

        const cards = container.querySelectorAll(".question-card");

        const numberOfQuestions =
            parseInt(document.getElementById("NumberOfQuestions").value);

        if (cards.length === 0) {

            e.preventDefault();

            alert("Please add at least one question.");

            return;
        }

        if (cards.length !== numberOfQuestions) {

            e.preventDefault();

            alert(
                `You entered ${numberOfQuestions} questions, ` +
                `but added ${cards.length} questions.`
            );

        }

    });


    // Initial state
    updateQuestions();

});

