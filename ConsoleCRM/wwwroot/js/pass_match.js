document.addEventListener('DOMContentLoaded', function () {
    const passwordInput = document.getElementById('UserInput_Password');
    const confirmInput = document.getElementById('UserInput_ConfirmPassword');
    const messageBox = document.getElementById('password-match-message');
    const submitBtn = document.getElementById('createUserBtn');

    if (passwordInput && confirmInput) {
        
        function validatePasswords() {
            const pass = passwordInput.value;
            const conf = confirmInput.value;

            if (conf.length === 0) {
                messageBox.style.display = 'none';
                
                submitBtn.disabled = false;
                submitBtn.classList.remove('o-50', 'cursor-not-allowed');
                return;
            }

            messageBox.style.display = 'block';

            if (pass === conf) {
                messageBox.textContent = 'Passwords match';
                messageBox.className = 'green f7 db mt2 b';
                
                submitBtn.disabled = false;
                submitBtn.classList.remove('o-50', 'cursor-not-allowed');
            } else {
                messageBox.textContent = 'Passwords do not match';
                messageBox.className = 'dark-red f7 db mt2 b';
                
                submitBtn.disabled = true;
                submitBtn.classList.add('o-50', 'cursor-not-allowed');
            }
        }

        passwordInput.addEventListener('input', validatePasswords);
        confirmInput.addEventListener('input', validatePasswords);
    }
});