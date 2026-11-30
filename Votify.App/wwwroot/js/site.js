// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
window.initDragDrop = (dotNetRef, containerId) => {
    const container = document.getElementById(containerId);
    if (!container) return;
    if (container._dragInitialized) {
        container._dragInitialized = false;
    }
    container._dragInitialized = true;

    let dragSrcIndex = -1;

    container.addEventListener('dragstart', e => {
        const item = e.target.closest('[data-drag-index]');
        if (!item) return;
        dragSrcIndex = parseInt(item.dataset.dragIndex);
        e.dataTransfer.effectAllowed = 'move';
    });

    container.addEventListener('dragover', e => {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        const item = e.target.closest('[data-drag-index]');
        container.querySelectorAll('[data-drag-index]').forEach(i => i.classList.remove('drag-over'));
        if (item) item.classList.add('drag-over');
    });

    container.addEventListener('dragleave', e => {
        const item = e.target.closest('[data-drag-index]');
        if (item) item.classList.remove('drag-over');
    });

    container.addEventListener('drop', e => {
        e.preventDefault();
        const item = e.target.closest('[data-drag-index]');
        container.querySelectorAll('[data-drag-index]').forEach(i => i.classList.remove('drag-over'));
        if (!item) return;
        const targetIndex = parseInt(item.dataset.dragIndex);
        if (dragSrcIndex !== -1 && dragSrcIndex !== targetIndex) {
            dotNetRef.invokeMethodAsync('MoverItem', dragSrcIndex, targetIndex);
        }
        dragSrcIndex = -1;
    });

    container.addEventListener('dragend', () => {
        container.querySelectorAll('[data-drag-index]').forEach(i => i.classList.remove('drag-over'));
        dragSrcIndex = -1;
    });
};