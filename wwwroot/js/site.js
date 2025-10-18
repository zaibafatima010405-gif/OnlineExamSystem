// Online Exam System JavaScript Utility Functions

const ExamSystem = {
    // Show loading spinner on a button or element
    showLoading: function (element) {
        if (element) {
            element.innerHTML = '<span class="spinner"></span>Loading...';
            element.disabled = true;
        }
    },

    // Hide loading spinner and restore original button text
    hideLoading: function (element, originalText) {
        if (element) {
            element.innerHTML = originalText || element.textContent;
            element.disabled = false;
        }
    },

    // Format seconds as MM:SS string for timer displays
    formatTime: function (totalSeconds) {
        const minutes = Math.floor(totalSeconds / 60);
        const seconds = totalSeconds % 60;
        return minutes.toString().padStart(2, '0') + ':' + seconds.toString().padStart(2, '0');
    },

    // Show confirm dialog with message, calls callback if ok
    confirm: function (message, callback) {
        if (confirm(message)) {
            if (typeof callback === 'function') {
                callback();
            }
            return true;
        }
        return false;
    },

    // Auto-save form data periodically (stub for enhancement)
    autoSave: function (formId, interval = 30000) {
        const form = document.getElementById(formId);
        if (!form) return;

        setInterval(() => {
            const formData = new FormData(form);
            // In real app, send data to server or local storage
            console.log('Auto-saving form data...', Object.fromEntries(formData));
        }, interval);
    },

    // Prevent accidental navigation away from page during exam
    preventNavigation: function () {
        window.addEventListener('beforeunload', function (e) {
            const message = 'Are you sure you want to leave? Your exam progress might be lost.';
            e.preventDefault();
            e.returnValue = message;
            return message;
        });
    },

    // Remove the navigation prevention event listener
    removeNavigationPrevention: function () {
        window.removeEventListener('beforeunload', this.preventNavigation);
    }
};

// Initialize functionalities on DOM ready
document.addEventListener('DOMContentLoaded', function () {

    // Confirm dialogs on buttons with [data-confirm] attribute
    document.querySelectorAll('[data-confirm]').forEach(button => {
        button.addEventListener('click', function (e) {
            const message = this.getAttribute('data-confirm');
            if (!ExamSystem.confirm(message)) {
                e.preventDefault();
                return false;
            }
        });
    });

    // Show loading spinner on form submission buttons
    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', function (e) {
            const submitButton = this.querySelector('button[type="submit"], input[type="submit"]');
            if (submitButton) {
                setTimeout(() => {
                    ExamSystem.showLoading(submitButton);
                }, 100);
            }
        });
    });

    // Autofocus first input fields for accessibility
    const firstInput = document.querySelector('input[type="text"], input[type="email"], input[type="password"], textarea');
    if (firstInput) {
        firstInput.focus();
    }

    // Smooth scroll for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth'
                });
            }
        });
    });

    // Simple tooltip enhancement: preserve original title on hover
    document.querySelectorAll('[title]').forEach(element => {
        element.addEventListener('mouseenter', function () {
            this.setAttribute('data-original-title', this.getAttribute('title'));
            this.removeAttribute('title');
        });

        element.addEventListener('mouseleave', function () {
            const originalTitle = this.getAttribute('data-original-title');
            if (originalTitle) {
                this.setAttribute('title', originalTitle);
                this.removeAttribute('data-original-title');
            }
        });
    });
});

// Simple Exam Timer utility
const ExamTimer = {
    timer: null,
    totalSeconds: 0,

    start: function (seconds, displayElement, onExpired) {
        this.totalSeconds = seconds;
        this.timer = setInterval(() => {
            if (displayElement) {
                displayElement.textContent = ExamSystem.formatTime(this.totalSeconds);
            }

            if (this.totalSeconds <= 0) {
                this.stop();
                if (typeof onExpired === 'function') {
                    onExpired();
                }
            } else {
                this.totalSeconds--;
            }
        }, 1000);
    },

    stop: function () {
        if (this.timer) {
            clearInterval(this.timer);
            this.timer = null;
        }
    },

    getTimeRemaining: function () {
        return this.totalSeconds;
    }
};

// Export for global access
window.ExamSystem = ExamSystem;
window.ExamTimer = ExamTimer;