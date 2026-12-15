# Miego trukmės prognozavimo informacinės sistemos testavimo strategija

**Autorius:** Matas Remeika

## 1. Testavimo tikslas

Testavimo tikslas buvo įvertinti miego trukmės prognozavimo informacinės sistemos patikimumą, patikrinti pagrindines
skaiciavimu algoritmų tikslumą ir duomenų bazės operacijų veikimą.

Sistema sukurta naudojant C# ir Windows Forms, o duomenys saugomi MySQL duomenų bazėje. 
Testai atlikti naudojant xUnit. Jiems automatiškai vykdyti ir kodo padengimui apskaičiuoti naudojamas GitHub Actions.

## 2. Rizika pagrįstas testavimas (Risk-Based Testing)

Testavimo prioritetai nustatomi pagal galimos klaidos tikimybę ir jos poveikį sistemos funkcionalumui. 
Daugiausia dėmesio skiriama trims kritinėms sistemos dalims: miego prognozavimui, rekomendacijų generavimui
ir duomenų saugojimui bei nuskaitymui.

Rizikos vertinimo skalė: 1 – maža, 2 – vidutinė, 3 – didelė tikimybė arba poveikis. Rizikos balas apskaičiuojamas dauginant tikimybę iš poveikio: 
1–2 – maža, 3–4 – vidutinė, 6–9 – didelė rizika. Vertinimai yra kokybiniai, pagrįsti sistemos funkcijų svarba ir programos logikos sudėtingumu.

| Kritinė sistemos dalis | Galima klaida ir pasekmė | Tikimybė | Poveikis | Rizikos balas | Testavimo metodas |
| --- | --- | ---: | ---: | ---: | --- |
| Miego trukmės prognozavimas | Neteisingai apskaičiuota prognozė arba neteisingai įvertintos ribinės reikšmės. Naudotojui pateikiamas netikslus rezultatas. | 3 | 3 | 9 | Unit testai |
| Rekomendacijų generavimas | Parenkamas netinkamas rekomendacijos tipas arba netinkamai įvertinami naudotojo duomenys. | 3 | 2 | 6 | Unit testai |
| Duomenų saugojimas ir nuskaitymas | Naudotojo duomenys neišsaugomi, nuskaitomi neteisingai arba nerandami. Sistema negali patikimai naudoti sukauptos informacijos. | 2 | 3 | 6 | Integraciniai testai |

### 2.1. Miego trukmės prognozavimas

**Testuojama klasė:** `PrognozesService`.

**Rizika:** miego trukmės prognozė priklauso nuo daugelio kintamųjų ir sąlygų. Klaida skaičiavimo algoritme arba ties ribinėmis reikšmėmis gali pakeisti prognozuojamą miego trukmę.

**Testavimo būdas:** izoliuoti Unit testai. Sukuriamas neutralių pradinių duomenų rinkinys, keičiama testuojamo parametro reikšmė ir tikrinamas prognozės rezultatas.

| Realizuotas scenarijus | Tikėtinas rezultatas |
| --- | --- |
| Neutralūs duomenys | Prognozuojama trukmė lygi 480 min. |
| Skirtingi miego kokybės įverčiai | Prognozė atitinkamai didinama, mažinama arba nekeičiama. |
| Skirtingas naktinių prabudimų skaičius | Prognozė mažinama pagal programos taisykles. |
| Užmigimo trukmė ties ribomis (25, 26, 45, 46 min.) | Teisingai parenkamas atitinkamos intervalo grupės poveikis. |
| Ekrano laikas prieš miegą ties 60 ir 120 min. ribomis | Atsižvelgiama į sąlygas `> 60` ir `> 120`. |
| Fizinio aktyvumo trukmė ties 30 ir 90 min. ribomis | Teisingai įvertinamos į intervalą patenkančios ir nepatenkančios reikšmės. |

Testavimo failas: [`PrognozesServiceTests.cs`](MiegoPrognozavimoSistema.Tests/Unit/PrognozesServiceTests.cs).

Papildomo testavimo kryptys: kofeino vartojimo laikas, streso ir aplinkos rodiklių poveikis, prognozės apribojimų bei prognozės paklaidos skaičiavimas. 
Šios kryptys nurodomos kaip tolesnis testų plėtimo planas, o ne kaip jau įgyvendinti testai.

### 2.2. Rekomendacijų generavimas

**Testuojama klasė:** `RekomendacijosService`.

**Rizika:** rekomendacija parenkama pagal kelias nuosekliai tikrinamas sąlygas. Neteisinga sąlyga, ribinė reikšmė ar sąlygų prioritetas gali lemti
netinkamos rekomendacijos pateikimą.

**Testavimo būdas:** Unit testai, kuriuose sukuriama neutrali prognozė ir neutralūs pradiniai duomenys, o vėliau keičiami tik konkrečiam scenarijui reikalingi rodikliai.

| Realizuotas scenarijus | Tikėtinas rezultatas |
| --- | --- |
| Streso lygis mažesnis nei 4 ir nerimo lygis mažesnis nei 8, esant kitiems neutraliems rodikliams | Grąžinama bendroji rekomendacija (tipo ID 1). |
| Streso lygis ne mažesnis nei 4 arba nerimo lygis ne mažesnis nei 8 | Grąžinama streso ir nerimo rekomendacija (tipo ID 4). |
| Triukšmo ir šviesos lygiai mažesni nei 7, esant kitiems neutraliems rodikliams | Grąžinama bendroji rekomendacija (tipo ID 1). |
| Triukšmo arba šviesos lygis ne mažesnis nei 7 | Grąžinama miego aplinkos rekomendacija (tipo ID 5). |

Testavimo failas: [`RekomendacijosServiceTests.cs`](MiegoPrognozavimoSistema.Tests/Unit/RekomendacijosServiceTests.cs).

Papildomo testavimo kryptys: rekomendacijos dėl ekrano laiko, kofeino, kitų rodiklių ir atvejai, kai vienu metu tenkinamos kelios rekomendacijų sąlygos. 
Dabartiniai testai pirmiausia tikrina rekomendacijos tipo identifikatorių, o ne visą rekomendacijos tekstą.

### 2.3. Duomenų saugojimas ir nuskaitymas

**Testuojama klasė:** `NaudotojasRepository`, naudojanti `DatabaseConnection` ir tikrą MySQL duomenų bazę.

**Rizika:** neteisingos SQL užklausos, prisijungimo klaidos arba neteisingas duomenų nuskaitymas iš duomenų bazės gali sutrikdyti sistemos veikimą. 
Naudotojo duomenų saugojimas ir paieška būtini registracijai ir prisijungimui.

**Testavimo būdas:** integraciniai testai, atliekantys realias MySQL duomenų bazės operacijas.

| Realizuotas scenarijus | Tikėtinas rezultatas |
| --- | --- |
| Neegzistuojančio naudotojo paieška pagal vardą ir pavardę | Grąžinama `null` reikšmė. |
| Naujo naudotojo įrašymas ir nuskaitymas | Naudotojas randamas, o patikrinami jo duomenys sutampa su išsaugotais duomenimis. |
| Neegzistuojančio naudotojo egzistavimo patikrinimas | Grąžinama `false` reikšmė. |
| Egzistuojančio naudotojo egzistavimo patikrinimas | Grąžinama `true` reikšmė. |

Testiniuose naudotojų įrašuose naudojamos unikalios pavardės (`Guid.NewGuid()`), kad testai nepriklausytų nuo anksčiau sukurtų naudotojų. 
Testo metu sukurti įrašai pašalinami `finally` bloke vykdant parametrizuotą SQL užklausą.

Testavimo failas: [`NaudotojasRepositoryIntegrationTests.cs`](MiegoPrognozavimoSistema.Tests/Integraciniai/NaudotojasRepositoryIntegrationTests.cs).

Papildomo testavimo kryptys: miego įrašų įrašymas, istorijos ir naujausio įrašo nuskaitymas, prognozių bei rekomendacijų išsaugojimas, duomenų bazės transakcijų vientisumas. 
Dabartiniai integraciniai testai apima naudotojų operacijas, bet dar ne visas saugyklų klases.

## 3. Testų piramidė (Test Pyramid)

Projekte realizuoti du automatizuoto testavimo lygiai: vienetų testai (Unit) ir integraciniai testai (Integration). 
Didesnė dalis testų yra Unit testai, nes jie greitai vykdomi, nereikalauja realios duomenų bazės testuojamiems scenarijams.

### 3.1. Vienetų testai (Unit Tests)

Vienetų testai tikrina atskirų metodų elgseną. Naudojami `[Fact]` atributai vienam scenarijui ir `[Theory]` su `[InlineData]` kelioms to paties scenarijaus įvesties reikšmėms.

| Testų klasė | Kas tikrinama? | Testavimo atvejų skaičius |
| --- | --- | ---: |
| `PrisijungimoServiceTests` | Netinkama prisijungimo įvestis: tušti laukai ir tarpai. | 5 |
| `PrognozesServiceTests` | Miego prognozės skaičiavimo taisyklės, neutralūs duomenys ir ribinės reikšmės. | 27 |
| `RekomendacijosServiceTests` | Streso, nerimo ir miego aplinkos rekomendacijų parinkimas. | 11 |
| **Iš viso** | | **43** |

Taikomos testų projektavimo technikos:

- **Teigiami testai (Happy Path)** – tikrinamas įprastas, teisingas sistemos elgesys, pavyzdžiui, 480 min. prognozė esant neutraliems duomenims.
- **Neigiami testai (Negative Tests)** – tikrinama netinkama įvestis, pavyzdžiui, tušti prisijungimo laukai ir neegzistuojantis naudotojas.
- **Ribinių reikšmių analizė (Boundary Value Analysis)** – tikrinamos reikšmės ties programoje nustatytomis ribomis ir šalia jų, pavyzdžiui, ekrano laikas 60 ir 61 min.
- **Ekvivalentiškumo klasių testavimas (Equivalence Partitioning)** – tikrinamos reikšmių grupės, kurioms taikomas vienodas elgesys, pavyzdžiui, 1–2 miego kokybės įverčiai.

Testai struktūruojami pagal Arrange–Act–Assert (AAA) principą: paruošiami testavimo duomenys, iškviečiamas testuojamas metodas ir patikrinamas rezultatas. 
Pasikartojantiems testų duomenims naudojami pagalbiniai metodai, kurie kiekvienam atvejui sukuria naujus objektus.

### 3.2. Integraciniai testai (Integration Tests)

Integraciniai testai tikrina programos duomenų saugyklos ir MySQL duomenų bazės sąveiką. Jie apima duomenų saugojimą, paiešką bei naudotojo egzistavimo patikrinimą. 
Realizuoti 4 testai `NaudotojasRepositoryIntegrationTests` klasėje.

Integraciniams testams pasirinkta tikra MySQL duomenų bazė, kad būtų patikrinamas ne tik informacijos apdorojimas programoje, bet ir faktinis SQL užklausų vykdymas.

### 3.3. API, UI ir E2E testai

Sistema yra WinForms darbalaukio programa, tiesiogiai besijungianti prie MySQL, ir neturi REST API galinių taškų, todėl HTTP API testai nėra realizuoti.

Automatizuoti vartotojo sąsajos (UI) ir visos sistemos (E2E) testai šiame projekto etape nėra realizuoti. Programos veikimą ir naudotojo sąsają galima demonstruoti rankiniu būdu. 
Prioritetas teikiamas Unit ir integraciniam testavimui, nes šie lygiai tiesiogiai apima pasirinktas kritines funkcijas ir atitinka projekto papildomo testavimo lygio reikalavimą.

## 4. Automatizuotas testų vykdymas ir kodo padengimas

Unit ir integraciniai testai vykdomi tiek lokaliai, tiek GitHub Actions aplinkoje. Lokaliai MySQL tarnyba paleidžiama naudojant WampServer, 
o GitHub Actions kiekvieno vykdymo metu paruošia atskirą MySQL duomenų bazę ir importuoja projekto SQL skriptą.

CI konfigūracija pateikta faile [`.github/workflows/tests.yml`](.github/workflows/tests.yml). Testai automatiškai paleidžiami įvykus `push` arba `pull_request` įvykiui. 
Sėkmingo vykdymo metu sugeneruota Cobertura kodo padengimo ataskaita išsaugoma kaip `code-coverage` artefaktas.

Testavimo kokybės vertinimo kriterijai:

- Visi aktyvūs testai turi būti sėkmingai įvykdyti.
- Turi būti tikrinami teigiami, neigiami ir ribinių reikšmių atvejai.
- Individualaus projekto reikalavimas – bent 70 % kodo padengimas **arba** bent 20 prasmingų Unit testavimo atvejų. Dabartinis testų rinkinys turi 43 Unit testavimo atvejus ir 4 integracinius testus.
- Kodo padengimas vertinamas pagal eilučių ir šakų padengimą. Bendro projekto padengimą mažina netestuojamas WinForms ir automatiškai generuojamas vartotojo sąsajos kodas, todėl papildomai analizuojamos verslo logikos klasės.

CI konfigūracija šiuo metu netaiko minimalaus kodo padengimo slenksčio. Nesėkmingas testas lemia `Failure` būseną. Tai buvo patikrinta demonstraciniu testu, kuriame tikėtasi 481 min. rezultato vietoje faktinių 480 min.; demonstracinis testas po bandymo užkomentuotas ir į aktyvių testų skaičių neįtrauktas.

Vykdymo įrodymai ir vietinio paleidimo instrukcijos pateiktos [README.md](README.md).

## 5. Tolesnis testavimo strategijos tobulinimas

Planuojama papildyti testų rinkinį, atsižvelgiant į mažiau padengtas verslo logikos šakas ir duomenų saugojimo operacijas. 
Pridėjus testus, atnaujinami testų skaičiai, peržiūrima kodo padengimo ataskaita ir įvertinama, ar sumažėjo nustatytos rizikos.
