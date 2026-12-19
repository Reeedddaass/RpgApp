window.arena = {
    replayAnimation: function (elementId, className) {
        const element = document.getElementById(elementId);
        if (!element) {
            return;
        }

        element.classList.remove(className);
        void element.offsetWidth;
        element.classList.add(className);
    }
};