> Tekst prijave teme (ispravljena verzija). Ako je profesor odobrio drugačiju verziju, zamijeni ovaj fajl odobrenim tekstom.

**Univerzitet „Džemal Bijedić“ u Mostaru**

Fakultet informacijskih tehnologija

Predmet: Razvoj softvera II

**PRIJAVA TEME SEMINARSKOG RADA**

**eTeren**

Aplikacija za terensko bilježenje, provjeru i organizaciju

istraživanja biljnog i životinjskog svijeta

<table>
<colgroup>
<col style="width: 63%" />
<col style="width: 36%" />
</colgroup>
<thead>
<tr class="header">
<th><p><strong>Predmetni profesori:</strong></p>
<p>prof. dr. sc. Elmir Babović, prof. dr. sc. Denis Mušić</p></th>
<th><p><strong>Student:</strong></p>
<p>Džinić Almedin - IB220250</p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

Mostar, novembar 2026.

# 1. Uvod

Terenska istraživanja biljaka i životinja u Bosni i Hercegovini često se bilježe u papirnim dnevnicima, tabelama i porukama. Takve podatke je teško provjeriti, lako se izgube ili dupliraju, a kasnije ih je teško koristiti u istraživanjima.

**eTeren** je aplikacija za terensko bilježenje opažanja biljaka i životinja. Korisnik na jednom mjestu bilježi opažanje s lokacijom, fotografijama i osnovnim karakteristikama jedinke, a opažanja jednog izlaska na teren grupiše u terenski izlazak. Zajednica i istraživači pomažu u identifikaciji i provjeri vrste. Aplikacija omogućava i organizaciju terenskog rada s prijavama učesnika, razmjenu iskustava kroz objave te pregled rasprostranjenosti vrsta na heat mapi.

Aplikacija nudi i prepoznavanje vrste s fotografije pomoću modela mašinskog učenja za klasifikaciju slika (treniranog za određene vrste životinja, npr. skakavci). Model predlaže najvjerovatnije vrste, a korisnik prijedlog prihvata ili opažanje šalje zajednici na identifikaciju.

# 2. Ciljevi projekta

Cilj projekta je da terenski rad učini bržim i preglednijim, a prikupljene podatke pouzdanijim i spremnim za istraživanja.

- **Brže i ujednačeno bilježenje na terenu:** lokacija s GPS-a ili mape, fotografije, vrsta, spol, razvojni stadij, način opažanja i stanište u jednoj formi.

- **Pregledan dnevnik rada:** opažanja se grupišu u terenske izlaske s vremenom, lokacijom i bilješkama.

- **Brža identifikacija:** prijedlog vrste s fotografije pomoću modela mašinskog učenja, te mogućnost pomoći zajednice i istraživača.

- **Pouzdaniji podaci:** identifikacija od strane zajednice i verifikacija od strane istraživača, uz evidenciju ko je i kada donio odluku.

- **Podaci spremni za istraživanja:** izvoz opažanja u CSV formatu.

- **Kredibilitet korisnika:** uz ime se prikazuje zanimanje ili titula, a verifikovani istraživači imaju posebnu oznaku.

- **Organizacija terenskog rada:** objava terena, prijave učesnika, potvrda prijava i evidencija prisustva.

- **Pregled rasprostranjenosti i napretka:** heat mapa opažanja i lična statistika korisnika.

# 3. Funkcionalnosti

## 3.1 Desktop aplikacija

Desktop aplikacija je administrativni dio sistema i koriste je administrator i istraživač. Svaki pregled podataka ima pretragu, filtere i paginaciju.

1.  Prijava na sistem uz provjeru uloge, pristup imaju samo administrator i istraživač.

2.  Kontrolna tabla: broj opažanja u tekućem mjesecu, opažanja koja čekaju verifikaciju, prijave na terene na čekanju, aktivni korisnici i grafikon opažanja po mjesecima.

3.  Pregled i verifikacija opažanja: pretraga i filteri (status, potkategorija, period, samo s fotografijom), detalji s fotografijama, lokacijom, atributima, prijedlogom modela i identifikacijama, potvrda vrste, izmjena vrste i odbijanje uz obavezan razlog.

4.  Upravljanje terenima: kreiranje i izmjena (mjesto okupljanja na mapi, datum i vrijeme, rok za prijavu, kapacitet, težina, ciljne potkategorije, slika), objava, otkazivanje uz razlog i označavanje terena završenim.

5.  Upravljanje prijavama na teren: potvrda ili odbijanje uz razlog, praćenje popunjenosti i evidencija prisustva.

6.  Katalog vrsta (dodavanje, izmjena i brisanje): naučni i narodni naziv, kategorija, potkategorija, porodica, rod, opis, slike i oznaka osjetljive vrste, rod koji nedostaje dodaje se kroz modal bez napuštanja forme.

7.  Pregled modela za prepoznavanje vrsta: aktivni model, tačnost na testnom skupu (ukupno i po vrstama), vrste koje se najčešće miješaju i statistika prijedloga (koliko je prijedloga prihvaćeno i koliko se poklopilo s verifikovanom vrstom).

8.  Upravljanje korisnicima: pretraga, izmjena podataka, dodjela uloga, deaktivacija i ponovna aktivacija.

9.  Zahtjevi za verifikaciju zanimanja ili titule: pregled priloženog dokaza, odobravanje ili odbijanje uz razlog. Odobren zahtjev dodjeljuje ulogu istraživača i oznaku verifikovanog korisnika.

10. Moderacija: pregled objava i komentara te skrivanje neprimjerenog sadržaja, uz notifikaciju autoru.

11. Referentni podaci: države, gradovi, kategorije, potkategorije, porodice, rodovi, staništa, spol, razvojni stadij, način opažanja, zanimanja i težina terena.

12. Izvještaji u PDF formatu s pregledom, preuzimanjem i ispisom: izvještaj o opažanjima za odabrani period i izvještaj o terenu (učesnici, prisustvo i opažanja zabilježena na terenu).

13. Notifikacije u realnom vremenu (nova prijava na teren, novi zahtjev za verifikaciju titule).

## 3.2 Mobilna aplikacija

Mobilnu aplikaciju koriste korisnici i istraživači, prvenstveno na terenu.

1.  Registracija, prijava i reset lozinke.

2.  Dnevnik rada: lista vlastitih opažanja grupisana po sedmicama, uz pretragu i filtere (status, kategorija, potkategorija, period, terenski izlazak, samo s fotografijom).

3.  Terenski izlasci: početak i završetak izlaska, automatsko povezivanje novih opažanja s aktivnim izlaskom, bilješke o uslovima na terenu i pregled ranijih izlazaka s brojem opažanja i vrsta.

4.  Unos i izmjena opažanja: fotografije, lokacija s GPS-a ili odabir na mapi, datum i vrijeme, kategorija i potkategorija, vrsta iz kataloga ili „nepoznata“, broj jedinki, spol, razvojni stadij, način opažanja (viđeno, uhvaćeno, ostaci), stanište, bilješke, javno ili privatno opažanje i skrivanje tačne lokacije.

5.  Prepoznavanje vrste s fotografije: za vrste koje model podržava aplikacija predlaže tri najvjerovatnije vrste s procentom sigurnosti i referentnom slikom, korisnik prihvata prijedlog ili opažanje šalje zajednici na identifikaciju.

6.  Detalji opažanja: fotografije, mapa, atributi, status verifikacije i lista identifikacija.

7.  Identifikacija u zajednici: predlaganje vrste uz komentar i slaganje s postojećom identifikacijom na opažanjima drugih korisnika.

8.  Izvoz vlastitih opažanja u CSV. Izvoz se generiše u pozadini, a korisnik dobija notifikaciju kada je spreman.

9.  Katalog vrsta: pretraga i filteri po kategoriji, potkategoriji i porodici, detalji vrste s opisom, taksonomijom, statistikom, mapom nalaza i nedavnim opažanjima.

10. Zid (objave): filtriranje po kategoriji i potkategoriji, objava s tekstom, slikama i povezanim opažanjem, komentari. Uz ime autora prikazuje se zanimanje ili titula i oznaka verifikovanog istraživača.

11. Tereni: lista nadolazećih terena s pretragom i filterima, detalji terena i prijava uz opcionalnu napomenu.

12. Moje prijave: historija prijava sa statusima (na čekanju, potvrđena, odbijena, otkazana, završena) i otkazivanje prijave uz potvrdu.

13. Heat mapa opažanja s filterima: potkategorija, vrsta, period i samo verifikovana opažanja.

14. Lična statistika: broj opažanja, vrsta i terenskih izlazaka te udio verifikovanih opažanja po sedmici, mjesecu, godini ili ukupno, uz grafikon po mjesecima i najčešće potkategorije.

15. Notifikacije u realnom vremenu, s oznakom pročitano/nepročitano i opcijom „označi sve kao pročitano“.

16. Profil: pregled i izmjena podataka i slike, promjena lozinke i zahtjev za verifikaciju zanimanja ili titule.

# 4. Skice (mockups)

Skice prikazuju glavne dijelove interfejsa koji će biti implementirani. Na svim skicama primijenjena su ista pravila: obavezna polja označena su zvjezdicom, poruke o grešci prikazuju se ispod polja, datumi se biraju kroz kalendar, vrijednosti iz baze kroz padajuće liste, a lokacija na mapi. Nepovratne akcije traže potvrdu, a nedostupne akcije su onemogućene uz objašnjenje. Status je uvijek prikazan i bojom i tekstom.

## 4.1 Desktop aplikacija

### 4.1.1 Kontrolna tabla

Kontrolna tabla je prvi ekran nakon prijave administratora ili istraživača i daje brz pregled stanja u sistemu. Na vrhu su četiri pokazatelja: broj opažanja u tekućem mjesecu, broj opažanja koja čekaju verifikaciju, broj prijava na terene na čekanju i broj aktivnih korisnika. Grafikon prikazuje broj opažanja po mjesecima za posljednjih 12 mjeseci, a pored njega je raspodjela opažanja po potkategorijama za tekuću godinu. Lista opažanja koja čekaju verifikaciju vodi direktno na njihov pregled, a lista nadolazećih terena prikazuje datum i popunjenost svakog.

![Desktop – kontrolna tabla](mockups/d1-dashboard.jpg)

*Slika 1. Desktop - kontrolna tabla*

### 4.1.2 Pregled i verifikacija opažanja

Ekran je podijeljen na listu i detalje. Istraživač filtrira opažanja po statusu, potkategoriji, periodu i tome da li opažanje ima fotografiju, a pretražuje ih po vrsti ili posmatraču, lista je podijeljena na stranice i sortirana po datumu opažanja. Odabirom reda prikazuju se fotografije, lokacija, atributi jedinke, prijedlog modela za prepoznavanje vrste i identifikacije drugih korisnika. Istraživač može verifikovati opažanje, promijeniti vrstu ili ga odbiti, pri čemu je razlog odbijanja obavezan. Vlasnik opažanja o odluci dobija notifikaciju, a sistem bilježi ko je i kada donio odluku.

![Desktop – pregled i verifikacija opažanja](mockups/d2-review.jpg)

*Slika 2. Desktop - pregled i verifikacija opažanja*

### 4.1.3 Tereni i prijave

Lijevo je lista terena s terminom, statusom (draft, objavljen, završen ili otkazan) i popunjenošću, uz pretragu i filter po statusu. Za odabrani teren prikazuju se termin, mjesto okupljanja, težina, organizator, rok za prijavu i broj potvrđenih mjesta. U tabeli prijava organizator vidi zanimanje i napomenu svakog učesnika te prijave na čekanju potvrđuje ili odbija uz razlog, a korisnik o odluci dobija notifikaciju. Server ne dozvoljava potvrdu prijave iznad kapaciteta terena niti dvije potvrđene prijave istog korisnika na terene koji se vremenski preklapaju. Akcija „Mark as completed“ onemogućena je do kraja terena, uz objašnjenje zašto.

![Desktop – tereni i upravljanje prijavama](mockups/d3-trips.jpg)

*Slika 3. Desktop - tereni i upravljanje prijavama*

### 4.1.4 Forma za novi teren

Forma se otvara kao dijalog iznad liste terena, pa korisnik ne napušta trenutni ekran. Naziv, datum, vrijeme početka i kraja, rok za prijavu, kapacitet, težina, grad, ciljne potkategorije i mjesto okupljanja su obavezni i označeni zvjezdicom. Mjesto okupljanja bira se na mapi, datumi i vrijeme kroz kalendar i sat, a težina, grad i potkategorije iz padajućih lista. Greška se prikazuje ispod polja s jasnom porukom, npr. „Enter a number from 1 to 100.“, a rok za prijavu mora biti prije početka terena. Teren se može sačuvati kao draft ili odmah objaviti, a nakon objave postaje vidljiv u mobilnoj aplikaciji.

![Desktop – forma za kreiranje terena](mockups/d4-trip-form.jpg)

*Slika 4. Desktop - forma za kreiranje terena*

### 4.1.5 Katalog vrsta

Tabela prikazuje vrste sa slikom, naučnim i narodnim nazivom, porodicom i brojem opažanja, uz pretragu, filtere i paginaciju. Dodavanje i izmjena vrste otvaraju se u bočnom panelu, gdje se kategorija, potkategorija, porodica i rod biraju iz padajućih lista. Rod koji nedostaje dodaje se na dugme „+“ bez napuštanja forme, a od učitanih slika jedna se označava kao glavna i prikazuje u listama. Za osjetljive vrste tačna lokacija se ne prikazuje javno, nego zaokruženo na oko 10 km. Brisanje je onemogućeno ako vrstu koriste opažanja, uz poruku o razlogu.

![Desktop – katalog vrsta i uređivanje vrste](mockups/d5-species.jpg)

*Slika 5. Desktop - katalog vrsta i uređivanje vrste*

### 4.1.6 Model za prepoznavanje vrsta

Ekran prikazuje model koji se trenutno koristi za prepoznavanje vrsta: verziju, arhitekturu, datum treniranja, broj vrsta i broj fotografija za treniranje. Tačnost je prikazana ukupno na testnom skupu (top-1 i top-3) i posebno za svaku vrstu, a vrste s nižom tačnošću su istaknute. Ispod tabele je napomena koje vrste model najčešće miješa, prema matrici konfuzije. Desno je lista nedavnih prijedloga, gdje se prijedlog modela poredi s vrstom koju je istraživač kasnije verifikovao. Procenat slaganja na dnu pokazuje kako se model ponaša na stvarnim fotografijama iz aplikacije.

![Desktop – pregled modela za prepoznavanje vrsta](mockups/d7-ai-model.jpg)

*Slika 6. Desktop - pregled modela za prepoznavanje vrsta*

### 4.1.7 Izvještaji

Korisnik bira vrstu izvještaja i unosi parametre, pri čemu je period obavezan. Izvještaj o opažanjima za odabrani period, potkategoriju i vrstu sadrži ukupne brojeve, grafikon opažanja po mjesecima, najčešće vrste i najaktivnije posmatrače. Izvještaj o terenu sadrži podatke o terenu, učesnike sa statusom prijave, prisustvo i opažanja zabilježena na terenu. Generisani PDF prikazuje se u pregledu i može se preuzeti ili ispisati, a ranije generisani izvještaji dostupni su u listi ispod parametara.

![Desktop – izvještaji u PDF formatu](mockups/d6-reports.jpg)

*Slika 7. Desktop - izvještaji u PDF formatu*

## 4.2 Mobilna aplikacija

Mobilna aplikacija ima donju navigaciju s pet glavnih dijelova: Feed (zid), Diary (dnevnik rada), Species (katalog vrsta), Map (heat mapa) i Trips (tereni). Profil, statistika i notifikacije otvaraju se iz zaglavlja.

### 4.2.1 Dnevnik rada i filteri

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Dnevnik rada je glavni ekran za terenski rad i ima dvije kartice: opažanja i terenske izlaske. Opažanja su grupisana po sedmicama, a svako prikazuje sliku, vrstu, status, mjesto i datum. Dodirom na opažanje otvaraju se njegovi detalji.</p>
<p>Brzi filteri po statusu nalaze se ispod zaglavlja, a ostali filteri (kategorija, potkategorija, period, terenski izlazak, samo s fotografijom) otvaraju se u donjem panelu s dugmadima „Reset“ i „Show“. Iz zaglavlja se pokreće pretraga i izvoz opažanja u CSV, a dugme „New observation“ otvara unos novog opažanja.</p></th>
<th><p>![Mobilna – dnevnik rada i filteri](mockups/m01-diary.jpg)</p>
<p><em>Slika 8. Mobilna - dnevnik rada i filteri</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.2 Terenski izlasci

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Korisnik na početku rada pokreće terenski izlazak, a na kraju ga završava. Dok je izlazak aktivan, prikazuju se trajanje, mjesto, povezani teren i broj zabilježenih opažanja i vrsta, a sva nova opažanja automatski se povezuju s njim. Korisnik može imati samo jedan aktivan izlazak, a vrijeme početka čuva se na serveru, pa izlazak ostaje aktivan i ako se aplikacija zatvori.</p>
<p>Ispod su raniji izlasci s datumom, trajanjem i brojem opažanja. Detalji izlaska prikazuju mapu opažanja, vrijeme, bilješke o uslovima na terenu, statistiku i listu opažanja.</p></th>
<th><p>![Mobilna – terenski izlasci i detalji izlaska](mockups/m02-sessions.jpg)</p>
<p><em>Slika 9. Mobilna - terenski izlasci i detalji izlaska</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.3 Unos opažanja

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Korisnik dodaje do pet fotografija, a lokaciju preuzima s GPS-a ili bira na mapi, pa se koordinate ne unose ručno, uz lokaciju se prikazuje i njena preciznost. Datum i vrijeme biraju se kroz kalendar, a kategorija, potkategorija, spol, razvojni stadij, način opažanja i stanište iz padajućih lista.</p>
<p>Broj jedinki unosi se dugmadima + i −, a prekidači određuju da li je opažanje javno i da li se tačna lokacija skriva. Ako vrsta nije poznata, korisnik bira „Unknown“ i opažanje se šalje zajednici na identifikaciju. Ako je aktivan terenski izlazak, opažanje se automatski povezuje s njim.</p></th>
<th><p>![Mobilna – unos opažanja (gornji i donji dio forme)](mockups/m03-new-observation.jpg)</p>
<p><em>Slika 10. Mobilna - unos opažanja (gornji i donji dio forme)</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.4 Prepoznavanje vrste s fotografije

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Nakon dodavanja fotografije korisnik pokreće prepoznavanje dugmetom „Identify species from photo“. Fotografija se šalje na server, gdje je model mašinskog učenja klasifikuje i vraća tri najvjerovatnije vrste.</p>
<p>Svaki prijedlog prikazuje naziv vrste, referentnu sliku iz kataloga radi poređenja i procenat sigurnosti. Korisnik bira prijedlog i potvrđuje ga dugmetom „Use species“, čime se vrsta upisuje u formu, ili bira „None of these“, pa opažanje ide zajednici na identifikaciju. Kada je sigurnost modela niska, aplikacija to naznačava i preporučuje pomoć zajednice.</p></th>
<th><p>![Mobilna – prepoznavanje vrste s fotografije](mockups/m03b-ai.jpg)</p>
<p><em>Slika 11. Mobilna - prepoznavanje vrste s fotografije</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.5 Detalji opažanja i identifikacija

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Master-detail prikaz opažanja sadrži fotografije, datum, lokaciju s malom mapom, atribute jedinke, terenski izlazak i status verifikacije. Ispod je lista identifikacija sa zanimanjem svakog korisnika, a uz status piše koliko je još slaganja potrebno za verifikaciju.</p>
<p>Na tuđem opažanju korisnik se može složiti s postojećom identifikacijom ili predložiti drugu vrstu uz komentar u donjem panelu. Opažanje postaje verifikovano kada se dvije identifikacije slože ili kada ga potvrdi istraživač. Vlasnik opažanja dobija notifikaciju o svakoj novoj identifikaciji.</p></th>
<th><p>![Mobilna – detalji opažanja i prijedlog identifikacije](mockups/m04-detail.jpg)</p>
<p><em>Slika 12. Mobilna - detalji opažanja i prijedlog identifikacije</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.6 Katalog vrsta

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Katalog ima polje za pretragu i filtere po kategoriji, potkategoriji i porodici, a vrste su prikazane u mreži sa slikom, nazivom i brojem opažanja. Osjetljive vrste imaju posebnu oznaku.</p>
<p>Detalji vrste prikazuju taksonomiju, broj opažanja, verifikovanih opažanja i posmatrača te opis vrste. Mapa prikazuje gdje je vrsta zabilježena, a ispod su nedavna opažanja koja se otvaraju dodirom. Katalog pomaže i pri identifikaciji, jer korisnik može uporediti svoju fotografiju sa slikama vrste.</p></th>
<th><p>![Mobilna – katalog vrsta i detalji vrste](mockups/m05-species.jpg)</p>
<p><em>Slika 13. Mobilna - katalog vrsta i detalji vrste</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.7 Zid i komentari

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Objave se filtriraju po kategoriji i potkategoriji, a najnovije objave prikazuju se na vrhu. Uz ime autora prikazuje se zanimanje i oznaka verifikovanog istraživača, što daje kredibilitet objavi.</p>
<p>Nova objava kreira se iz polja na vrhu ekrana i može imati tekst, slike, potkategoriju i povezano opažanje, koje se otvara dodirom. Detalji objave prikazuju komentare s imenom i zanimanjem autora te polje za novi komentar na dnu ekrana. Autor objave dobija notifikaciju o novom komentaru.</p></th>
<th><p>![Mobilna – zid s objavama i komentari](mockups/m06-feed.jpg)</p>
<p><em>Slika 14. Mobilna - zid s objavama i komentari</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.8 Tereni

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Lista nadolazećih terena prikazuje datum, naziv, vrijeme, mjesto, težinu, potkategoriju i broj slobodnih mjesta, uz pretragu i filtere. Popunjeni tereni označeni su kao „Full“ i na njih se nije moguće prijaviti.</p>
<p>Detalji terena prikazuju organizatora sa zanimanjem, termin, mjesto okupljanja, težinu, rok za prijavu i popunjenost. Prijava se šalje uz opcionalnu napomenu za organizatora i ima status „Pending“ dok je organizator ne potvrdi ili odbije. Server provjerava rok za prijavu, kapacitet i preklapanje s drugim potvrđenim terenima korisnika.</p></th>
<th><p>![Mobilna – tereni i detalji terena](mockups/m07-trips.jpg)</p>
<p><em>Slika 15. Mobilna - tereni i detalji terena</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.9 Moje prijave

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Kartica „My registrations“ prikazuje historiju prijava sa statusima: na čekanju, potvrđena, odbijena, otkazana i završena. Najnovije prijave prikazuju se na vrhu.</p>
<p>Odbijena prijava prikazuje razlog odbijanja, a teren koji je otkazao organizator i razlog otkazivanja. Prijava na čekanju ili potvrđena prijava može se otkazati prije početka terena, nakon potvrde u dijalogu koji objašnjava posljedice. Za završene terene prikazuje se prisustvo i broj opažanja zabilježenih na terenu.</p></th>
<th><p>![Mobilna – moje prijave i potvrda otkazivanja](mockups/m08-registrations.jpg)</p>
<p><em>Slika 16. Mobilna - moje prijave i potvrda otkazivanja</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.10 Heat mapa

<table>
<colgroup>
<col style="width: 71%" />
<col style="width: 28%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Heat mapa prikazuje gdje su vrste zabilježene: što je boja jača, to je na tom mjestu više opažanja. Korisnik pretražuje vrstu i filtrira prikaz po potkategoriji, periodu i verifikovanim opažanjima, a legenda objašnjava gustinu opažanja.</p>
<p>Dugmad na mapi mijenjaju sloj mape i vraćaju prikaz na trenutnu lokaciju. Donji panel prikazuje broj opažanja u vidljivom dijelu mape i najčešću vrstu, a iz njega se otvara lista opažanja. Lokacije osjetljivih vrsta i opažanja sa skrivenom lokacijom prikazuju se zaokruženo, pa se tačno mjesto ne može odrediti.</p></th>
<th><p>![Mobilna – heat mapa opažanja](mockups/m09-heatmap.jpg)</p>
<p><em>Slika 17. Mobilna - heat mapa opažanja</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

### 4.2.11 Lična statistika i notifikacije

<table>
<colgroup>
<col style="width: 44%" />
<col style="width: 55%" />
</colgroup>
<thead>
<tr class="header">
<th><p>Statistika prikazuje broj opažanja, vrsta i terenskih izlazaka te udio verifikovanih opažanja za odabrani period (sedmica, mjesec, godina ili ukupno). Grafikon prikazuje broj opažanja i vrsta po mjesecima, a ispod su najčešće potkategorije.</p>
<p>Notifikacije stižu u realnom vremenu, npr. o potvrdi ili odbijanju prijave, novoj identifikaciji, verifikaciji opažanja ili spremnom izvozu. Nepročitane notifikacije su istaknute, a sve se mogu označiti kao pročitane. Dodirom na notifikaciju otvara se povezani teren, opažanje ili izvoz.</p></th>
<th><p>![Mobilna – lična statistika i notifikacije](mockups/m10-stats.jpg)</p>
<p><em>Slika 18. Mobilna - lična statistika i notifikacije</em></p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

# 5. Prepoznavanje vrsta pomoću mašinskog učenja

Kao napredni dio rada, umjesto sistema preporuke, aplikacija koristi mašinsko učenje za prepoznavanje vrsta s fotografije (computer vision). Model za klasifikaciju slika (treniran za određene vrste životinja, npr. skakavce) na osnovu fotografije predlaže najvjerovatnije vrste. Prepoznavanje je pomoć pri identifikaciji: prijedlog modela ne verifikuje opažanje, nego ga potvrđuju zajednica i istraživači.

## 5.1 Algoritam

Klasifikacija se radi konvolucijskom neuronskom mrežom (CNN) uz transfer learning. Polazi se od mreže **MobileNet V2**, prethodno trenirane na skupu slika ImageNet, koja već prepoznaje opće oblike, teksture i boje. Ta mreža izdvaja karakteristike fotografije, a posljednji sloj (klasifikator) se ponovo trenira tako da razlikuje odabrane vrste. Na taj način model može dati dobre rezultate i s nekoliko stotina fotografija po vrsti, a treniranje je moguće i bez grafičke kartice. Model se trenira i koristi pomoću biblioteke **ML.NET** (Image Classification API), a za svaku vrstu vraća vjerovatnoću, iz koje se uzimaju tri najvjerovatnije vrste.

## 5.2 Podaci i treniranje

- Fotografije se uzimaju iz javno dostupnih izvora: opažanja s platforme iNaturalist, preuzeta preko GBIF-a ili skupa iNaturalist Open Data, kod kojih su vrstu potvrdili korisnici zajednice.

- Koriste se samo fotografije s licencom koja dozvoljava nekomercijalnu upotrebu uz navođenje autora.

- Model obuhvata vrste za koje postoji dovoljno fotografija (nekoliko stotina po vrsti), ostale vrste se identifikuju bez modela.

- Prije treniranja neodgovarajuće fotografije se uklanjaju, a sve fotografije se svode na veličinu koju mreža očekuje.

- Fotografije se dijele na skup za treniranje (70%), validaciju (15%) i testiranje (15%).

- Kvalitet modela mjeri se na testnom skupu: tačnost prve predložene vrste (top-1), tačnost među tri prijedloga (top-3), tačnost po vrstama i matrica konfuzije, koja pokazuje koje vrste model miješa.

- Treniranje se radi u zasebnom projektu, a gotov model se čuva zajedno sa svojim metrikama, koje se prikazuju u desktop aplikaciji.

## 5.3 Korištenje u aplikaciji

1.  Korisnik u mobilnoj aplikaciji dodaje fotografiju i pokreće prepoznavanje.

2.  Glavni servis sprema fotografiju i šalje zahtjev preko RabbitMQ-a pomoćnom servisu.

3.  Pomoćni servis priprema sliku, pokreće model i vraća tri najvjerovatnije vrste s vjerovatnoćom. Rezultat se sprema u bazu zajedno s verzijom modela, a korisnik ga vidi u aplikaciji.

4.  Korisnik prihvata jedan prijedlog, koji postaje njegova identifikacija s oznakom da potiče od modela, ili opažanje šalje zajednici.

5.  Kada istraživač verifikuje opažanje, sistem bilježi da li se prijedlog modela poklopio s verifikovanom vrstom. Iz tih podataka desktop aplikacija računa slaganje modela s verifikovanim vrstama.

# 6. Zaključak

eTeren objedinjuje terensku evidenciju, provjeru podataka i organizaciju terenskog rada u jednom sistemu. Korisnicima olakšava bilježenje opažanja na terenu, istraživačima daje alate za verifikaciju i organizaciju terena, a prikupljeni podaci mogu se izvesti u standardnom formatu za istraživanja.

Umjesto papirnih dnevnika i bilješki, sva opažanja jednog izlaska na teren nalaze se na jednom mjestu, s lokacijom, fotografijama i osnovnim karakteristikama jedinke. Prepoznavanje vrste s fotografije ubrzava identifikaciju, a zajednička identifikacija i verifikacija od strane istraživača povećavaju pouzdanost podataka. Oznaka zanimanja i titule daje korisnicima jasan uvid u to ko stoji iza objave ili identifikacije, a organizacija terena s prijavama učesnika olakšava okupljanje ljudi sličnih interesovanja.

Heat mapa i lična statistika daju pregled rasprostranjenosti vrsta i vlastitog napretka kroz vrijeme. Na taj način eTeren ne služi samo kao alat za vođenje evidencije, već i kao osnova za bolje razumijevanje i praćenje biljnog i životinjskog svijeta u Bosni i Hercegovini.
