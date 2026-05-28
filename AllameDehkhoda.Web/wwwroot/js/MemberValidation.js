//const { event } = require("jquery");

const ssnAdded = document.getElementById('ssn');
const fNameAdded = document.getElementById('firstname');
const lNameAdded = document.getElementById('lastname');
const pNumberAdded = document.getElementById('phonenumber');
const addressAdded = document.getElementById('address');
// ------------
const ssnSearch = document.getElementById('ssnSearchEdit');
const ssnEdit = document.getElementById('ssnResult');
const fNameEdit = document.getElementById('fNameResult');
const lNameEdit = document.getElementById('lNameResult');
const pNumberEdit = document.getElementById('pNumberResult');
const addressEdit = document.getElementById('addressResult');
// ------------
const ssnSearchRemove = document.getElementById('ssnSearchRemove');
//-------------
const ssnSearchShowInfo = document.getElementById('ssnShowInfo');

ssnAdded.addEventListener('keypress', (event) => {
    const numberRegex = /^[0-9۰-۹]+$/;
    if (!numberRegex.test(event.key)) {
        ssnAdded.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
        event.preventDefault();
        ssnAdded.focus();
        ssnAdded.select();
    }
    else if (ssnAdded.value.length > 9) {
        ssnAdded.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
        event.preventDefault();
        ssnAdded.focus();
        ssnAdded.select();
    }
    else {
        ssnAdded.nextElementSibling.innerHTML = "";
    }
})
fNameAdded.addEventListener('keypress', (event) => {
    const persionRegex = /^[ا-ی ]+$/;
    if (!persionRegex.test(event.key)) {
        fNameAdded.nextElementSibling.innerHTML = "لطفا نام را به پارسی وارد کنید";
        event.preventDefault();
        fNameAdded.focus();
        fNameAdded.select();
    }
    else {
        fNameAdded.nextElementSibling.innerHTML = "";
    }
})
lNameAdded.addEventListener('keypress', (event) => {
    const persionRegex = /^[ا-ی ]+$/;
    if (!persionRegex.test(event.key)) {
        lNameAdded.nextElementSibling.innerHTML = "لطفا نام را به پارسی وارد کنید";
        event.preventDefault();
        lNameAdded.focus();
        lNameAdded.select();
    }
    else {
        lNameAdded.nextElementSibling.innerHTML = "";
    }
})
pNumberAdded.addEventListener('keypress', (event) => {
    const numberRegex = /^[0-9۰-۹]+$/;
    if (!numberRegex.test(event.key)) {
        pNumberAdded.nextElementSibling.innerHTML = "لطفا شماره تماس را به رقم وارد کنید";
        event.preventDefault();
        pNumberAdded.focus();
        pNumberAdded.select();
    }
    else if (pNumberAdded.value.length > 11) {
        pNumberAdded.nextElementSibling.innerHTML = "لطفا شماره تماس را به درستی وارد کنید";
        event.preventDefault();
        pNumberAdded.focus();
        pNumberAdded.select();
    }
    else {
        pNumberAdded.nextElementSibling.innerHTML = "";
    }
})
addressAdded.addEventListener('keypress', (event) => {
    const persionRegex = /^[ا-ی 0-9۰-۹/]+$/;
    if (!persionRegex.test(event.key)) {
        addressAdded.nextElementSibling.innerHTML = "لطفا آدرس را به پارسی وارد کنید";
        event.preventDefault();
        addressAdded.focus();
        addressAdded.select();
    }
    else {
        addressAdded.nextElementSibling.innerHTML = "";
    }
})
pNumberAdded.addEventListener('blur', (event) => {
    if (pNumberAdded.value.length != 11) {
        pNumberAdded.nextElementSibling.innerHTML = "لطفا شماره تماس را به درستی وارد کنید";
        event.preventDefault();
        pNumberAdded.focus();
        pNumberAdded.select();
    }
    else {
        pNumberAdded.nextElementSibling.innerHTML = "";
    }
})
// ------------
ssnSearch.addEventListener('keypress', (event) => {
    const numberRegex = /^[0-9۰-۹]+$/;
    if (!numberRegex.test(event.key)) {
        ssnSearch.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
        event.preventDefault();
        ssnSearch.focus();
        ssnSearch.select();
    }
    else if (ssnSearch.value.length > 9) {
        ssnSearch.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
        event.preventDefault();
        ssnSearch.focus();
        ssnSearch.select();
    }
    else {
        ssnSearch.nextElementSibling.innerHTML = "";
    }
})
if (ssnSearch.value.length != 0) {
    ssnEdit.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            ssnEdit.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
            event.preventDefault();
            ssnEdit.focus();
            ssnEdit.select();
        }
        else if (ssnEdit.value.length > 9) {
            ssnEdit.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
            event.preventDefault();
            ssnEdit.focus();
            ssnEdit.select();
        }
        else {
            ssnEdit.nextElementSibling.innerHTML = "";
        }
    })
    fNameEdit.addEventListener('keypress', (event) => {
        const persionRegex = /^[ا-ی ]+$/;
        if (!persionRegex.test(event.key)) {
            fNameEdit.nextElementSibling.innerHTML = "لطفا نام را به پارسی وارد کنید";
            event.preventDefault();
            fNameEdit.focus();
            fNameEdit.select();
        }
        else {
            fNameEdit.nextElementSibling.innerHTML = "";
        }
    })
    lNameEdit.addEventListener('keypress', (event) => {
        const persionRegex = /^[ا-ی ]+$/;
        if (!persionRegex.test(event.key)) {
            lNameEdit.nextElementSibling.innerHTML = "لطفا نام خانوادگی را به پارسی وارد کنید";
            event.preventDefault();
            lNameEdit.focus();
            lNameEdit.select();
        }
        else {
            lNameEdit.nextElementSibling.innerHTML = "";
        }
    })
    pNumberEdit.addEventListener('keypress', (event) => {
        const numberRegex = /^[0-9۰-۹]+$/;
        if (!numberRegex.test(event.key)) {
            pNumberEdit.nextElementSibling.innerHTML = "لطفا شماره تماس را به رقم وارد کنید";
            event.preventDefault();
            pNumberEdit.focus();
            pNumberEdit.select();
        }
        else if (pNumberEdit.value.length > 10) {
            pNumberEdit.nextElementSibling.innerHTML = "لطفا شماره تماس را به درستی وارد کنید";
            event.preventDefault();
            pNumberEdit.focus();
            pNumberEdit.select();
        }
        else {
            pNumberEdit.nextElementSibling.innerHTML = "";
        }
    })
    addressEdit.addEventListener('keypress', (event) => {
        const persionRegex = /^[ا-ی 0-9۰-۹/]+$/;
        if (!persionRegex.test(event.key)) {
            addressEdit.nextElementSibling.innerHTML = "لطفا ادرس را به پارسی وارد کنید";
            event.preventDefault();
            addressEdit.focus();
            addressEdit.select();
        }
        else {
            addressEdit.nextElementSibling.innerHTML = "";
        }
    })
}
//-------------
ssnSearchRemove.addEventListener('keypress', (event) => {
    const numberRegex = /^[0-9۰-۹]+$/;
    if (!numberRegex.test(event.key)) {
        ssnSearchRemove.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
        event.preventDefault();
        ssnSearchRemove.focus();
        ssnSearchRemove.select();
    }
    else if (ssnSearchRemove.value.length > 9) {
        ssnSearchRemove.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
        event.preventDefault();
        ssnSearchRemove.focus();
        ssnSearchRemove.select();
    }
    else {
        ssnSearchRemove.nextElementSibling.innerHTML = "";
    }
})
//-------------
ssnSearchShowInfo.addEventListener('keypress', (event) => {
    const numberRegex = /^[0-9۰-۹]+$/;
    if (!numberRegex.test(event.key)) {
        ssnSearchShowInfo.nextElementSibling.innerHTML = "لطفا کدملی را به رقم وارد کنید";
        event.preventDefault();
        ssnSearchShowInfo.focus();
        ssnSearchShowInfo.select();
    }
    else if (ssnSearchShowInfo.value.length > 9) {
        ssnSearchShowInfo.nextElementSibling.innerHTML = "لطفا کدملی را به درستی وارد کنید";
        event.preventDefault();
        ssnSearchShowInfo.focus();
        ssnSearchShowInfo.select();
    }
    else {
        ssnSearchShowInfo.nextElementSibling.innerHTML = "";
    }
})
