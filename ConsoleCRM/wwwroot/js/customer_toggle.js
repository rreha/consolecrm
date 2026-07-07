document.addEventListener('DOMContentLoaded', function () {
    const newFields = document.getElementById('new-customer-fields');
    const existingFields = document.getElementById('existing-customer-fields');
    const toggles = document.querySelectorAll('.customer-toggle');

    function updateUI() {
        const checkedToggle = document.querySelector('input[name="Input.IsExistingCustomer"]:checked');
        
        if (!checkedToggle) return; 

        const isExisting = checkedToggle.value === 'true';
        
        if (isExisting) {
            newFields.style.display = 'none';
            existingFields.style.display = 'block';
        } else {
            newFields.style.display = 'flex';
            existingFields.style.display = 'none';
        }
    }

    toggles.forEach(toggle => {
        toggle.addEventListener('change', updateUI);
    });

    updateUI();
});