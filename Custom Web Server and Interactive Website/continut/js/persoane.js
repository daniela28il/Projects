function incarcaPersoane(){
    var xhttp = new XMLHttpRequest();

    xhttp.onreadystatechange=function(){
        if(this.readyState == 4 && this.status==200){
            txt = this.responseXML;
            pers = txt.getElementsByTagName("persoana");
            var tableHTML = ""+
            "<table>"+
                "<tr>"+
                    "<th>Nume</th>"+
                    "<th>Prenume</th>"+
                    "<th>Varsta</th>"+
                    "<th>Profesie</th>"+
                    "<th>Email</th>" +
                    "<th>Adresa</th>"+
                "</tr>";
            for(var i =0;i<pers.length;i++){
                p = pers[i];
                console.log(p.childNodes);
                //console.log(p.childNodes[1].innerHTML);
                tableHTML +=
                "<tr>"+
                "<td>" + p.childNodes[1].innerHTML +"</td>" +
                "<td>" + p.childNodes[3].innerHTML + "</td>" +
                "<td>" + p.childNodes[5].innerHTML + "</td>" +
                "<td>" + p.childNodes[7].innerHTML + "</td>" +
                "<td>" + p.childNodes[9].innerHTML + "</td>" +
                "<td>" + p.childNodes[11].innerHTML + "</td>" +
            "</tr>";
            }
            tableHTML += "</table";
            document.getElementById("incarcaPersoane").innerHTML = tableHTML;
        }
    };
    xhttp.open("GET", "resurse/persoane.xml", true);
    xhttp.send();
}