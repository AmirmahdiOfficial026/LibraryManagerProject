const isbnSearchAdd = document.getElementById('isbnSeachAddedBorrow');
const ssnSearchAdd = document.getElementById('ssnSeachAddedBorrow');
const borrowIdReturned = document.getElementById('BorrowIdReturned');
const memberSsnReturned = document.getElementById('MemberSSNReturned');

if (isbnSearchAdd != null) {
    isbnSearchAdd.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            isbnSearchAdd.nextElementSibling.innerHTML = "لطفا کدشابک را به رقم وارد کنید";
            event.preventDefault();
            isbnSearchAdd.focus();
            isbnSearchAdd.select();
        }
        else {
            isbnSearchAdd.nextElementSibling.innerHTML = "";
        }
    })
    ssnSearchAdd.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            ssnSearchAdd.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
            event.preventDefault();
            ssnSearchAdd.focus();
            ssnSearchAdd.select();
        }
        else if (ssnSearchAdd.value.length > 9) {
            ssnSearchAdd.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
            event.preventDefault();
            ssnSearchAdd.focus();
            ssnSearchAdd.select();
        }
        else {
            ssnSearchAdd.nextElementSibling.innerHTML = "";
        }
    })
}
if (borrowIdReturned != null) {
    borrowIdReturned.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            borrowIdReturned.nextElementSibling.innerHTML = "لطفا شناسه امانت را به عدد وارد کنید";
            event.preventDefault();
            borrowIdReturned.focus();
            borrowIdReturned.select();
        }
        else {
            borrowIdReturned.nextElementSibling.innerHTML = "";
        }
    })
}
if (memberSsnReturned != null) {
    memberSsnReturned.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            memberSsnReturned.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
            event.preventDefault();
            memberSsnReturned.focus();
            memberSsnReturned.select();
        }
        else if (memberSsnReturned.value.length > 9) {
            memberSsnReturned.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
            event.preventDefault();
            memberSsnReturned.focus();
            memberSsnReturned.select();
        }
        else {
            memberSsnReturned.nextElementSibling.innerHTML = "";
        }
    })
}