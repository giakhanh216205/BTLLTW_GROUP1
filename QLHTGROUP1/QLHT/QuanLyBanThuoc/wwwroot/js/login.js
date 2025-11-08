// ============ THT Beauty – Login interactions ============
document.addEventListener("DOMContentLoaded", function () {
  const form = document.getElementById("login-form");
  const username = document.getElementById("Username") || document.querySelector('input[name="Username"]');
  const password = document.getElementById("Password") || document.querySelector('input[name="Password"]');
  const userErr = document.getElementById("username-error");
  const passErr = document.getElementById("password-error");
  const toggleBtn = document.getElementById("toggle-password");
  const submitBtn = document.getElementById("btn-submit");

  // Toggle password visibility
  if (toggleBtn && password) {
    toggleBtn.addEventListener("click", function (e) {
      e.preventDefault();
      const isPwd = password.type === "password";
      password.type = isPwd ? "text" : "password";
      const icon = this.querySelector("i");
      if (icon) {
        icon.classList.toggle("fa-eye");
        icon.classList.toggle("fa-eye-slash");
      }
      password.focus();
      password.setSelectionRange(password.value.length, password.value.length);
    });
  }

  function setFieldState(input, errorEl, hasError) {
    const field = input?.closest(".form-field");
    if (!field) return;
    field.classList.toggle("has-error", hasError);
    if (errorEl) errorEl.classList.toggle("show", hasError);
  }

  function validateUsername() {
    const ok = !!(username && username.value.trim());
    setFieldState(username, userErr, !ok);
    return ok;
    }

  function validatePassword() {
    const ok = !!(password && password.value.trim());
    setFieldState(password, passErr, !ok);
    return ok;
  }

  username?.addEventListener("blur", validateUsername);
  password?.addEventListener("blur", validatePassword);
  username?.addEventListener("input", () => userErr?.classList.remove("show"));
  password?.addEventListener("input", () => passErr?.classList.remove("show"));

  // Submit
  if (form) {
    form.addEventListener("submit", function (e) {
      const okU = validateUsername();
      const okP = validatePassword();
      if (!(okU && okP)) {
        e.preventDefault();
        form.animate(
          [{ transform: "translateX(0)" }, { transform: "translateX(-6px)" }, { transform: "translateX(6px)" }, { transform: "translateX(0)" }],
          { duration: 200, iterations: 1 }
        );
        return;
      }
      // Loading state
      if (submitBtn) {
        submitBtn.classList.add("loading");
        const icon = submitBtn.querySelector("i");
        if (icon) icon.className = "fas fa-spinner";
      }
    });
  }

  // Remember me
  const remember = document.getElementById("rememberMe");
  if (remember && username) {
    const saved = localStorage.getItem("tht-u");
    if (saved) {
      username.value = saved;
      remember.checked = true;
    }
    remember.addEventListener("change", () => {
      if (remember.checked && username.value.trim()) {
        localStorage.setItem("tht-u", username.value.trim());
      } else {
        localStorage.removeItem("tht-u");
      }
    });
    username.addEventListener("input", () => {
      if (remember.checked) {
        if (username.value.trim()) localStorage.setItem("tht-u", username.value.trim());
        else localStorage.removeItem("tht-u");
      }
    });
  }
});
