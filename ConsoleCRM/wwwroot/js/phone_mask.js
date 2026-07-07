document.addEventListener('DOMContentLoaded', () => {
    const phoneInput = document.getElementById('Input_PhoneNumber');
    const lib = window.libphonenumber;

    if (!phoneInput || !lib) return;

    let currentFormat = (phoneInput.dataset.format || 'US').toUpperCase();
    if (currentFormat === 'INT') return;

    let prefix = '';
    try {
        prefix = `+${lib.getCountryCallingCode(currentFormat)} `;
    } catch {
        currentFormat = 'US';
        prefix = '+1 ';
    }

    const cleanPrefix = prefix.trim();

    if (!phoneInput.value) {
        phoneInput.value = prefix;
    }

    phoneInput.addEventListener('keydown', (e) => {
        if (e.key === 'Backspace') {
            const { selectionStart, selectionEnd } = phoneInput;
            
            if (selectionStart <= prefix.length && selectionEnd <= prefix.length) {
                e.preventDefault();
            }
        }
    });

    phoneInput.addEventListener('input', (e) => {
        const rawInput = e.target.value;

        if (!rawInput.startsWith(cleanPrefix)) {
            e.target.value = prefix;
            return;
        }

        const rawLocalPart = rawInput.substring(cleanPrefix.length);
        const localDigits = rawLocalPart.replace(/\D/g, ''); 

        let validLocalDigits = '';
        let currentTestNumber = cleanPrefix;
        
        let wasValid = lib.isValidPhoneNumber(currentTestNumber); 

        for (const digit of localDigits) {
            const nextTestNumber = currentTestNumber + digit;
            const isCurrentlyValid = lib.isValidPhoneNumber(nextTestNumber);

            if (wasValid && !isCurrentlyValid) break;

            validLocalDigits += digit;
            currentTestNumber = nextTestNumber;
            wasValid = isCurrentlyValid;
        }

        if (validLocalDigits.length > 15) {
            validLocalDigits = validLocalDigits.slice(0, 15);
        }

        let finalValue = prefix;

        if (validLocalDigits) {
            const formatter = new lib.AsYouType(currentFormat);
            finalValue = formatter.input(cleanPrefix + validLocalDigits);
            
            if (!finalValue.startsWith(prefix)) {
                finalValue = finalValue.replace(cleanPrefix, prefix);
            }
        }
        
        e.target.value = finalValue;
    });
});