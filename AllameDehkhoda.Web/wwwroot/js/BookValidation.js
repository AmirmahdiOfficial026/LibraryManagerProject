const isbn = document.getElementById('isbn');
const isbnSearch = document.getElementById('isbnSearch')
const title = document.getElementById('title');
const authername = document.getElementById('authername');
const count = document.getElementById('count');
const publishyear = document.getElementById('publishyear');
const titleResult = document.getElementById('titleEdit');
const authernameResult = document.getElementById('authernameEdit');
const countResult = document.getElementById('countEdit');
const publishyearResult = document.getElementById('publishyearEdit');
const isbnResult = document.getElementById('isbnEdit');
const isbnDelete = document.getElementById('isbnDelete');
const isbnfound = document.getElementById('isbnSearchBook');

isbn.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        isbn.nextElementSibling.innerHTML = 'لطفا کد شابک را به عدد وارد کنید'
        event.preventDefault();
        isbn.focus()
        isbn.select()
    }
    else {
        isbn.nextElementSibling.innerHTML = ''
    }
})
isbnfound.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        isbnfound.nextElementSibling.innerHTML = 'لطفا کد شابک را به عدد وارد کنید'
        event.preventDefault();
        isbnfound.focus()
        isbnfound.select()
    }
    else {
        isbnfound.nextElementSibling.innerHTML = ''
    }
})
isbnDelete.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        isbnDelete.nextElementSibling.innerHTML = 'لطفا کد شابک را به عدد وارد کنید'
        event.preventDefault();
        isbnDelete.focus()
        isbnDelete.select()
    }
    else {
        isbnDelete.nextElementSibling.innerHTML = ''
    }
})
isbnSearch.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        isbnSearch.nextElementSibling.innerHTML = 'لطفا کد شابک را به عدد وارد کنید'
        console.log("akjsd")
        event.preventDefault();
        isbnSearch.focus()
        isbnSearch.select()
    }
    else {
        isbnSearch.nextElementSibling.innerHTML = ''
    }
})
title.addEventListener('keypress', (event) => {
    let PersionRegex = /[ئ آ ا-ی]/
    if (!PersionRegex.test(event.key)) {
        title.nextElementSibling.innerHTML = 'لطفا نام کتاب را به فارسی وارد کنید'
        event.preventDefault();
        title.focus()
        title.select()
    }
    else {
        title.nextElementSibling.innerHTML = ''
    }
})
authername.addEventListener('keypress', (event) => {
    let PersionRegex = /[ئ آ ا-ی]/
    if (!PersionRegex.test(event.key)) {
        authername.nextElementSibling.innerHTML = 'لطفا نام نویسنده را به فارسی وارد کنید'
        event.preventDefault();
        authername.focus()
        authername.select()
    }
    else {
        authername.nextElementSibling.innerHTML = ''
    }
})
count.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        count.nextElementSibling.innerHTML = 'لطفا تعداد را به عدد وارد کنید'
        event.preventDefault();
        count.focus()
        count.select()
    }
    else {
        count.nextElementSibling.innerHTML = ''
    }
})
publishyear.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        publishyear.nextElementSibling.innerHTML = 'لطفا سال انتشار را به عدد وارد کنید'
        event.preventDefault();
        publishyear.focus()
        publishyear.select()
    }
    else if (publishyear.value.length > 3) {
        publishyear.nextElementSibling.innerHTML = 'لطفا سال انتشار را به درستی وارد کنید'
        event.preventDefault();
        publishyear.focus()
        publishyear.select()
    }
    else {
        publishyear.nextElementSibling.innerHTML = ''
    }
})
isbnResult.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        isbnResult.nextElementSibling.innerHTML = 'لطفا کد شابک را به عدد وارد کنید'
        event.preventDefault();
        isbnResult.focus()
        isbnResult.select()
    }
    else {
        isbnResult.nextElementSibling.innerHTML = ''
    }
})
titleResult.addEventListener('keypress', (event) => {
    let PersionRegex = /[ئ آ ا-ی]/
    if (!PersionRegex.test(event.key)) {
        titleResult.nextElementSibling.innerHTML = 'لطفا نام کتاب را به فارسی وارد کنید'
        event.preventDefault();
        titleResult.focus()
        titleResult.select()
    }
    else {
        titleResult.nextElementSibling.innerHTML = ''
    }
})
authernameResult.addEventListener('keypress', (event) => {
    let PersionRegex = /[ئ آ ا-ی]/
    if (!PersionRegex.test(event.key)) {
        authernameResult.nextElementSibling.innerHTML = 'لطفا نام نویسنده را به فارسی وارد کنید'
        event.preventDefault();
        authernameResult.focus()
        authernameResult.select()
    }
    else {
        authernameResult.nextElementSibling.innerHTML = ''
    }
})
countResult.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        countResult.nextElementSibling.innerHTML = 'لطفا تعداد را به عدد وارد کنید'
        event.preventDefault();
        countResult.focus()
        countResult.select()
    }
    else {
        countResult.nextElementSibling.innerHTML = ''
    }
})
publishyearResult.addEventListener('keypress', (event) => {
    let numberRegex = /\d+/g;
    if (!numberRegex.test(event.key)) {
        publishyearResult.nextElementSibling.innerHTML = 'لطفا سال انتشار را به عدد وارد کنید'
        event.preventDefault();
        publishyearResult.focus()
        publishyearResult.select()
    }
    else if (publishyearResult.value.length > 3) {
        publishyearResult.nextElementSibling.innerHTML = 'لطفا سال انتشار را به درستی وارد کنید'
        event.preventDefault();
        publishyearResult.focus()
        publishyearResult.select()
    }
    else {
        publishyearResult.nextElementSibling.innerHTML = ''
    }
})
