insert into furnizori (denumire, email) values('Ferma vesela', 'fermavesela@gmail.com');
insert into furnizori (denumire, email) values('Moara de foc', 'mfoc123@gmail.com');
insert into furnizori (denumire, email) values('Kaufland', 'kaufland@yahoo.com');
insert into furnizori (denumire, email) values('La bunica', 'buni123456@yahoo.com');
insert into furnizori (denumire, email) values('Cioco', 'lumeadulce78@yahoo.com');

select * from furnizori;


insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('faina', 50, 5, 2);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('lapte', 10, 8, 1);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('apa', 50,6, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('unt', 10, 11, 1);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('oua', 200,  7, 1);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('sare', 20,  5, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('zahar', 50,  5, 2);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('vanilie', 4, 5, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('frisca', 10, 5, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('ulei', 25, 9, 4);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('lamaie', 5,  6, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('cacao', 10, 7, 5);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('praf de copt', 4, 5, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('mascarpone', 7,  12, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('ciocolata', 20,  5, 5);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('esenta rom', 4,  5, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('smantana', 10,  5,1);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('cafea', 4, 10, 5);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('piscoturi', 7,  6,3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('migdale', 5,  14, 3);
insert into ingrediente (denumireI,cantitate, pret, furnizori_id) values('visine', 5,  6, 4);


select * from ingrediente;


insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Ecler',15,150.50,DATE '2022-12-15');
insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Tiramisu',22,200.15,DATE  '2022-12-15');
insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Red velvet',20,175.00,DATE '2022-12-17');
insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Amandina',15,150.00,DATE '2022-12-20');
insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Macarons',10,50.125,DATE '2022-12-17');
insert into PRAJITURI (denumireP, pret, greutate, data_producerii) values('Cusma lui Guguta',25,150.00,DATE '2022-12-19');


SELECT * FROM prajituri;


insert into RETETE values(0.210,1,1);
insert into RETETE values(0.625,1,2);
insert into RETETE values(0.125,1,3);
insert into RETETE values(0.100,1,4);
insert into RETETE values(0.300,1,5);
insert into RETETE values(0.200,1,6);
insert into RETETE values(0.100,1,7);
insert into RETETE values(0.250,1,8);
insert into RETETE values(0.200,1,9);

insert into RETETE values(0.500,2,14);
insert into RETETE values(0.500,2,18);
insert into RETETE values(0.400,2,19);
insert into RETETE values(0.200,2,7);
insert into RETETE values(0.500,2,5);
insert into RETETE values(0.750,2,12);
insert into RETETE values(0.250,2,8);
insert into RETETE values(0.200,2,6);

insert into RETETE values(0.410,3,7);
insert into RETETE values(0.300,3,1);
insert into RETETE values(0.400,3,5);
insert into RETETE values(0.260,3,2);
insert into RETETE values(0.120,3,4);
insert into RETETE values(0.250,3,8);
insert into RETETE values(0.100,3,12);
insert into RETETE values(0.200,3,6);
insert into RETETE values(0.500,3,9);
insert into RETETE values(0.250,3,13);

insert into RETETE values(0.600,4,7);
insert into RETETE values(0.150,4,1);
insert into RETETE values(0.500,4,5);
insert into RETETE values(0.105,4,12);
insert into RETETE values(0.250,4,13);
insert into RETETE values(0.200,4,6);
insert into RETETE values(0.250,4,8);
insert into RETETE values(0.400,4,3);
insert into RETETE values(0.500,4,16);
insert into RETETE values(0.400,4,4);
insert into RETETE values(0.300,4,17);
insert into RETETE values(0.250,4,15);

insert into RETETE values(0.200,5,7);
insert into RETETE values(0.800,5,20);
insert into RETETE values(0.150,5,12);
insert into RETETE values(0.200,5,5);
insert into RETETE values(0.200,5,6);

insert into RETETE values(0.200,6,4);
insert into RETETE values(0.500,6,1);
insert into RETETE values(0.900,6,17);
insert into RETETE values(0.100,6,13);
insert into RETETE values(0.300,6,7);
insert into RETETE values(0.200,6,6);
insert into RETETE values(0.600,6,21);
insert into RETETE values(0.800,6,15);
insert into RETETE values(0.150,6,8);

select * from RETETE;


insert into stoc values(1,15);
insert into stoc values(2,8);
insert into stoc values(3,10);
insert into stoc values(4,4);
insert into stoc values(5,30);
insert into stoc values(6,9);

select * from stoc;


insert into livrare values(60, DATE '2022-12-22', 10,4);
insert into livrare values(60, DATE '2022-12-22', 5,3);
insert into livrare values(60, DATE '2022-12-22', 25,5);
insert into livrare values(61, DATE '2022-12-23', 15,1);
insert into livrare values(61, DATE '2022-12-23', 8,2);
insert into livrare values(61, DATE '2022-12-23', 5,6);
insert into livrare values(62, DATE '2022-12-21', 20,5);
insert into livrare values(62, DATE '2022-12-21', 25,1);
insert into livrare values(63, DATE '2022-12-23', 20,6);
insert into livrare values(63, DATE '2022-12-23', 15,3);
insert into livrare values(63, DATE '2022-12-23', 17,2);
insert into livrare values(63, DATE '2022-12-23', 15,4);

select * from livrare;

commit;
