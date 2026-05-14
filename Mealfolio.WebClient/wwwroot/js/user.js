
async function getUser() {
    //Hent id'et som brugeren har indtastet
    const id = document.getElementById("søgId").value;
    //send GET forespørgsel til controlleren
    const response = await fetch(`/User/GetUserById?id=${id}`);
    //Hvis controlleren svarer med fejl, vises en alert og stoppes
    if (!response.ok) return alert("Ingen bruger fundet med dette id");
    //Vi pakker svaret ud som json og gemmer det i user
    const user = await response.json();

    //Udfyld inputfelter med brugerens data
    //camelCase fordi ASP.NET Core serialisere dem til camelCase i JSON
    document.getElementById("søgFornavn").value = user.fName;
    document.getElementById("søgEfternavn").value = user.lName;
    document.getElementById("søgMail").value = user.mail;
    document.getElementById("søgTelefon").value = user.phone;
    document.getElementById("søgRolle").value = user.role;

    //Vis felterne
    document.getElementById("søgResultat").style.display = "block";
}

async function createUser() {
    //Samler alle feltværdier fra inputfelterne i et user objekt
    const user = {
        //camelCase fordi ASP.NET Core serialisere dem til camelCase i JSON
        fName: document.getElementById("opdaterFornavn").value,
        lName: document.getElementById("opdaterEfternavn").value,
        mail: document.getElementById("opdaterMail").value,
        phone: document.getElementById("opdaterTelefon").value,
        role: document.getElementById("opdaterRolle").value
    };
    //Sender en POST forespørgsel til controlleren som user som JSON
    const response = await fetch("/User/CreateUser", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(user)
    });
    //Hvis controller svarer med fejl, vises en alert og stoppes
    if (!response.ok) return alert("Noget gik galt - prøv igen");
    alert("Bruger oprettet!");
}

//async function createShoppingList() {
//    const shoppingListDTO = {
//        Owner: {
//            Id: document.getElementById("OpretListeBrugerId").value
//        },
//        Name: document.getElementById("OpretListeNavn").value
//    }
//    const response = await fetch("/ShoppingList")
//}

async function findUserForUpdate() {
    //Henter id'et som brugeren har indtastet
    const id = document.getElementById("opdaterId").value;
    //Sender en GET forespørgsel til controlleren
    const response = await fetch(`/User/GetUserById?id=${id}`);
    //Hvis controlleren svarer med fejl, vises en alert og stoppes
    if (!response.ok) return alert("Ingen bruger fundet med dette id");
    //Svaret pakkes ud som JSON og gemmes i user
    const user = await response.json();

    //Udfyld inputfelter med brugerens data
    //camelCase fordi ASP.NET Core serialisere dem til camelCase i JSON
    document.getElementById("opdaterFornavn").value = user.fName;
    document.getElementById("opdaterEfternavn").value = user.lName;
    document.getElementById("opdaterMail").value = user.mail;
    document.getElementById("opdaterTelefon").value = user.phone;
    document.getElementById("opdaterRolle").value = user.role;

    //Vis felterne
    document.getElementById("opdaterFormular").style.display = "block";
}

async function updateUser() {
    //Feltværdierne samles i et user objekt uden id'et
    const user = {
        //camelCase fordi ASP.NET Core serialisere dem til camelCase i JSON
        id: parseInt(document.getElementById("opdaterId").value),
        fName: document.getElementById("opdaterFornavn").value,
        lName: document.getElementById("opdaterEfternavn").value,
        mail: document.getElementById("opdaterMail").value,
        phone: document.getElementById("opdaterTelefon").value,
        role: document.getElementById("opdaterRolle").value
    };
    //Sender en PUT forespørgsel til controlleren med user som JSON
    const response = await fetch("/User/UpdateUser", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(user)
    });
    //Hvis controlleren svarer med fejl, vises en alert og stoppes
    if (!response.ok) return alert("Noget gik galt - prøv igen!");
    alert("Bruger opdateret");

    //Clear input felter
    document.getElementById("opdaterFormular").style.display = "none";
}

async function findUserForDeletion() {
    //Henter id'et som brugeren har indtastet
    const id = document.getElementById("sletId").value;
    //Sender en GET forespørgsel til controlleren
    const response = await fetch(`/User/GetUserById?id=${id}`);
    //Hvis controlleren svarer med fejl, vises alert og stoppes
    if (!response.ok) return alert("Ingen bruger fundet med dette id");
    //Pakker svaret ud som JSON og gemmer det i user
    const user = await response.json();

    //Udfyld inputfelter med brugerens data
    document.getElementById("sletFornavn").value = user.fName;
    document.getElementById("sletEfternavn").value = user.lName;
    document.getElementById("sletMail").value = user.mail;

    //Vis felterne
    document.getElementById("sletFormular").style.display = "block";
}

async function deleteUser() {
    //Henter id'et fra søgefeltet
    const id = document.getElementById("sletId").value;
    //Sender DELETE forespørgsel til controller
    const response = await fetch(`/User/DeleteUser?id=${id}`, { method: "DELETE" });
    //Hvis controller svarer med fejl, vises en alert og stoppes
    if (!response.ok) return alert("Noget gik galt - prøv igen");
    alert("Bruger slettet");

    //Clear input felter
    document.getElementById("sletFormular").style.display = "none";
}

