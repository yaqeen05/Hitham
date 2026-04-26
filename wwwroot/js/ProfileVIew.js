

function validateForms(event) {
    var isValid = true;

    // Full name validation
    var fullName = document.getElementById("FullName").value.trim();
    var fullNameError = document.getElementById("errorLName");
    if (!fullName) {
        fullNameError.style.display = "block";
        fullNameError.textContent = "Please Enter Full Name";
        isValid = false;
    } else {
        fullNameError.style.display = "none";
    }

    // Certificate validation
    try {
        var certificate = document.getElementById("SelectCertificate").value;
        var certificateError = document.getElementById("TypeError");
        if (certificate === "-2") {
            certificateError.style.display = "block";
            certificateError.textContent = "Please select a certificate";
            isValid = false;
        } else {
            certificateError.style.display = "none";
        }
    } catch { }

    // Region validation
    var region = document.getElementById("SelectRegion").value;
    var regionError = document.getElementById("RegionError");
    if (region === "-1") {
        regionError.style.display = "block";
        regionError.textContent = "Please select a region";
        isValid = false;
    } else {
        regionError.style.display = "none";
    }

    // DOB validation
    var dobInput = document.querySelector("input[name='Dob']");
    var dobError = document.getElementById("errorDob");

    if (!dobInput.value) {
        dobError.style.display = "block";
        dobError.textContent = "Please enter your Date of Birth";
        isValid = false;
    } else {
        var dob = new Date(dobInput.value);
        var year = dob.getFullYear();

        if (isNaN(dob.getTime()) || year < 1920) {
            dobError.style.display = "block";
            dobError.textContent = "Date of birth should be after January 1st, 1920";
            isValid = false;
        } else {
            var tenYearsAgo = new Date();
            tenYearsAgo.setFullYear(tenYearsAgo.getFullYear() - 10);

            if (dob > tenYearsAgo) {
                dobError.style.display = "block";
                dobError.textContent = "Date of birth should be at least 10 years ago";
                isValid = false;
            } else {
                dobError.style.display = "none";
            }
        }
    }

    // Phone number validation
    var phoneNumber = document.getElementById("PhoneNumber").value.trim();
    var phoneNumberError = document.getElementById("errorPhoneNumber");

    // Regular expression to check phone number starts with '+' and has 7-15 digits
    var phoneRegex = /^\+(\d{7,15})$/;

    if (!phoneNumber || !phoneRegex.test(phoneNumber)) {
        phoneNumberError.style.display = "block";
        phoneNumberError.textContent = "Please enter a valid phone number (starts with + and at least 13  digits length) example:+97259*******";
        isValid = false;
    } else {
        phoneNumberError.style.display = "none";
    }

    // If there is an error in validation, prevent form submission
    if (!isValid) {
        event.preventDefault();
    }
}
function inputcheck(event) {
    var inputElement = event.target;
    var inputId = inputElement.id;

    var inputValue = inputElement.value.trim();

    var errorElement = document.getElementById(inputId + "Error");

    errorElement.textContent = "";

    if (inputId === "CurrentPassword") {
        if (!inputValue) {
            errorElement.textContent = "Current password is required.";
        }


    } else if (inputId === "NewPassword") {
        var minLength = 8;
        // Check if the new password is empty or too short
        if (!inputValue) {
            errorElement.textContent = "New password is required.";


        } else if (inputValue.length < minLength) {
            errorElement.textContent = `New password must be at least ${minLength} characters long.`;


        }
        // Check if the new password contains at least one uppercase letter
        var upperCaseRegex = /[A-Z]/;
        if (!upperCaseRegex.test(inputValue)) {
            errorElement.textContent = "New password must contain at least one uppercase letter.";
        }

    } else if (inputId === "ConFirmPassword") {
        var newPassword = document.getElementById('NewPassword').value.trim();
        if (!inputValue) {
            errorElement.textContent = "Confirm password is required.";


        } else if (inputValue !== newPassword) {
            errorElement.textContent = "New password and confirm password must match.";
        }

    }
}

function onchangeInput() {
    var currentPassword = document.getElementById('CurrentPassword').value.trim();
    var newPassword = document.getElementById('NewPassword').value.trim();
    var confirmPassword = document.getElementById('ConFirmPassword').value.trim();

    var currentPasswordError = document.getElementById('CurrentPasswordError');
    var newPasswordError = document.getElementById('NewPasswordError');
    var confirmPasswordError = document.getElementById('ConFirmPasswordError');

    currentPasswordError.textContent = "";
    newPasswordError.textContent = "";
    confirmPasswordError.textContent = "";

    var isValid = true;

    if (!currentPassword) {
        currentPasswordError.textContent = "Current password is required.";
        isValid = false;
    }
    if (!newPassword) {
        newPasswordError.textContent = "New password is required.";
        isValid = false;
    }
    var minLength = 8;
    if (newPassword.length < minLength) {
        newPasswordError.textContent = `New password must be at least ${minLength} characters long.`;
        isValid = false;
    }
    var upperCaseRegex = /[A-Z]/;
    if (!upperCaseRegex.test(newPassword)) {
        newPasswordError.textContent = "New password must contain at least one uppercase letter.";
        isValid = false;
    }

    if (!confirmPassword) {
        confirmPasswordError.textContent = "Confirm password is required.";
        isValid = false;
    }
    if (newPassword !== confirmPassword) {
        confirmPasswordError.textContent = "New password and confirm password must match.";
        isValid = false;
    }

    return isValid;
}

function ChangePassword(event) {
    event.preventDefault();

    var currentPassword = document.getElementById('CurrentPassword').value.trim();
    var newPassword = document.getElementById('NewPassword').value.trim();
    var confirmPassword = document.getElementById('ConFirmPassword').value.trim();
    var currentPasswordError = document.getElementById('CurrentPasswordError');
    if (onchangeInput()) {
        const xhr = new XMLHttpRequest();
        const formData = new FormData();
        formData.append("CurrentPassword", currentPassword);
        formData.append("NewPassword", newPassword);
        formData.append("ConFirmPassword", confirmPassword);
        var fullUrl = window.location.href;
        const url = `${fullUrl.toLowerCase().includes("admin") ? '/Admin' : ''}/Home/ChangePassword`

        xhr.open("POST", url, true);
        xhr.onload = function () {

            if (xhr.status === 200) {
                //alert("Password changed successfully!");
                Command: toastr.success("Password changed successfully!")
                toastr.options = {
                    "closeButton": true,
                    "debug": true,
                    "newestOnTop": false,
                    "progressBar": true,
                    "positionClass": "toast-top-right",
                    "preventDuplicates": false,
                    "onclick": null,
                    "showDuration": "300",
                    "hideDuration": "1000",
                    "timeOut": "5000",
                    "extendedTimeOut": "1000",
                    "showEasing": "swing",
                    "hideEasing": "linear",
                    "showMethod": "fadeIn",
                    "hideMethod": "fadeOut"
                }
                 location.reload();
            } else {
                
                document.getElementById('ConFirmPassword').value = ""
                document.getElementById('NewPassword').value = "";
                currentPasswordError.textContent = "Current password is incorrect.";
            }
        };
        xhr.send(formData);
    }
}


function previewImage(input) {
    if (input.files && input.files[0]) {
        const reader = new FileReader();
        reader.onload = function (e) {
            document.getElementById('profileImagePreview').src = e.target.result;
        }
        reader.readAsDataURL(input.files[0]);
    }
}


document.addEventListener('DOMContentLoaded', function () {
    const editProfileModal = new bootstrap.Modal(document.getElementById('editProfileModal'));

    document.getElementById('editProfileBtn').addEventListener('click', function () {
        editProfileModal.show();

    });

    document.getElementById('editProfileModal').addEventListener('hidden.bs.modal', function () {
    });
});
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll('.toggle-password').forEach(function (button) {
        button.addEventListener('click', function () {
            const container = button.closest('.form-floating');
            const passwordInput = container.querySelector('.password-input');
            const passwordIcon = button.querySelector('.password-icon');

            if (passwordInput.type === 'password') {
                passwordInput.type = 'text';
                passwordIcon.classList.remove('bi-eye-slash');
                passwordIcon.classList.add('bi-eye');
            } else {
                passwordInput.type = 'password';
                passwordIcon.classList.remove('bi-eye');
                passwordIcon.classList.add('bi-eye-slash');
            }
        });
    });
});
// Function to validate form inputs before submitting
function validateProfileForm() {
    function validateProfileForm() {
        const firstName = document.querySelector('input[name="FName"]').value.trim();
        const lastName = document.querySelector('input[name="LName"]').value.trim();
        //const phoneNumber = document.querySelector('input[name="PhoneNumber"]').value.trim();
        const dobInput = document.querySelector('input[name="Dob"]').value;

        const errorFName = document.getElementById('errorFName');
        const errorLName = document.getElementById('errorLName');
        const errorPhoneNumber = document.getElementById('errorPhoneNumber');
        const errorDob = document.getElementById('errorDob');

        // Hide errors initially
        errorFName.style.display = 'none';
        errorLName.style.display = 'none';
        errorPhoneNumber.style.display = 'none';
        errorDob.style.display = 'none';
        let isValid = true;

        if (!firstName) {
            errorFName.style.display = 'inline';
            isValid = false;
        }

        if (!lastName) {
            errorLName.style.display = 'inline';
            isValid = false;
        }

        // Validate Phone Number
        //const phoneRegex = /^05\d{8}$/;
        //if (phoneNumber && !phoneRegex.test(phoneNumber)) {
        //    errorPhoneNumber.style.display = 'inline';
        //    isValid = false;
        //}

        // Validate Dob


        if (!dobInput) {
            errorDob.textContent = "Date of birth is required.";
            errorDob.style.display = 'inline';
            isValid = false;
        } else {
            const dob = new Date(dobInput);
            const year = dob.getFullYear();

            if (year < 1920) {
                errorDob.textContent = "Date of birth should be after January 1st, 1920.";
                errorDob.style.display = 'inline';
                isValid = false;
            } else {
                const today = new Date();
                const tenYearsAgo = new Date(today.getFullYear() - 10, today.getMonth(), today.getDate());

                if (dob > tenYearsAgo) {
                    errorDob.textContent = "You must be at least 10 years old.";
                    errorDob.style.display = 'inline';
                    isValid = false;
                }
            }
        }

        return isValid;
    }
}
// Attach event listener to the submit button of the form
//document.getElementById('profileForm').addEventListener('submit', function (event) {
//    if (!validateProfileForm()) {
//        event.preventDefault();
//    }
//});

let cropper;

function initCropper() {
    const cropImage = document.getElementById('cropImage');
    if (cropper) cropper.destroy(); // Destroy any previous instances

    cropper = new Cropper(cropImage, {
        aspectRatio: 1,
        viewMode: 1,
        background: false,
        guides: false,
        dragMode: 'move',
        cropBoxResizable: false,
        cropBoxMovable: false,
        autoCropArea: 1,
        ready() {
            // Ensure the crop box is circular
            document.querySelector('.cropper-container .cropper-crop-box').style.borderRadius = '50%';
            document.querySelector('.cropper-container .cropper-view-box').style.borderRadius = '50%';
        }
    });
}

function previewImage(event) {
    const file = event.target.files[0];
    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            document.getElementById('cropImage').src = e.target.result;
            const imageModal = new bootstrap.Modal(document.getElementById('imageModal'));
            imageModal.show();
            setTimeout(initCropper, 500);
        };
        reader.readAsDataURL(file);
        event.target.value = ""
    }
}


function saveCroppedImage(event) {
    event.preventDefault();

    const croppedCanvas = cropper.getCroppedCanvas({ width: 150, height: 150 });
    croppedCanvas.toBlob((blob) => {
        const file = new File([blob], 'profile.jpg', { type: 'image/jpeg' });

        const formData = new FormData();
        formData.append("ImageUrl", file);
        var fullUrl = window.location.href;
        const url = `${fullUrl.toLowerCase().includes("admin") ? '/Admin' : ''}/Home/ChangeImage`
        console.log(url);
        const xhr = new XMLHttpRequest();
        xhr.open("POST", url, true);

        xhr.onload = function () {
            if (xhr.status === 200) {
                location.reload();
            } else {
                alert("An error occurred while uploading the image.");
            }
        };

        xhr.send(formData);
    }, 'image/jpeg');
}

