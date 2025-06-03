document.getElementById('loginform').addEventListener('submit',function(event){
    event.preventDefault();
    localStorage.setItem('email',document.getElementById('email').value);
    window.location.href = 'dashboard.html';
});