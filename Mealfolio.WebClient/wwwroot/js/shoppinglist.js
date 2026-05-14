
/*
getElementById finder popup elementet i Document Object Model-træet (DOM) ved hjælp af dets id 'createPopup'
og returnerer det som et JavaScript-objekt. Derefter ændrer det elementets display-stil til 'flex', 
hvilket gør det synligt som en pop-up, og tilføjer klassen 'show' til elementets classList 
for at vise pop-up'en på en bestemt måde.
*/
function openCreateListPopUp() {
    const popup = document.getElementById('createPopup');
    popup.style.display = 'flex';
    popup.classList.add('show');
}

/*
Samme princip som open, bare omvendt: display sættes til 'none' 
for at skjule pop-up'en og klassen 'show' fjernes fra elementets classList.
*/
function closeCreateListPopUp() {
    const popup = document.getElementById('createPopup');
    popup.style.display = 'none';
    popup.classList.remove('show');
}


// Works the exact same as the ones above, only difference is the first line of openInvitePopUp
// We need this to get the list id for the list we want to invite people to
function openInvitePopUp(listId) {
    document.getElementById("inviteListId").value = listId;
    const popup = document.getElementById("invitePopup");
    popup.style.display = "flex";
    popup.classList.add("show");
}

function closeInvitePopUp() {
    const popup = document.getElementById("invitePopup");
    popup.style.display = "none";
    popup.classList.remove("show");
}

// Opens and closes popup for notifications
function openNotificationsPopUp() {
    const popup = document.getElementById('notificationsPopup');
    popup.style.display = 'flex';
    popup.classList.add('show');
}

function closeNotificationsPopUp() {
    const popup = document.getElementById('notificationsPopup');
    popup.style.display = 'none';
    popup.classList.remove('show');
}

/*
header er elementet, der er blevet klikket på, og body er det næste element i DOM-træet, som er søskende til header.
nextElementSibling finder det næste element i DOM (som er card-body div'en med orderlines)
querySelector('.arrow') finder det første element inden for header, der har klassen 'arrow' (pil-ikonet).
Tjekker om card-body er skjult eller synlig og roterer pilen ud fra tilstand
*/
function toggleList(header) {
    const body = header.nextElementSibling;
    const arrow = header.querySelector('.arrow');
    if (body.style.display === 'none') {
        body.style.display = 'block';
        arrow.style.transform = 'rotate(180deg)';
    } else {
        body.style.display = 'none';
        arrow.style.transform = 'rotate(0deg)';
    }
}