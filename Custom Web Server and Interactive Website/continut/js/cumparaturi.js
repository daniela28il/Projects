function Produs(id ,nume, cantitate){
    this.id = id;
    this.nume = nume;
    this.cantitate = cantitate;
}

class PersistanceUnit{
    getProductList(){}
    addProduct(nume, cantitate){}
}

class localStorageUnit extends PersistanceUnit{
    getProductList(){
        var lista = JSON.parse(localStorage.getItem("produse"));
        if(lista == null){
            lista = [];
        }
        return lista;
    }
    addProduct(nume, cantitate){
        if(nume =="" || cantitate == "") return;

        var lista = this.getProductList();
        var produs = new Produs(lista.length+1, nume, cantitate);

        lista.push(produs);
        localStorage.setItem("produse", JSON.stringify(lista));
        console.log("(localStorage) Se adauga produsul: " + JSON.stringify(produs));
    }
  
}

class indexedDBUnit extends PersistanceUnit{
    constructor(){
        super();
        this.db = null;
        this.transaction = null;
        this.store = null;
        this.indexNume = null;
        this.indexCantitate = null;

        var dbName = "ProduseDatabase";
        var request = indexedDB.open(dbName);
        
        request.onupgradeneeded = (event) => {
            this.db = event.target.result;
            
            // creem un objectStore pentru produse
            var objectStore =  this.db.createObjectStore("ProduseStore", { keyPath: "id"});
            objectStore.createIndex("nume", "nume", { unique: false });
            objectStore.createIndex("cantitate", "cantitate", { unique: false });
        };

        request.onerror = (event) => {
            console.error("Database error: " + event.target.errorCode);
        };
        request.onsuccess = (event) => {
            this.db = event.target.result;
            this.transaction = this.db.transaction("ProduseStore", "readwrite");
            this.store = this.transaction.objectStore("ProduseStore");
            this.indexNume = this.store.index("nume");
            this.indexCantitate = this.store.index("cantitate");

            this.db.onerror = function(e){
                console.log("ERROR: " + e.target.errorCode);
            }
        };
    }
    getProductList() {
        return new Promise((resolve, reject) => {
          var listaProduse = [];
        
          var transaction = this.db.transaction("ProduseStore", "readwrite");
          var objectStore = transaction.objectStore("ProduseStore");
          var cursorRequest = objectStore.openCursor();
        
          cursorRequest.onsuccess = (event) => {
            var cursor = event.target.result;
            if (cursor) {
              listaProduse.push(cursor.value);
              cursor.continue();
            } else {
              resolve(listaProduse);
            }
          };
        
          cursorRequest.onerror = (event) => {
            reject(event.target.error);
          };
        });
      }
    addProduct(numeProdus, cantitateProdus){
        if(numeProdus == "" || cantitateProdus == "") return;
        
        var numarProduse = 0;
        var transaction = this.db.transaction("ProduseStore", "readwrite");
        var objectStore = transaction.objectStore("ProduseStore");
        var countRequest = objectStore.count();
        countRequest.onsuccess = () => {
            numarProduse = countRequest.result;
            console.log(numarProduse);
            var produs = { id: numarProduse + 1, nume: numeProdus, cantitate: cantitateProdus };
            var addRequest = objectStore.add(produs);
            
            addRequest.onsuccess = () => {
                let prod = new Produs(event.target.result, numeProdus, cantitateProdus);
                console.log("(IndexedDB) Se adauga produsul: " + JSON.stringify(prod));
            };
            
            addRequest.onerror = (event) => {
                console.error("Eroare la adaugarea produsului: " + event.target.errorCode);
            };
        };
    }
    
}


var localPersistanceUnit = new localStorageUnit();
var indexedPersistanceUnit = new indexedDBUnit();
var storageType = "localStorage";

function worker(){
    const myWorker = new Worker("js/worker.js");
    console.log("Worker initialised");

    setInterval(function(){
        var lista;
        if(document.getElementById("store-type-local").checked == true){
            storageType = "localStorage";
            lista = localPersistanceUnit.getProductList();
            console.log(lista);
        }
        else{
            storageType = "indexedDB";
            indexedPersistanceUnit.getProductList()
                .then((listaProduse) => {

                })
                .catch((error) => {
                    console.error(error);
  });
        }

        myWorker.postMessage([JSON.stringify(lista), storageType])
        
    }, 500)

    myWorker.onmessage = function(e) {
        if(e.data[0] == "changed"){
            tabelCumparaturi(e.data[1]);
        }
    }
}

function addProdus(){
    if(storageType == "localStorage"){
        var persistanceUnit = localPersistanceUnit;
    }
    else{
        var persistanceUnit = indexedPersistanceUnit;
    }
    var nume = document.getElementById("nume").value;
    console.log(nume);
    var cantitate = document.getElementById("cantitate").value;
    console.log(cantitate);
    persistanceUnit.addProduct(nume, cantitate);
}

function tabelCumparaturi(storageType){
    var tabel = document.getElementById("tabela-cumparaturi");
    tabel.innerHTML = 
    "<tr>" +
        "<td>Id</td>"+
        "<td>Nume produs</td>"+
        "<td>Cantitate</td>"+
    "</tr>";
    var listaProduse;
    var persistanceUnit = null;
    if(storageType == "localStorage"){
        persistanceUnit = localPersistanceUnit;
        listaProduse = persistanceUnit.getProductList();
        listaProduse.forEach(produs => { 
            console.log(produs);
            var tr = document.createElement("tr"); 
            var td = document.createElement("td");
            td.innerText = produs.id + ".";
            tr.appendChild(td);
    
            td = document.createElement("td");
            td.innerText = produs.nume;
            tr.appendChild(td);
    
    
            td = document.createElement("td");
            td.innerText = produs.cantitate;
            tr.appendChild(td);
    
            tabel.appendChild(tr);
        });
    }
    else if(storageType == "indexedDB"){
        persistanceUnit = indexedPersistanceUnit;
        listaProduse = persistanceUnit.getProductList()
        .then((listaProduse) => {
            console.log(listaProduse);
        listaProduse.forEach(produs => { 
        var tr = document.createElement("tr"); 
        var td = document.createElement("td");
        td.innerText = produs.id + ".";
        tr.appendChild(td);

        td = document.createElement("td");
        td.innerText = produs.nume;
        tr.appendChild(td);


        td = document.createElement("td");
        td.innerText = produs.cantitate;
        tr.appendChild(td);

        tabel.appendChild(tr);
    });

        })
        .catch((error) => {
            console.error(error);
});
    }
   
}
