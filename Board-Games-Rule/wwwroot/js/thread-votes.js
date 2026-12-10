const answerThread = document.querySelector('[data-answer-thread]');

answerThread?.addEventListener('click', async event => {
    const button = event.target.closest('button[data-vote-url]');
    if (!button || button.getAttribute('aria-disabled') === 'true') return;

    const group = button.closest('[data-thread-votes]');
    const controls = group.querySelectorAll('button');
    const count = group.querySelector('[data-vote-count]');
    const errorMessage = group.querySelector('.thread-vote-error');
    const url = button.getAttribute('aria-pressed') === 'true' ? group.dataset.clearVoteUrl : button.dataset.voteUrl;

    controls.forEach(control => control.setAttribute('aria-disabled', 'true'));
    errorMessage.hidden = true;

    try {
        const response = await fetch(url, { method: 'POST' });
        const result = response.ok ? await response.json() : null;
        if (typeof result?.upvotes !== 'number' || ![-1, 0, 1].includes(result.vote)) {
            throw new Error('Vote state unavailable.');
        }
        count.textContent = result.upvotes;
        controls.forEach(control => {
            control.setAttribute('aria-pressed', String(Number(control.dataset.voteChoice) === result.vote));
        });
    } catch {
        errorMessage.hidden = false;
    } finally {
        controls.forEach(control => control.removeAttribute('aria-disabled'));
    }
});
