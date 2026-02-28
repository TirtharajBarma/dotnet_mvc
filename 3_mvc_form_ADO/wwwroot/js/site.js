// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Custom Client-Side Validation
document.addEventListener('DOMContentLoaded', function() {
    
    // Real-time validation for student forms
    const studentForm = document.querySelector('form[action*="Student"]');
    
    if (studentForm) {
        
        // Name validation - real-time
        const nameInput = document.querySelector('input[name="Name"]');
        if (nameInput) {
            nameInput.addEventListener('input', function() {
                validateName(this);
            });
        }
        
        // Email validation - real-time
        const emailInput = document.querySelector('input[name="Email"]');
        if (emailInput) {
            emailInput.addEventListener('input', function() {
                validateEmail(this);
            });
        }
        
        // Age validation - real-time
        const ageInput = document.querySelector('input[name="Age"]');
        if (ageInput) {
            ageInput.addEventListener('input', function() {
                validateAge(this);
            });
        }
        
        // Form submission validation
        studentForm.addEventListener('submit', function(e) {
            let isValid = true;
            
            if (nameInput && !validateName(nameInput)) isValid = false;
            if (emailInput && !validateEmail(emailInput)) isValid = false;
            if (ageInput && !validateAge(ageInput)) isValid = false;
            
            if (!isValid) {
                e.preventDefault();
                showError('Please fix all validation errors before submitting');
            }
        });
    }
});

// Validate Name
function validateName(input) {
    const value = input.value.trim();
    const errorSpan = input.nextElementSibling;
    
    if (value.length === 0) {
        showFieldError(input, errorSpan, 'Name is required');
        return false;
    } else if (value.length < 3) {
        showFieldError(input, errorSpan, 'Name must be at least 3 characters');
        return false;
    } else if (value.length > 100) {
        showFieldError(input, errorSpan, 'Name cannot exceed 100 characters');
        return false;
    } else if (!/^[a-zA-Z\s]+$/.test(value)) {
        showFieldError(input, errorSpan, 'Name should contain only letters');
        return false;
    } else {
        clearFieldError(input, errorSpan);
        return true;
    }
}

// Validate Email
function validateEmail(input) {
    const value = input.value.trim();
    const errorSpan = input.nextElementSibling;
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    
    if (value.length === 0) {
        showFieldError(input, errorSpan, 'Email is required');
        return false;
    } else if (!emailPattern.test(value)) {
        showFieldError(input, errorSpan, 'Please enter a valid email address');
        return false;
    } else {
        clearFieldError(input, errorSpan);
        return true;
    }
}

// Validate Age
function validateAge(input) {
    const value = parseInt(input.value);
    const errorSpan = input.nextElementSibling;
    
    if (isNaN(value) || input.value.trim() === '') {
        showFieldError(input, errorSpan, 'Age is required');
        return false;
    } else if (value < 18) {
        showFieldError(input, errorSpan, 'Age must be at least 18');
        return false;
    } else if (value > 100) {
        showFieldError(input, errorSpan, 'Age cannot exceed 100');
        return false;
    } else {
        clearFieldError(input, errorSpan);
        return true;
    }
}

// Show field error
function showFieldError(input, errorSpan, message) {
    input.classList.add('is-invalid');
    input.classList.remove('is-valid');
    if (errorSpan && errorSpan.classList.contains('text-danger')) {
        errorSpan.textContent = message;
    }
}

// Clear field error
function clearFieldError(input, errorSpan) {
    input.classList.remove('is-invalid');
    input.classList.add('is-valid');
    if (errorSpan && errorSpan.classList.contains('text-danger')) {
        errorSpan.textContent = '';
    }
}

// Show general error message
function showError(message) {
    alert(message);
}
