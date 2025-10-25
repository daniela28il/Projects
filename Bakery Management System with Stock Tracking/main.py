from flask import Flask, render_template, request, redirect
import cx_Oracle
from datetime import datetime

app = Flask(__name__)
with open(app.root_path + '\config.cfg', 'r') as f:
    app.config['ORACLE_URI'] = f.readline()
dsn_tsn = cx_Oracle.makedsn('bd-dc.cs.tuiasi.ro', 1539, 'orcl')
con = cx_Oracle.connect("bd056", "bd056", dsn=dsn_tsn)


# prajituri begin code
@app.route('/')
@app.route('/prajituri')
def Prajitura():
    prajituri = []

    cur = con.cursor()
    cur.execute('select * from prajituri')
    for result in cur:
        prajitura = {}
        prajitura['id'] = result[0]
        prajitura['denumirep'] = result[1]
        prajitura['pret'] = result[2]
        prajitura['greutate'] = result[3]

        prajitura['data_producerii'] = datetime.strptime(str(result[4]), '%Y-%m-%d  %H:%M:%S').strftime('%d.%m.%y')
        print(prajitura)
        prajituri.append(prajitura)
    cur.close()
    print(prajituri)
    return render_template('Prajituri.html', prajituri=prajituri)

    # -----------------


@app.route('/addPrajitura', methods=['POST'])
def addPrajitura():
    pr = 0
    error = None
    if request.method == 'POST':
        cur = con.cursor()

        cur.execute('select max(id) from prajituri')
        for result in cur:
            pr = result[0]
        pr += 1

        values = []
        values.append("'" + str(pr) + "'")

        values.append("'" + request.form['denumirep'] + "'")
        values.append("'" + request.form['pret'] + "'")
        values.append("'" + request.form['greutate'] + "'")
        values.append(
            "'" + datetime.strptime(str(request.form['data_producerii']), '%d.%m.%Y').strftime('%d.%b.%y') + "'")

        print(values)
        fields = ['id', 'denumirep', 'pret', 'greutate', 'data_producerii']
        query = 'INSERT INTO %s (%s) VALUES (%s)' % ('prajituri', ', '.join(fields), ', '.join(values))

        cur.execute(query)
        cur.execute('commit')
        return redirect('/prajituri')


@app.route('/delPrajitura', methods=['POST'])
def delPrajitura():
    id_p = "'" + request.form['denumirep'] + "'"
    cur = con.cursor()
    cur.execute('delete from prajituri where denumirep=' + id_p)
    cur.execute('commit')
    return redirect('/prajituri')


@app.route('/editPrajitura', methods=['POST'])
def editPrajitura():
    prajitura = 0
    cur = con.cursor()

    denumire = "'" + request.form['denumirep'] + "'"

    cur.execute('select id, pret from prajituri where denumirep=' + denumire)
    for result in cur:
        prajitura = result[0]
        pret = result[1]
    print(pret)


    a = 'select SUM(r.cantitate * i.pret) from ingrediente i, retete r where r.ingrediente_id = i.id and r.prajituri_id=' + str(prajitura)
    print(a)
    suma = cur.execute(a).fetchall()[0][0]
    print(suma)


    if pret < suma:
        pret = suma * 2
        print(suma)
        query = "UPDATE prajituri SET  pret=%s  where id=%s" % (
             pret, prajitura)
        cur.execute(query)
    cur.close()


    return redirect('/prajituri')

# prajituri end code
# -----------------------------------------#
# stoc start code
@app.route('/stoc')
def stoc():
    stocuri = []
    cur = con.cursor()
    cur.execute('select * from stoc')
    for result in cur:
        stoc = {}
        stoc['prajituri_id'] = result[0]
        stoc['cantitate'] = result[1]

        stocuri.append(stoc)
    cur.close()
    praj = []
    cur = con.cursor()
    cur.execute('select denumirep from prajituri')
    # import pdb;pdb.set_trace()
    for result in cur:
        praj.append(result[0])
    cur.close()

    return render_template('Stoc.html', stocuri=stocuri, prajituri=praj)


@app.route('/addStoc', methods=['GET', 'POST'])
def addStoc():
    error = None
    if request.method == 'POST':
        pr = []
        denumire = "'" + request.form['denumirep'] + "'"
        print(denumire)
        cur = con.cursor()
        cur.execute('select id from prajituri where denumirep=' + denumire)
        for result in cur:
            pr = result[0]
        cur.close()
        print(pr)

        cur = con.cursor()
        values = []
        values.append("'" + str(pr) + "'")
        values.append("'" + request.form['cantitate'] + "'")
        fields = ['prajituri_id', 'cantitate']
        query = 'INSERT INTO %s (%s) VALUES (%s)' % (
            'stoc',
            ', '.join(fields),
            ', '.join(values)
        )

        cur.execute(query)
        cur.execute('commit')
        return redirect('/stoc')


@app.route('/editStoc', methods=['POST'])
def editStoc():
    idd = 0
    livr = 0
    st = request.form['prajituri_id']
    print(st)
    cur = con.cursor()
    cur.execute('select cantitate from stoc where prajituri_id=' + str(st))
    for result in cur:
        cantitate = result[0]
    print(cantitate)

    cur.execute('select  cantitate from livrare where prajituri_id=' + str(st))
    #print(cur.fetchall())
    for result in cur:
        livr = livr + result[0]
    print(livr)

    if livr > cantitate:
        cantitate += livr - cantitate
        print(cantitate)
        query = "UPDATE stoc SET  cantitate=%s where prajituri_id=%s" % (cantitate, st)
        cur.execute(query)
    cur.close()

    return redirect('/stoc')




@app.route('/delStoc', methods=['POST'])
def delStoc():
    st = request.form['prajituri_id']
    print(st)
    cur = con.cursor()
    cur.execute('delete from stoc where prajituri_id=' + st)
    cur.execute('commit')
    return redirect('/stoc')


# stoc end code
# ------------------------------------------#

# -----------------------------------------#
# livrare start code
@app.route('/livrare')
def livrare():
    livrari = []
    cur = con.cursor()
    cur.execute('select * from livrare')
    for result in cur:
        livrare = {}
        livrare['id'] = result[0]
        livrare['data_livrarii'] = datetime.strptime(str(result[1]), '%Y-%m-%d  %H:%M:%S').strftime('%d.%m.%y')
        livrare['cantitate'] = result[2]
        livrare['prajituri_id'] = result[3]

        livrari.append(livrare)
    cur.close()
    praj = []
    cur = con.cursor()
    cur.execute('select denumirep from prajituri')
    # import pdb;pdb.set_trace()
    for result in cur:
        praj.append(result[0])
    cur.close()

    return render_template('Livrare.html', livrari=livrari, prajituri=praj)


@app.route('/addLivrare', methods=['GET', 'POST'])
def adLivrare():
    error = None
    if request.method == 'POST':
        pr = []
        denumire = "'" + request.form['denumirep'] + "'"
        print(denumire)
        cur = con.cursor()
        cur.execute('select id from prajituri where denumirep=' + denumire)
        for result in cur:
            pr = result[0]
        cur.close()

        liv = 0
        cur = con.cursor()
        cur.execute('select max(id) from livrare')
        for result in cur:
            liv = result[0]
        cur.close()
        liv += 1

        cur = con.cursor()
        values = []
        values.append("'" + str(liv) + "'")
        values.append("'" + datetime.strptime(str(request.form['data_livrarii']), '%d.%m.%Y').strftime('%d-%b-%y'))
        values.append("'" + request.form['cantitate'] + "'")
        values.append("'" + str(pr) + "'")
        fields = ['id', 'data_livrarii', 'cantitate', 'prajituri_id']
        query = 'INSERT INTO %s (%s) VALUES (%s)' % (
            'livrare',
            ', '.join(fields),
            ', '.join(values)
        )

        cur.execute(query)
        cur.execute('commit')
        return redirect('/livrare')


@app.route('/delLivrare', methods=['POST'])
def delLivrare():
    liv = request.form['id']
    cur = con.cursor()
    cur.execute('delete from livrare where id=' + liv)
    cur.execute('commit')
    return redirect('/livrare')


# livrare end code
# ------------------------------------------#


# furnizori start code
@app.route('/furnizori')
def furnizori():
    furnizori = []

    cur = con.cursor()
    cur.execute('select * from furnizori')
    for result in cur:
        furnizor = {}
        furnizor['id'] = result[0]
        furnizor['denumire'] = result[1]
        furnizor['email'] = result[2]
        print(furnizor)
        furnizori.append(furnizor)
    cur.close()
    return render_template('Furnizori.html', furnizori=furnizori)


# furnizori end code
# -----------------------------------------#

# ingrediente start code
@app.route('/ingrediente')
def ingr():
    ingrediente = []
    cur = con.cursor()
    cur.execute('select * from ingrediente')
    for result in cur:
        ing = {}
        ing['id'] = result[0]
        ing['denumirei'] = result[1]
        ing['cantitate'] = result[2]
        ing['pret'] = result[3]
        ing['furnizori_id'] = result[4]

        ingrediente.append(ing)
    cur.close()
    furn = []
    cur = con.cursor()
    cur.execute('select email from furnizori')
    # import pdb;pdb.set_trace()
    for result in cur:
        furn.append(result[0])
    cur.close()

    return render_template('Ingrediente.html', ingrediente=ingrediente, furnizori=furn)


@app.route('/addIngredient', methods=['GET', 'POST'])
def addIngrediente():
    error = None
    if request.method == 'POST':
        ingr = 0
        cur = con.cursor()
        cur.execute('select max(id) from ingrediente')
        for result in cur:
            ingr = result[0]
        cur.close()
        ingr += 1
        print(ingr)
        furn = []
        d = "'" + request.form['email'] + "'"
        print(d)
        cur = con.cursor()

        cur.execute('select id from furnizori where email=' + d)
        for result in cur:
            furn = result[0]
        print(furn)
        values = []
        values.append("'" + str(ingr) + "'")
        values.append("'" + request.form['denumirei'] + "'")
        values.append("'" + request.form['cantitate'] + "'")
        values.append("'" + request.form['pret'] + "'")
        values.append("'" + str(furn) + "'")
        fields = ['id', 'denumirei', 'cantitate', 'pret', 'furnizori_id']
        query = 'INSERT INTO %s (%s) VALUES (%s)' % (
            'ingrediente',
            ', '.join(fields),
            ', '.join(values)
        )

        cur.execute(query)
        cur.execute('commit')
        cur.close()
        return redirect('/ingrediente')


@app.route('/editIngrediente', methods=['POST'])
def editIngrediente():
    ingr = 0
    cur = con.cursor()


    denumire = "'" + request.form['denumirei']+"'"
    cantitate = request.form['cantitate']
    print(cantitate)
    cur.execute('select id from ingrediente where denumirei=' + denumire)
    for result in cur:
        ingr = result[0]
    cur.close()

    pret = request.form['pret']
    print(pret)
    print(ingr)

    cur = con.cursor()
    query = "UPDATE ingrediente SET cantitate=%s, pret=%s where id=%s" % (
        cantitate, pret, ingr)
    cur.execute(query)

    return redirect('/ingrediente')


@app.route('/delIngrediente', methods=['POST'])
def delIngredient():
    i = request.form['id']
    cur = con.cursor()
    cur.execute('delete from ingrediente where id=' + i)
    cur.execute('commit')
    return redirect('/ingrediente')


@app.route('/getIngredient', methods=['POST'])
def getIngredient():
    i = request.form['id']
    cur = con.cursor()
    cur.execute('select * from ingrediente where id=' + i)

    ingr = cur.fetchone()
    cantitate = ingr[2]
    pret = ingr[3]

    cur.close()

    return render_template('Ingrediente_edit.html', cantitate=cantitate, pret=pret)


# ingrediente end code
# -----------------------------------------#

# retete start code
@app.route('/retete')
def ret():
    retete = []
    cur = con.cursor()
    cur.execute('select * from retete')
    for result in cur:
        r = {}
        r['cantitate'] = result[0]
        r['prajituri_id'] = result[1]
        r['ingrediente_id'] = result[2]

        retete.append(r)
    cur.close()
    praj = []
    cur = con.cursor()
    cur.execute('select denumirep from prajituri')
    # import pdb;pdb.set_trace()
    for result in cur:
        praj.append(result[0])
    cur.close()

    ingr = []
    cur = con.cursor()
    cur.execute('select denumirei from ingrediente')
    # import pdb;pdb.set_trace()
    for result in cur:
        ingr.append(result[0])
    cur.close()

    return render_template('Retete.html', retete=retete, prajituri=praj, ingrediente=ingr)


@app.route('/addReteta', methods=['GET', 'POST'])
def addReteta():
    error = None
    if request.method == 'POST':
        pr = []
        denumire = "'" + request.form['denumirep'] + "'"
        print(denumire)
        cur = con.cursor()
        cur.execute('select id from prajituri where denumirep=' + denumire)
        for result in cur:
            pr = result[0]
        cur.close()
        print(pr)

        i = []
        d = "'" + request.form['denumirei'] + "'"
        print(d)
        cur = con.cursor()
        cur.execute('select id from ingrediente where denumirei=' + d)
        for result in cur:
            i = result[0]
        cur.close()
        print(i)

        cur = con.cursor()
        values = ["'" + request.form['cantitate'] + "'", "'" + str(pr) + "'", "'" + str(i) + "'"]
        fields = ['cantitate', 'prajituri_id', 'ingrediente_id']
        query = 'INSERT INTO %s (%s) VALUES (%s)' % (
            'retete',
            ', '.join(fields),
            ', '.join(values)
        )

        cur.execute(query)
        cur.execute('commit')
        return redirect('/retete')


@app.route('/delRetete', methods=['POST'])
def delRetete():
    r = request.form['prajituri_id']
    cur = con.cursor()
    cur.execute('delete from retete where prajituri_id=' + r)
    cur.execute('commit')
    return redirect('/retete')


# retete end code
# -----------------------------------------#

# main
if __name__ == '__main__':
    app.run(debug=True)
    con.close()
