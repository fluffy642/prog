function checkRegistration() {
    const user = document.getElementById("userName").value;
    let heslo = prompt('Pro ověření napište slovo "cestovani":');
    if (heslo != "cestovani") {
        alert("Špatně zadané slovo!");
        return false;
    }
    let robot = confirm("Potvrďte, že nejste robot");
    if (!robot) {
        alert("Bohužel jste robot.");
        return false;
    }
    alert(`Zaregistrovali jste se jako uživatel "${user}"`);
    return true;
}