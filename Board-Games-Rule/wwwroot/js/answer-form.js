const answerForm = document.querySelector('[data-answer-form]');

if (answerForm) {
    const pageField = answerForm.querySelector('[data-rulebook-page-field]');
    const pageInput = pageField?.querySelector('input[name="rulebookPage"]');

    const syncRulebookField = () => {
        const selected = answerForm.querySelector('input[name="answerType"]:checked')?.value;
        const showPage = selected === 'official';
        if (pageField) pageField.hidden = !showPage;
        if (pageInput) pageInput.disabled = !showPage;
    };

    answerForm.addEventListener('change', event => {
        if (event.target.matches('input[name="answerType"]')) {
            syncRulebookField();
        }
    });

    syncRulebookField();
}
