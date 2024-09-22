function validate() {
    let pass = document.getElementById("password").value;
    let r_pass = document.getElementById("rpassword").value;
    if (pass != r_pass) {
        document.getElementById("message").innerText = "Password does not matched";
        document.querySelector('#register').disabled = true;
    } else {
        document.getElementById("message").innerText = "";
        document.querySelector('#register').disabled = false;
    }
}

function updateAmount() {
    var radios = document.querySelectorAll('input[name="transport"]');

    var checkedRadio = Array.from(radios).find(radio => radio.checked);

    if (checkedRadio) {
        var amount = parseFloat(checkedRadio.getAttribute('data-amount'));

        var totalAmountElement = document.getElementById('total-amount');

        var gst = amount * 0.19;
        var totalAmount = amount + gst;

        totalAmountElement.value = "$" + totalAmount;
    }
}

document.querySelectorAll('input[name="transport"]').forEach(function (radio) {
    radio.addEventListener('change', updateAmount);
});

updateAmount();

document.addEventListener('DOMContentLoaded', function () {
    LoadUpdateForm();
    FeedBack();

    // Activating the navigation
    var currentPath = window.location.pathname;

    var navItems = document.querySelectorAll('.list-group-item');

    navItems.forEach(function (item) {
        var linkPath = item.getAttribute('href');

        if (currentPath === linkPath) {
            item.classList.add('active');
        }
    });

    // Admin updating the User
    var updateButtons = document.querySelectorAll('[data-action="update"]');

    updateButtons.forEach(function (button) {
        button.addEventListener('click', function () {

            document.getElementById('addModalLabel').innerText = "Update User";
            document.getElementById('submitButton').innerText = "Update User";

            var userId = this.getAttribute('data-id');
            var userName = this.getAttribute('data-name');
            var userEmail = this.getAttribute('data-email');
            var userPhone = this.getAttribute('data-phone');
            var userAddress = this.getAttribute('data-address');
            var userType = this.getAttribute('data-type');
            var userPassword = this.getAttribute('data-password');

            document.getElementById('name').value = userName;
            document.getElementById('email').value = userEmail;
            document.getElementById('phone').value = userPhone;
            document.getElementById('address').value = userAddress;
            document.getElementById('password').value = userPassword;
            document.getElementById('password').setAttribute('readonly', 'true');

            var existingHiddenField = form.querySelector('input[name="User_Id"]');
            if (form.querySelector('input[name="User_Id"]')) {
                existingHiddenField.remove();
            }


            var hiddenInput = document.createElement('input');
            hiddenInput.type = 'hidden';
            hiddenInput.name = 'User_Id';
            hiddenInput.value = userId;

            hiddenInput.setAttribute('asp-for', 'User_Id');


            form.appendChild(hiddenInput);


            if (userType === 'Customer') {
                document.querySelector('input[value="Customer"]').checked = true;
            } else {
                document.querySelector('input[value="Freight"]').checked = true;
            }
        });
    });

    // Modal Clear 
    var modal = document.getElementById('addModal');
    if (modal) {
        var form = modal.querySelector('form');
        if (form) {
            modal.addEventListener('hidden.bs.modal', function () {
                document.getElementById('addModalLabel').innerText = "Add User";
                document.getElementById('submitButton').innerText = "Add User";
                form.reset();
                form.setAttribute('action', '/Admin/AddUpdateUser');
            });
        }

    }

    // Admin updating the carriers
    var carrierButton = document.querySelectorAll('[data-action="updateCarrier"]');
    carrierButton.forEach(function (button) {
        button.addEventListener('click', function () {

            var companyId = this.getAttribute('data-id');
            var companyName = this.getAttribute('data-name');
            var companyLocation = this.getAttribute('data-location');
            var companyAir = this.getAttribute('data-air');
            var companyShip = this.getAttribute('data-ship');
            var companyTrain = this.getAttribute('data-train');

            document.getElementById('companyId').value = companyId;
            document.getElementById('name').value = companyName;
            document.getElementById('location').value = companyLocation;
            document.getElementById('air').value = companyAir;
            document.getElementById('ship').value = companyShip;
            document.getElementById('train').value = companyTrain;

        });
    });
 });

// Carrier updating the status 
function LoadUpdateForm() {
    var statusButton = document.querySelectorAll('[data-action="updateStatus"]');
    statusButton.forEach(function (button) {
        button.addEventListener('click', function () {
            var shipid = this.getAttribute('data-shipId');
            var userid = this.getAttribute('data-user');
            var status = this.getAttribute('data-status');

            var field = document.querySelector('input[value="Shipping"]');

            if (status === 'InTransit') {
                document.querySelector('input[value="Shipping"]').checked = true;
            }
            if (status === 'Shipping') {
                document.querySelector('input[value="Delivered"]').checked = true;
            }

            var modal = document.getElementById('updateStatusModal');
            var form = modal.querySelector('form');

            var userInput = document.createElement('input');
            userInput.type = 'hidden';
            userInput.name = 'user';
            userInput.value = userid;

            var shipInput = document.createElement('input');
            shipInput.type = 'hidden';
            shipInput.name = 'ship';
            shipInput.value = shipid;

            var newfield = field.insertAdjacentElement('afterend', userInput);
            newfield.insertAdjacentElement('afterend', shipInput);
            
            if (form) {
                console.log("Form found:", form);
            }
        });
    });
}


// Customer giving feedback 
function FeedBack() {
    var btn = document.querySelectorAll('[data-action="feedback"]');
    btn.forEach(function (button) {
        button.addEventListener('click', function () {
            var shipid = this.getAttribute('data-shipid');
            var customerid = this.getAttribute('data-customerid');

            document.getElementById('customerid').value = customerid;
            document.getElementById('shipid').value = shipid;

            
        });
    });
}


// deleting user by admin
function confirmDelete(form) {
    swal({
        title: "Are you sure?",
        text: "You will not be able undo this action!",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes, delete it!",
        cancelButtonText: "Cancel",
        closeOnConfirm: false,
        closeOnCancel: false
    },
        function (isConfirm) {
            if (isConfirm) {
                form.submit();
            } else {
                swal("Cancelled", "User is safe not deleted :)", "error");
            }
        });
}

// picking up the shipment by the freight carrier
function confirmPickUp(form) {
    swal({
        title: "Are you sure?",
        text: "You are going to pick up the shipment",
        type: "success",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes",
        cancelButtonText: "Cancel",
        closeOnConfirm: false,
        closeOnCancel: false
    },
        function (confirm) {
            if (confirm) {
                form.submit();
            } else {
                swal("Cancelled", "Pickup the shipment ASAP", "error");
            }
        });
}

// admin adding notification 
document.addEventListener("DOMContentLoaded", function () {
        var btn = document.querySelectorAll('[data-action="addNotification"]');
    btn.forEach(function (button) {
        button.addEventListener('click', function () {
            var customer = this.getAttribute('data-customer');
            var carrier = this.getAttribute('data-carrier');

            var customerElement = document.getElementById('customer');
            var carrierElement = document.getElementById('carrier');

            if (customerElement) {
                customerElement.value = customer;
            } else {
                console.error('Customer element not found');
            }

            if (carrierElement) {
                carrierElement.value = carrier;
            } else {
                console.error('Carrier element not found');
            }
        });
    });
});



