let titulo = document.querySelector("h1");

console.log(titulo);
console.log(parrafo);
console.log(titulo.textContent);

function saludar(){
    alert("hola unc");
}

let botonSaludar = document.getElementById("btnSaludar");
console.log(botonSaludar);
//botonSaludar.addEventListener("click",saludar);
botonSaludar.onclick=()=>{
    alert("Hola sistemas")
};