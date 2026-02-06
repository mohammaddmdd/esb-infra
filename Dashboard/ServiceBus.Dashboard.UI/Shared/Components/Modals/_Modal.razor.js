export function registerModalHiddenEvent(modalId, dotNetReference) {
    const modalElement = document.getElementById(modalId);

    if (modalElement) {
        modalElement.addEventListener('hidden.bs.modal', () => {
            dotNetReference.invokeMethodAsync('HandleModalHidden');
        });
    }
}