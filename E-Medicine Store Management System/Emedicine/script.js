// REGISTER

async function registerUser() {

    const user = {

        firstName: document.getElementById("fname").value,
        lastName: document.getElementById("lname").value,
        email: document.getElementById("email").value,
        password: document.getElementById("password").value
    };

    const response = await fetch(
        "https://localhost:7060/api/Users/registration",
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(user)
        });

    const data = await response.json();

    alert(data.statusMessage);
}



// LOGIN

async function loginUser() {

    const user = {

        email: document.getElementById("loginEmail").value,
        password: document.getElementById("loginPassword").value
    };

    const response = await fetch(
        "https://localhost:7060/api/Users/login",
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(user)
        });

    const data = await response.json();

    alert(data.statusMessage);
}