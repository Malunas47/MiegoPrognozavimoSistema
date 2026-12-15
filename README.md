# Miego trukmės prognozavimo informacinė sistema

## 1. Projekto aprašymas

Tai C# kalba sukurta Windows Forms programa, skirta miego duomenims kaupti, miego trukmei prognozuoti ir rekomendacijoms pateikti.

Naudotojas gali užsiregistruoti, prisijungti, įvesti miego ir dienos veiklos duomenis bei peržiūrėti miego istoriją. Pagal įvestus duomenis programa apskaičiuoja miego trukmės prognozę ir pateikia rekomendaciją.

**Projekto autorius:** Matas Remeika – programos kūrimas, duomenų bazės paruošimas, testų rašymas, GitHub Actions konfigūravimas ir dokumentacija.

Projektas atliktas individualiai.

## 2. Naudojamos technologijos ir įrankiai

| Technologija / įrankis | Versija arba paskirtis |
| --- | --- |
| Windows | Windows 10 / 11 |
| Visual Studio | 2022 (17.14), su .NET desktop development komponentais |
| .NET SDK | 8.0 (projekto platforma `net8.0-windows`) |
| C# / Windows Forms | Programos kodas ir naudotojo sąsaja |
| WampServer | 3.0.6 – vietinė duomenų bazės aplinka |
| MySQL | 5.7.14 – duomenų bazė vietinėje aplinkoje |
| MySql.Data | 9.7.0 – prisijungimas prie MySQL |
| xUnit | 2.5.3 – Unit ir integraciniai testai |
| xunit.runner.visualstudio | 2.5.3 – testų paleidimas Visual Studio |
| Microsoft.NET.Test.Sdk | 17.8.0 |
| coverlet.collector | 6.0.0 – kodo padengimo skaičiavimas |
| Git / GitHub Actions | Kodo versijų valdymas ir automatinis testų paleidimas |

WampServer naudojamas MySQL serveriui paleisti ir duomenų bazei valdyti per phpMyAdmin. Programa nėra interneto svetainė, todėl pačiai programai Apache ir PHP nereikalingi.

## 3. Projekto struktūra

```text
MiegoPrognozavimoSistema/
├── .github/workflows/tests.yml
├── Database/                      # Duomenų bazė ir prisijungimas
├── Forms/                         # Naudotojo sąsaja
├── Models/                        # Duomenų modeliai
├── Repositories/                  # Duomenų bazės užklausos
├── Services/                      # Programos logika
├── MiegoPrognozavimoSistema.Tests/
│   ├── Unit/
│   └── Integraciniai/
├── MiegoPrognozavimoSistema.csproj
├── MiegoPrognozavimoSistema.sln
├── QUALITY_STRATEGY.md
└── README.md
```

## 4. Projekto paruošimas ir paleidimas

### 4.1. Projekto atsisiuntimas

Turint prieigą prie GitHub saugyklos, PowerShell terminale vykdyti:

```powershell
git clone https://github.com/Malunas47/MiegoPrognozavimoSistema.git
cd MiegoPrognozavimoSistema
```

Jei projektas jau atsisiųstas, reikia atidaryti jo pagrindinį katalogą.

### 4.2. Duomenų bazės paruošimas

1. Paleisti WampServer ir įsitikinti, kad veikia MySQL.
2. Atidaryti phpMyAdmin (`http://localhost/phpmyadmin/`).
3. Pasirinkti **Import** ir įkelti failą `Database/miego_trumes_prognozavimo_informacine_sistema.sql`.
4. Patikrinti, ar sukurta duomenų bazė `miego_trumes_prognozavimo_informacine_sistema` su lentelėmis ir pradiniais duomenimis.

Numatytieji prisijungimo nustatymai:

| Parametras | Reikšmė |
| --- | --- |
| Serveris | localhost |
| Prievadas | 3306 |
| Duomenų bazė | miego_trumes_prognozavimo_informacine_sistema |
| Naudotojas | root |
| Slaptažodis | Tuščias (vietinėje WAMP aplinkoje) |

Jei prisijungimo duomenys kitokie, juos galima nurodyti PowerShell terminale naudojant aplinkos kintamąjį `MIEGO_DB_CONNECTION`. Pavyzdys:

```powershell
$env:MIEGO_DB_CONNECTION = "server=localhost;port=3306;database=miego_trumes_prognozavimo_informacine_sistema;uid=root;pwd=;"
```

Testavimui naudoti testinius duomenis. Tikrų slaptažodžių nekelti į GitHub.

### 4.3. Priklausomybių įdiegimas ir projekto kompiliavimas

Projekto pagrindiniame kataloge vykdyti:

```powershell
dotnet restore MiegoPrognozavimoSistema.sln
dotnet build MiegoPrognozavimoSistema.sln --no-restore
```

### 4.4. Programos paleidimas

```powershell
dotnet run --project MiegoPrognozavimoSistema.csproj
```

Taip pat galima atidaryti `MiegoPrognozavimoSistema.sln` su Visual Studio 2022, pasirinkti pagrindinį programos projektą ir paspausti **F5**.

## 5. Testų paleidimas

Visi testai yra atskirame `MiegoPrognozavimoSistema.Tests` projekte.

| Testų tipas | Atvejų skaičius | Kas tikrinama |
| --- | ---: | --- |
| Unit | 43 | Prisijungimo laukų tikrinimas, miego prognozės skaičiavimas ir rekomendacijos tipo parinkimas. |
| Integraciniai | 7 | Naudotojų paieška ir saugojimas, miego įrašų saugojimas ir nuskaitymas, rekomendacijos egzistavimo tikrinimas. |
| Iš viso | 50 | Įprasti testavimo atvejai. |

Unit testams duomenų bazės nereikia. Integraciniams testams reikia veikiančios MySQL duomenų bazės. Testuose naudojami unikalūs naudotojų duomenys, o sukurti įrašai pašalinami po testo.

### Visų testų paleidimas

```powershell
dotnet test MiegoPrognozavimoSistema.sln
```

### Tik Unit testų paleidimas

```powershell
dotnet test MiegoPrognozavimoSistema.sln --filter "FullyQualifiedName~MiegoPrognozavimoSistema.Tests.Unit"
```

### Tik integracinių testų paleidimas

```powershell
dotnet test MiegoPrognozavimoSistema.sln --filter "FullyQualifiedName~MiegoPrognozavimoSistema.Tests.Integraciniai"
```

Testus taip pat galima paleisti Visual Studio meniu **Test → Run All Tests**. Rezultatai rodomi **Test Explorer** lange.

### Kodo padengimas (Code Coverage)

```powershell
dotnet test MiegoPrognozavimoSistema.sln --collect:"XPlat Code Coverage"
```

Ataskaita išsaugoma šiame kataloge:

```text
MiegoPrognozavimoSistema.Tests/TestResults/<vykdymo-id>/coverage.cobertura.xml
```

Ataskaitoje galima matyti, kokią dalį kodo eilučių ir sąlygų patikrino testai. Bendras projekto padengimas apima ir Windows Forms kodą, kuris nėra testuojamas automatiniais UI testais.

## 6. GitHub Actions (CI/CD)

Konfigūracijos failas: [tests.yml](.github/workflows/tests.yml).

Kiekvieną kartą atlikus `git push` arba sukūrus Pull Request, GitHub automatiškai paleidžia testus. Testų nereikia prieš tai paleisti savo kompiuteryje.

GitHub Actions naudoja Windows 2022 aplinką ir atlieka šiuos veiksmus:

1. Atsisiunčia projekto kodą ir paruošia .NET 8.
2. Paleidžia atskirą MySQL serverį (3307 prievadu) ir importuoja SQL failą.
3. Įdiegia priklausomybes ir sukompiliuoja projektą.
4. Paleidžia visus testus ir skaičiuoja kodo padengimą.
5. Jei testai praeina, išsaugo padengimo ataskaitą kaip `code-coverage` artefaktą.

### Testų vykdymo įrodymai

- [GitHub Actions vykdymų istorija ir naujausia būsena](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/workflows/tests.yml).
- [Ankstesnis sėkmingas vykdymas Nr. 3 – Added additional tests_1](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/runs/49504544277), 2026-12-15.
- [Ankstesnis nesėkmingas vykdymas Nr. 5](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/runs/49506537661), 2026-12-15.

Paskutinis GitHub Actions vykdymas buvo nesėkmingas (Failure). Pristatymo metu buvo parodyta, kaip GitHub Actions reaguoja, kai testas nepraeina. Ankstesnio sėkmingo vykdymo nuoroda pateikta aukščiau.

Kodo padengimo ataskaitą galima atsisiųsti pasirinkus **Actions → Automated Tests → sėkmingas vykdymas → Artifacts → code-coverage**.

GitHub Actions skaičiuoja kodo padengimą, tačiau nėra nustatytas minimalus procentas, dėl kurio vykdymas būtų sustabdytas.

Daugiau apie testavimo metodus ir rizikas: [QUALITY_STRATEGY.md](QUALITY_STRATEGY.md).
