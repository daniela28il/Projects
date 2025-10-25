var t;
function f(){
    console.log("aici");
    g();
    //t=setInterval(g, 1000);
    document.getElementById("adresaURL").innerHTML ="Adresa curenta a acestui proiect este: " +  window.location.href;
    document.getElementById("locatiaCurenta").innerHTML = "Locatia curenta este: " + window.location.pathname;
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(browser);
      } else { 
        document.getElementById("demo").innerHTML =
        "Geolocation is not supported by this browser.";
      }
}

function g(){
    let elem = document.getElementById("timpCurent");
    elem.innerHTML = "Timpul curent este:  " + (new Date()); 
}

function browser(pos)
{
    document.getElementById("location").innerHTML = "Locatia acestui laptop este: <br> Latitudine: " +pos.coords.latitude
                                                    + "<br>"
                                                    + "Longitudine: " + pos.coords.longitude;
}

function draw(element) {
    var canvas = document.getElementById('Canvas');
    var context = canvas.getContext('2d');
    
    var rect = {
      x: -1,
      y: -1,
      width: 0,
      height: 0
    };

    canvas.addEventListener('mousedown', function(event) {
        var conturColor = document.getElementById('contur').value;
        var umplereColor = document.getElementById('umplere').value;
            context.clearRect(0, 0, canvas.width, canvas.height);
            if (rect.x === -1 && rect.y === -1) {
            rect.x = event.offsetX;
            rect.y = event.offsetY;
            }
        
            else {
                rect.width = event.offsetX - rect.x;
                rect.height = event.offsetY - rect.y;
        
                context.beginPath();
                context.fillStyle = umplereColor;
                context.rect(rect.x, rect.y, rect.width, rect.height);
                context.fill();
                context.lineWidth = 5;
                context.strokeStyle = conturColor;
                context.stroke();
        
                rect.x = -1;
                rect.y = -1;
                rect.width = 0;
                rect.height = 0;
        }
    });
  }
  
  function add() {
    var table = document.getElementById("table");
    var idx = document.getElementById("idx").value;
    var culoare = document.getElementById("culoare").value;
    var isAddRow = document.activeElement.id == "addLinie";
    if (isAddRow) {
      var row = table.insertRow(idx);
      for (var i = 0; i < table.rows[0].cells.length; i++) {
        var cell = row.insertCell(i);
        cell.style.backgroundColor = culoare;
      }
    } else {
      var headerRow = table.rows[0];
      var headerCell = headerRow.insertCell(idx);
      headerCell.style.backgroundColor = culoare;
      for (var i = 1; i < table.rows.length; i++) {
        var row = table.rows[i];
        var cell = row.insertCell(idx);
        cell.style.backgroundColor = culoare;
      }
    }
  }
  
  function schimbaContinut(resource, jsFisier="", jsFunctie=""){
    if(t!=null){
      clearInterval(1);
      t = null;
    }
    var xhttp = new XMLHttpRequest();
    xhttp.onreadystatechange = function(){
      if(this.readyState == 4 && this.status == 200){
        document.getElementById("continut").innerHTML = this.responseText;
        if (jsFisier) {
          var elementScript = document.createElement('script');
          elementScript.onload = function () { 
            console.log("hello");
            if (jsFunctie) {
               window[jsFunctie]();
            } 
          };
          elementScript.src = "js/" + jsFisier;
          document.head.appendChild(elementScript);
        } else {
           if (jsFunctie) {
             window[jsFunctie](); 
            } 
        } 
  
      }
    };
    xhttp.open("GET", resource+'.html', true);
    xhttp.send();
  }

  function verificaUtilizator(){
    var xhttp = new XMLHttpRequest();
    var user = document.getElementById("user").value;
    var parola = document.getElementById("parola-verifica").value;

    xhttp.onreadystatechange = function(){
      if(this.readyState == 4 && this.status == 200){
        response = this.responseText;
        console.log(this.responseText);
        txt = JSON.parse(this.responseText);
        console.log(txt);

        var exista = false;
        for(var i=0;i<txt.length;i++){
          if(txt[i].utilizator == user && txt[i].parola == parola){
            exista = true;
          }
        }
        if(exista){
          document.getElementById("verifica").innerText= "Utilizatorul a fost gasit!";
        }
        else{
          document.getElementById("verifica").innerText= "Utilizatorul nu a fost gasit!";
        }
      }
    };
    xhttp.open("GET", "resurse/utilizatori.json", true);
    xhttp.send();
  }

