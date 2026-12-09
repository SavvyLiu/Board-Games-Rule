const answerThread = document.querySelector('[data-answer-thread]');

answerThread?.addEventListener('click', async event => {
    const button = event.target.closest('button[data-vote-url]');
    if (!button || button.getAttribute('aria-disabled') === 'true') return;

    const group = button.closest('[data-thread-votes]');
    const controls = group.querySelectorAll('button');
    const count = group.querySelector('[data-vote-count]');
    const errorMessage = group.querySelector('.thread-vote-error');

    controls.forEach(control => control.setAttribute('aria-disabled', 'true'));
    errorMessage.hidden = true;

    try {
        const response = await fetch(button.dataset.voteUrl);
        const result = response.ok ? await response.json() : null;
        if (typeof result?.upvotes !== 'number') throw new Error('Vote count unavailable.');
        count.textContent = result.upvotes;
    } catch {
        errorMessage.hidden = false;
    } finally {
        controls.forEach(control => control.removeAttribute('aria-disabled'));
    }
});
