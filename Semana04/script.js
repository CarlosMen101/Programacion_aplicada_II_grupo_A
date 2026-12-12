
/*
este es
un bloque de comentario

let nombre = "Carlos";
let apellido = "Méndez";
let edad = 19;
let mascota = true;
console.log(typeof nombre);
console.log(typeof apellido);
console.log(typeof edad);
console.log(typeof mascota);

*/
let curso = "Programcion aplicada II";
let anio = 2026;
let periodo = "2026-2";
const universidad = "UNC";

console.log(curso);
console.log(anio);
console.log(periodo);
console.log(universidad);

periodo = "2027-1";
console.log(periodo);
console.log(typeof anio);
console.log(typeof periodo);


let numero1 =10;
let numero2 = 20;
let suma = numero1+numero2;
console.log(suma);
console.log(numero1+periodo)


/*
let nombre = prompt("ingrese su nombre");
console.log(nombre);

let edad = prompt("ingrese su edad");
console.log(edad);
let edad2 = parseInt(edad,10);
alert("hola "+nombre +" tu edad en 5 años sera "+ (edad2+5))
*/

/* funcion para saludar
function saludar(nombre, apellido,serie){
    alert("hola "+ nombre + apellido+ "tu serie favoria es "+ serie);
}

let nombre = prompt("ingrese su nombre");
console.log(nombre);

let apellido = prompt("ingrese su apeliido ");
console.log(apellido);

let serie = prompt("ingrese su serie favorita");
console.log(serie);

saludar(nombre,apellido,serie);
*/

/* funcion para ver el largo de una palabra 
function verLargo(palabra) {
    alert("La palabra " + palabra + " tiene " + palabra.length + " letras.");
}

let palabra = prompt("Ingrese una palabra");
console.log(palabra);

verLargo(palabra);
*/

let numero3 = 5 ;
function sumarEdad(edad){
    let nuevaEdad = edad+numero3;
    console.log("Nueva edad "+ nuevaEdad+ " años");
}
sumarEdad(30);
console.log(numero3);

let nombre = "Jeiner";
function saludar(parametro){
    let nombre =prompt("Ingrese su nombre");
        console.log("hola "+nombre);
    
}

saludar(nombre)
console.log(nombre)


// Variables globales
const igv = 0.18;
let montoTotal = 0;

function calcularVenta(monto) {
    montoTotal =monto+ (monto * igv);
    alert("El IGV es " + igv + " y el monto total es " + montoTotal);
}

let monto = parseFloat(prompt("Ingrese el monto"));
console.log(monto);
console.log(montoTotal);
calcularVenta(monto);
console.log(montoTotal);


//esto es un comentario