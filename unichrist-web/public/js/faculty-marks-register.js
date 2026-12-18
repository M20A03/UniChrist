(() => {
  const form = document.querySelector('[data-marks-register]');
  if (!form) return;
  const inputs = [...form.querySelectorAll('[data-mark-score]')];
  const save = form.querySelector('[data-marks-save]');
  const enteredNode = form.querySelector('[data-mark-entered]');
  const blankNode = form.querySelector('[data-mark-blank]');
  const dirtyNode = form.querySelector('[data-mark-dirty]');
  const feedback = form.querySelector('[data-marks-feedback]');
  let submitting = false;
  const dirtyInputs = () => inputs.filter(input => input.value.trim() !== (input.dataset.initial ?? ''));
  function update() {
    const entered = inputs.filter(input => input.value.trim() !== '').length;
    const blank = inputs.length - entered;
    const dirty = dirtyInputs().length + (form.dataset.maximumMismatch === 'true' ? 1 : 0);
    if (enteredNode) enteredNode.textContent = String(entered);
    if (blankNode) blankNode.textContent = String(blank);
    if (dirtyNode) dirtyNode.textContent = dirty + (dirty === 1 ? ' unsaved change' : ' unsaved changes');
    if (save) save.disabled = dirty === 0;
    if (feedback && dirty === 0) feedback.textContent = '';
  }
  inputs.forEach(input => { input.addEventListener('input', update); input.addEventListener('change', update); });
  form.addEventListener('submit', event => {
    const invalid = inputs.find(input => input.value.trim() !== '' && !input.checkValidity());
    if (invalid) {
      event.preventDefault();
      invalid.reportValidity();
      if (feedback) feedback.textContent = 'Check the score against the maximum shown for this assessment.';
      return;
    }
    const hasChanges = dirtyInputs().length > 0 || form.dataset.maximumMismatch === 'true';
    if (!hasChanges) {
      event.preventDefault();
      if (feedback) feedback.textContent = 'There are no changes to save.';
      return;
    }
    submitting = true;
    if (save) { save.disabled = true; save.textContent = 'Saving scores…'; }
  });
  window.addEventListener('beforeunload', event => {
    const hasChanges = dirtyInputs().length > 0 || form.dataset.maximumMismatch === 'true';
    if (hasChanges && !submitting) { event.preventDefault(); event.returnValue = ''; }
  });
  update();
})();
