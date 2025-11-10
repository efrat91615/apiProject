const text = document.querySelector(".text")
let oldUser = JSON.parse(sessionStorage.getItem("user"))
text.textContent = `שלום ${oldUser.firstName}`

function updatedUserOpen() {
    const down = document.querySelector(".down");
    down.style.display = "block";
}

const getDataRfomForm = () => {
    const updatedUser = {
        UserName: document.querySelector("#userName").value,
        Password: document.querySelector("#password").value,
        FirstName: document.querySelector("#firstName").value,
        LastName: document.querySelector("#lastName").value,
        UserId: oldUser.userId
    }
    return updatedUser
}

async function putResponse() {
    const updatedUser = getDataRfomForm();
    if (updatedUser.UserName == "" || updatedUser.Password == "" ||
        updatedUser.FirstName == "" || updatedUser.LastName == "") {
        alert("הכנס את כל הנתונים");
        return;
    }
    try {
        const response = await fetch(`https://localhost:44341/api/Users/${oldUser.userId}`, {
            method: 'Put',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(updatedUser)
        });
        if (!response.ok) {
            throw new Error(`HTTP error! status:${responsePost.status}`);
        }
        sessionStorage.setItem('user', JSON.stringify(updatedUser));
        alert("הפרטים עודכנו בהצלחה");
        
    }
    catch (e) {
        alert(e);
    }
}