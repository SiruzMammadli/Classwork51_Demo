// Yalnız DOM davranışı. API sorğuları burada yoxdur.

document.addEventListener("DOMContentLoaded", onPageLoad);

async function onPageLoad() {
  const accessToken = window.localStorage.getItem("token");
  if ((window.location.pathname === "/wwwroot/"
    || window.location.pathname === "/wwwroot/index.html")
    && accessToken) {
    window.location.href = "/wwwroot/app.html";
  } else if (window.location.pathname === "/wwwroot/app.html" && !accessToken) {
    window.location.href = "/wwwroot/";
  }
}

// Submit səhifəni yeniləməsin; sorğunu öz submit listener-inizdə göndərin.
document.addEventListener("submit", async (event) => {
  event.preventDefault();

  const target = event.target;
  if (target.id === "login-form") {
    const formData = Object.fromEntries(new FormData(target));

    const result = await fetch("http://localhost:5000/api/auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(formData),
    });

    if (result.ok) {
      const data = await result.json();
      if (data.token) {
        window.localStorage.setItem("token", data.token);
        window.location.href = "/wwwroot/app.html";
      }
    }
  } else if (target.id === "register-form") {
    const formData = Object.fromEntries(new FormData(target));

    const result = await fetch("http://localhost:5000/api/auth/register", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(formData),
    });
    console.log(result);
  }
});

document.addEventListener("click", ({ target }) => {
  const button = target.closest("button");
  if (!button) return;
  const { showForm, togglePassword, openDialog } = button.dataset;

  if (showForm) {
    document.querySelectorAll(".auth-main form").forEach((form) => {
      form.hidden = form.id !== showForm;
    });
    document.querySelector(`#${showForm} input`).focus();
  }

  if (togglePassword) {
    const input = document.getElementById(togglePassword);
    const visible = input.type === "password";
    input.type = visible ? "text" : "password";
    button.textContent = visible ? "Gizlət" : "Göstər";
    button.setAttribute("aria-pressed", visible);
  }

  if (openDialog) document.getElementById(openDialog).showModal();
  if ("closeDialog" in button.dataset) button.closest("dialog").close();
});

document
  .querySelectorAll("dialog")
  .forEach((dialog) =>
    dialog.addEventListener("close", () =>
      dialog.querySelector("form").reset(),
    ),
  );

// Lokal tarix: toISOString() UTC verir və Bakıda gecə saatlarında dünəni göstərərdi.
// defaultValue: form.reset() sonrası da bugünkü tarix qalsın.
document.querySelectorAll("[data-today]").forEach((input) => {
  const now = new Date();
  input.defaultValue = [now.getFullYear(), now.getMonth() + 1, now.getDate()]
    .map((part) => String(part).padStart(2, "0"))
    .join("-");
});

// 1234.5 -> "1 234.50"
function formatMoney(value) {
  return value
    .toLocaleString("en-US", {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    })
    .replaceAll(",", "\u00a0")
    .replace("-", "−");
}

// td[data-total] dəyərlərindən xana mətnini, cəmləri, qalanı və xərc rənglərini hesablayır.
function updateReport() {
  const table = document.getElementById("report");
  const balance = Array(13).fill(0); // 12 ay + il

  for (const body of table.tBodies) {
    const isExpense = body.dataset.type === "Expense";
    const max = Math.max(
      ...[...body.querySelectorAll("td")].map((td) =>
        Number(td.dataset.total ?? 0),
      ),
      1,
    );

    for (const row of body.rows) {
      const cells = [...row.querySelectorAll("td")];
      const yearCell = cells.pop();
      let yearTotal = 0;

      cells.forEach((td, month) => {
        const total = Number(td.dataset.total ?? 0);
        td.textContent = total ? formatMoney(total) : "–";
        td.style.setProperty("--share", total / max);
        yearTotal += total;
        balance[month] += isExpense ? -total : total;
      });

      yearCell.textContent = formatMoney(yearTotal);
      balance[12] += isExpense ? -yearTotal : yearTotal;
    }
  }

  table.tFoot.querySelectorAll("td").forEach((td, i) => {
    td.textContent = formatMoney(balance[i]);
  });
}

if (document.getElementById("report")) updateReport();

// Çıxış: tokeni sil, index.html-ə keçidi linkin öz href-i edir.
document.getElementById('logout')?.addEventListener('click', () => localStorage.removeItem('token'));