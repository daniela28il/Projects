import socket  
import os
import gzip
import threading


def handle_request(clientsocket, address):
    print('S-a conectat un client.')  
    # se proceseaza cererea si se citeste prima linie de text 
    cerere = '' 
    linieDeStart = '' 
    mesaj = 'Hello World! - /index.html'
    while True:
        buffer = clientsocket.recv(1024)
        cerere = cerere + buffer.decode() 
        print ('S-a citit mesajul: \n---------------------------\n' + cerere + '\n---------------------------') 
        pozitie = cerere.find('\r\n') 
        if (pozitie > -1 and linieDeStart==''): 
            linieDeStart = cerere[0:pozitie] 
            print('S-a citit linia de start din cerere: ##### ' + linieDeStart + ' #####' ) 
            break 
    print('S-a terminat citirea.' )
    # TODO interpretarea sirului de caractere `linieDeStart` pentru a extrage numele resursei cerute 
    sirStart = linieDeStart.split()
    numeResursa  = sirStart[1]
    if numeResursa == '/':
        numeResursa = '/index.html'
    numeFisier = 'D:/an3/Sem2/PW/proiect-1-daniela28il/continut' + numeResursa
    print(numeFisier)
    file = None
    try:
        file = open(numeFisier, 'rb')
        extension = numeFisier[numeFisier.rfind('.')+1:]
        ResourceType = {
            'html': 'text/html',
			'css': 'text/css',
			'js': 'application/js',
			'png': 'image/png',
			'jpg': 'image/jpeg',
			'jpeg': 'image/jpeg',
			'gif': 'image/gif',
			'ico': 'image/x-icon',
            'json': 'application/json; charset=utf-8',
            'xml':  'application/xml; charset=utf-8'
        } 
        type = ResourceType.get(extension, 'text/plain')
        compressed_content = gzip.compress(file.read())
        # TODO trimiterea răspunsului HTTP 
        clientsocket.sendall('HTTP/1.1 200 OK\r\n'.encode('utf-8'))
        clientsocket.sendall(('Content-Encoding: gzip\r\n').encode('utf-8'))
        clientsocket.sendall(('Content-Length: ' + str(os.stat(numeFisier).st_size) + '\r\n').encode('utf-8'))
        clientsocket.sendall(('Content-Type: '+ type + '\r\n').encode('utf-8'))
        clientsocket.sendall(('Server: ' + 'MyServer' + '\r\n').encode('utf-8'))
        clientsocket.sendall('\r\n'.encode('utf-8'))
        clientsocket.sendall(compressed_content)
        
        buffer = file.read(1024)
        while buffer:
            clientsocket.send(buffer)
            buffer = file.read(1024)
    except IOError:
        clientsocket.sendall('HTTP/1.1 404 Not Found\r\n'.encode('utf-8'))
        clientsocket.sendall(('Content-Length: ' + str(len(mesaj.encode('utf-8'))) + '\r\n').encode(''))
        clientsocket.sendall(('Content-Type: '+ 'text/plain' + '\r\n').encode('utf-8'))
        clientsocket.sendall(('Server: ' + 'MyServer' + '\r\n').encode('utf-8'))
        clientsocket.sendall('\r\n'.encode('utf-8'))
        clientsocket.sendall(mesaj.encode('utf-8'))
    
    finally:
        if file is not None:
            file.close()
    clientsocket.close() 
    print ('S-a terminat comunicarea cu clientul.' )

def run_server():
    # creeaza un server socket
    serversocket = socket.socket(socket.AF_INET, socket.SOCK_STREAM) 
    # specifica ca serverul va rula pe portul 5678, accesibil de pe orice ip al serverului
    serversocket.bind(('', 5678)) 
    # serverul poate accepta conexiuni; specifica cati clienti pot astepta la coada
    serversocket.listen(5) 
    print ('#########################################################################' )
    print ('Serverul asculta potentiali clienti.' )
    # asteapta conectarea unui client la server    
    while True: 
        # metoda `accept` este blocanta => clientsocket, care reprezinta socket-ul corespunzator clientului conectat 
        (clientsocket, address) = serversocket.accept() 
        print(f'Conectare noua de la adresa {address}')
        t = threading.Thread(target=handle_request, args=(clientsocket,address))
        t.start()

if __name__ == '__main__':
    run_server()   


