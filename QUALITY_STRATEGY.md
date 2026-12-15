# Miego trukmės prognozavimo informacinės sistemos testavimo strategija

**Autorius:** Matas Remeika

## 1. Testavimo tikslas

Testavimo tikslas – patikrinti, ar programa teisingai skaičiuoja miego trukmės prognozę, parenka rekomendaciją ir saugo bei nuskaito duomenis.

Programoje naudojama C#, Windows Forms ir MySQL duomenų bazė. Testai parašyti naudojant xUnit, o GitHub Actions automatiškai juos paleidžia ir skaičiuoja kodo padengimą.

## 2. Rizika paremtas testavimas (Risk-Based Testing)

Pasirinktos trys svarbiausios programos dalys, kuriose klaidos gali turėti didžiausią poveikį programos veikimui.

Rizika vertinama pagal klaidos tikimybę ir poveikį: 1 – mažas, 2 – vidutinis, 3 – didelis. Rizikos balas gaunamas sudauginus šiuos du skaičius (1–2 – maža, 3–4 – vidutinė, 6–9 – didelė rizika).

| Kritinė programos dalis | Galima klaida | Tikimybė | Poveikis | Rizikos balas | Testų tipas |
| --- | --- | ---: | ---: | ---: | --- |
| Miego trukmės prognozavimas | Programa apskaičiuoja neteisingą miego trukmę. | 3 | 3 | 9 | Unit |
| Rekomendacijų generavimas | Naudotojas gauna netinkamo tipo rekomendaciją. | 3 | 2 | 6 | Unit |
| Duomenų saugojimas ir nuskaitymas | Duomenys neišsaugomi arba jų nepavyksta rasti. | 2 | 3 | 6 | Integraciniai |

### 2.1. Miego trukmės prognozavimas

**Testuojama klasė:** `PrognozesService`.

Prognozė priklauso nuo daugelio duomenų, todėl svarbu patikrinti, ar kiekvienas rodiklis tinkamai keičia rezultatą.

Unit testuose naudojami neutralūs pradiniai duomenys. Pakeičiamas vienas rodiklis ir patikrinama, ar gauta prognozė sutampa su tikėtinu rezultatu.

| Testuojamas atvejis | Tikėtinas rezultatas |
| --- | --- |
| Neutralūs duomenys | Prognozė lygi 480 min. |
| Skirtingi miego kokybės įverčiai | Prognozė didėja, mažėja arba nesikeičia pagal programos taisykles. |
| Skirtingas naktinių prabudimų skaičius | Prognozė mažėja, kai padaugėja prabudimų. |
| Užmigimo trukmė ties 25 ir 45 min. ribomis | Teisingai pritaikoma trukmės taisyklė. |
| Ekrano laikas prieš miegą (60, 61, 120, 121 min.) | Teisingai įvertinamos ribinės reikšmės. |
| Fizinis aktyvumas (0, 29, 30, 90, 91 min.) | Teisingai įvertinamas aktyvumo poveikis prognozei. |

Testų failas: [PrognozesServiceTests.cs](MiegoPrognozavimoSistema.Tests/Unit/PrognozesServiceTests.cs).

### 2.2. Rekomendacijų generavimas

**Testuojama klasė:** `RekomendacijosService`.

Programa parenka rekomendacijos tipą pagal naudotojo duomenis. Unit testais tikrinama, ar parinktas tinkamas tipas.

| Testuojamas atvejis | Tikėtinas rezultatas |
| --- | --- |
| Stresas mažesnis nei 4, nerimas mažesnis nei 8 | Bendroji rekomendacija (ID 1). |
| Stresas 4 arba daugiau, arba nerimas 8 arba daugiau | Streso ir nerimo rekomendacija (ID 4). |
| Triukšmas ir šviesa mažesni nei 7 | Bendroji rekomendacija (ID 1). |
| Triukšmas arba šviesa 7 arba daugiau | Miego aplinkos rekomendacija (ID 5). |

Šiais atvejais kiti duomenys yra neutralūs. Testai tikrina rekomendacijos tipo ID, o ne visą jos tekstą.

Testų failas: [RekomendacijosServiceTests.cs](MiegoPrognozavimoSistema.Tests/Unit/RekomendacijosServiceTests.cs).

### 2.3. Duomenų saugojimas ir nuskaitymas

Testuojamos klasės: `NaudotojasRepository`, `MiegoRepository` ir `RekomendacijaRepository`.

Integraciniai testai tikrina, ar programa tinkamai bendrauja su tikra MySQL duomenų baze.

| Testuojamas atvejis | Tikėtinas rezultatas |
| --- | --- |
| Neegzistuojančio naudotojo paieška | Grąžinama `null`. |
| Naujo naudotojo išsaugojimas ir nuskaitymas | Naudotojas randamas, o vardas, pavardė, ūgis ir svoris sutampa. |
| Neegzistuojančio naudotojo tikrinimas | Grąžinama `false`. |
| Egzistuojančio naudotojo tikrinimas | Grąžinama `true`. |
| Naujausio miego įrašo paieška, kai įrašų nėra | Grąžinama `null`. |
| Naujo miego įrašo išsaugojimas | Įrašas randamas ir priklauso tinkamam naudotojui. |
| Rekomendacijos tikrinimas pagal neegzistuojančią prognozę (ID 0) | Grąžinama `false`. |

Testuose naudojamos unikalios testinių naudotojų pavardės (`Guid.NewGuid()`), kad testai netrukdytų vieni kitiems. Sukurti naudotojai ir miego įrašai pašalinami `finally` bloke.

Testų failai:

- [NaudotojasRepositoryIntegrationTests.cs](MiegoPrognozavimoSistema.Tests/Integraciniai/NaudotojasRepositoryIntegrationTests.cs)
- [MiegoRepositoryIntegrationTests.cs](MiegoPrognozavimoSistema.Tests/Integraciniai/MiegoRepositoryIntegrationTests.cs)
- [RekomendacijaRepositoryIntegrationTests.cs](MiegoPrognozavimoSistema.Tests/Integraciniai/RekomendacijaRepositoryIntegrationTests.cs)

## 3. Testų piramidė (Test Pyramid)

Projekte naudojami du testavimo lygiai: Unit ir integraciniai testai. Daugiausia yra Unit testų, nes jie greitai vykdomi ir nereikalauja veikiančios duomenų bazės.

### 3.1. Unit testai

Unit testai tikrina atskirus programos metodus.

| Testų klasė | Kas tikrinama | Atvejų skaičius |
| --- | --- | ---: |
| `PrisijungimoServiceTests` | Tušti prisijungimo laukai ir tarpai. | 5 |
| `PrognozesServiceTests` | Miego prognozės skaičiavimo taisyklės. | 27 |
| `RekomendacijosServiceTests` | Streso, nerimo ir miego aplinkos rekomendacijų tipai. | 11 |
| **Iš viso** | | **43** |

Testuose naudojamas `[Fact]`, kai tikrinamas vienas atvejis, ir `[Theory]` su `[InlineData]`, kai tas pats metodas tikrinamas su keliais skirtingais duomenimis. Kiekviena `[InlineData]` eilutė yra atskiras testavimo atvejis.

Naudojami šie testų tipai ir metodai:

- **Teigiami testai (Happy Path)** – tikrinamas teisingas programos veikimas, pavyzdžiui, prognozė su neutraliais duomenimis.
- **Neigiami testai (Negative Tests)** – tikrinama netinkama įvestis, pavyzdžiui, tušti prisijungimo laukai.
- **Ribinių reikšmių analizė (Boundary Value Analysis)** – tikrinamos reikšmės ties riba ir šalia jos, pavyzdžiui, 60 ir 61 min. ekrano laiko.
- **Ekvivalentiškumo klasės (Equivalence Partitioning)** – tikrinamos vienodai apdorojamų reikšmių grupės, pavyzdžiui, miego kokybės įverčiai 1 ir 2.

Testai rašomi pagal AAA principą: Arrange – paruošiami duomenys, Act – paleidžiamas testuojamas metodas, Assert – patikrinamas rezultatas.

### 3.2. Integraciniai testai

Integraciniai testai tikrina, ar programos klasės gali išsaugoti ir rasti duomenis MySQL duomenų bazėje.

| Testų klasė | Kas tikrinama | Testų skaičius |
| --- | --- | ---: |
| `NaudotojasRepositoryIntegrationTests` | Naudotojo paieška, saugojimas ir egzistavimo tikrinimas. | 4 |
| `MiegoRepositoryIntegrationTests` | Miego įrašo saugojimas ir naujausio įrašo paieška. | 2 |
| `RekomendacijaRepositoryIntegrationTests` | Rekomendacijos egzistavimo tikrinimas. | 1 |
| **Iš viso** | | **7** |

Iš viso projekte yra 50 įprastų testavimo atvejų: 43 Unit ir 7 integraciniai.

### 3.3. API, UI ir E2E testai

API testai nebuvo pasirinkti, nes programa neturi REST API ir tiesiogiai jungiasi prie MySQL duomenų bazės.

Automatiniai UI ir E2E testai nėra parašyti. Programos naudotojo sąsajos veikimas gali būti parodomas rankiniu būdu. Kaip papildomas testavimo lygis pasirinkti integraciniai testai.

## 4. Automatinis testų vykdymas ir kodo padengimas

Testus galima paleisti savo kompiuteryje arba GitHub Actions aplinkoje. GitHub Actions kiekvieną kartą paruošia atskirą MySQL duomenų bazę, paleidžia visus testus ir skaičiuoja kodo padengimą.

CI konfigūracija: [.github/workflows/tests.yml](.github/workflows/tests.yml). Testai automatiškai paleidžiami atlikus `git push` arba sukūrus Pull Request. Sėkmingo vykdymo padengimo ataskaita išsaugoma kaip `code-coverage` artefaktas.

Individualiam projektui reikia pasiekti bent 70 % kodo padengimą arba turėti bent 20 prasmingų Unit testų. Projekte yra 43 įprasti Unit testavimo atvejai (9 testų metodai: 8 su keliais skirtingais duomenimis ir 1 su atskiru atveju), taip pat 7 integraciniai testai. Taigi Unit testavimo atvejų skaičius viršija užduotyje nurodytą minimumą.

Kodo padengimo ataskaitoje vertinamas eilučių ir sąlygų šakų padengimas. Visas projektas apima ir Windows Forms kodą, todėl bendras padengimas gali būti mažesnis nei programos logikos klasių padengimas. CI nenustatytas privalomas minimalus padengimo procentas.

Pristatymo metu parodyta, kaip GitHub Actions aptinka nepraėjusius testus. Paskutinis GitHub Actions vykdymas buvo nesėkmingas. Paleidimo instrukcijos ir GitHub Actions nuorodos pateiktos [README.md](README.md).

## 5. Ką dar būtų galima testuoti?

Ateityje testus galima papildyti:

- Kofeino, mitybos, streso ir kitų rodiklių poveikiu miego prognozei.
- Kitais rekomendacijų tipais ir rekomendacijų pasirinkimu, kai tinka kelios sąlygos.
- Prognozių bei rekomendacijų saugojimu ir miego istorijos nuskaitymu.

Tai padėtų padidinti kodo padengimą ir patikrinti daugiau programos veikimo atvejų.
