// Espera a que la página cargue
document.addEventListener("DOMContentLoaded", () => {
    
    // 1. Selecciona los elementos del DOM
    const loginForm = document.getElementById("loginForm");
    const emailInput = document.getElementById("email");
    const passwordInput = document.getElementById("password");
    const serverErrorMessage = document.getElementById("serverErrorMessage");

    // 2. Escucha el evento 'submit'
    loginForm.addEventListener("submit", (event) => {
        
        event.preventDefault();
        event.stopPropagation();
        serverErrorMessage.textContent = "";

        if (!loginForm.checkValidity()) {
            loginForm.classList.add("was-validated");
            return;
        }

        loginForm.classList.Add("was-validated");

        // 4. Prepara los datos (esto ya lo tenías)
        const loginData = {
            email: emailInput.value,
            password: passwordInput.value
        };

        // 5. ¡AQUÍ ESTÁ LA CLAVE!
        // Asegúrate de que la URL es la correcta
        fetch("http://10.16.1.104:5062/api/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(loginData)
        })
        .then(async response => {
            // 6. Procesa la respuesta del servidor C#
            if (response.ok) {
                // C# devolvió 200 OK
                window.location.href = "principal.html";
            } else {
                // C# devolvió 401 Unauthorized
                const errorData = await response.json();
                serverErrorMessage.textContent = errorData.message; // Muestra el error (ej. "Cuenta inactiva")
            }
        })
        .catch(error => {
            console.error("Error de red:", error);
            serverErrorMessage.textContent = "Error al conectar con el servidor. Intenta de nuevo.";
        });
    });
});