var prod = null;
onmessage = function(message){
    if(message.data[0] != prod){
        prod = message.data[0];
        this.postMessage(["changed", message.data[1]]);
    }
}