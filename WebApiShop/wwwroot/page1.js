
const getNewUser = () => {
    const user = {
        UserName: document.querySelector("#userName").value,
        Password: document.querySelector("#password").value,
        FirstName: document.querySelector("#firstName").value,
        LastName: document.querySelector("#lastName").value
    }
    return user
}

const getExistUser = () => {
    const user = {
        UserName: document.querySelector("#e_userName").value,
        Password: document.querySelector("#e_password").value,
        FirstName: "",
        LastName: ""
    };
    return user;
}

async function getResponse() {
    try {
        const response = await fetch("https://localhost:44341/api/Users");
        if (!response.ok) {
            throw new Error(`HTTP error! status:${response.status}`);
        }
        if (!response.ok) {
            throw new Error;
        }
        const data = await response.json();
    }
    catch (e) {
        alert(e);
    }
}




async function postResponse() {
    const newUser = getNewUser()
    if (newUser.UserName == "" || newUser.FirstName == "" ||
        newUser.LastName == "" || newUser.Password == "") {
        alert("הכנס את כל הנתונים");
        return;
    }
    try {
        const response = await fetch("https://localhost:44341/api/Users", {
            method: 'Post',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(newUser)
        });
        if (response.status == 204) {
            alert("משתמש קיים");
            return;
        }
        if (!response.ok) {
            throw new Error(`HTTP error! status:${response.status}`);
        }
        const dataPost = await response.json();
        alert("המשתמש נרשם בהצלחה");  
    }
    catch (e) {
        alert(e);
    }
}


async function loginResponse() {
    const existUser = getExistUser()
    if (existUser.UserName == "" || existUser.Password == "") {
        alert("הכנס את כל הנתונים");
        return;
    }
    try {

        const response = await fetch("https://localhost:44341/api/Users/Login", {
            method: 'Post',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(existUser)
        });
        if (response.status == 404) {
            alert("שם משתמש או סיסמה אינם תקינים");
            return;
        }
        if (!response.ok) {
            throw new Error(`HTTP error! status:${response.status}`);
        }
        const dataPost = await response.json();
        sessionStorage.setItem('user', JSON.stringify(dataPost));
        window.location.href = "NewFolder2\\page2.html";
    }
    catch (e) {
        alert(e);
    }
}