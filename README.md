# Miego trukmės prognozavimo informacinė sistema

## 1. Projekto aprašymas

Miego trukmės prognozavimo informacinė sistema.

C# kalba sukurta Windows Forms darbalaukio programa, skirta miego ir su juo susijusių kasdienės veiklos duomenų registravimui, 
miego trukmės prognozavimui bei rekomendacijų generavimui.

Naudotojas gali užsiregistruoti, prisijungti, įvesti miego ir dienos duomenis, peržiūrėti miego istoriją, gauti apskaičiuotą miego trukmės prognozę,
bei rekomendacijas. Prognozė apskaičiuojama taikant programoje aprašytas taisykles, atsižvelgiant į miego kokybės, dienos veiklos, mitybos, streso, 
sveikatos ir aplinkos rodiklius.

### Projekto autorius ir atsakomybės

Matas Remeika: programos kūrimas, duomenų bazės paruošimas, testų projektavimas ir realizavimas.

Projektas atliktas individualiai.

## 2. Naudojamos technologijos ir reikalavimai

| Technologija / įrankis | Versija arba paskirtis |
| --- | --- |
| Windows | Windows 10 / 11 |
| Visual Studio | 2022 (17.14), su .NET desktop development komponentais |
| .NET | Tikslinė programos platforma: .NET 8 (`net8.0-windows`); rekomenduojamas .NET 8 SDK |
| C# / Windows Forms | Darbalaukio programa ir grafinė naudotojo sąsaja |
| WampServer | 3.0.6 – vietinė duomenų bazės aplinka, naudota kuriant projektą |
| MySQL | 5.7.14 – vietinė duomenų bazė WampServer aplinkoje |
| MySql.Data | 9.7.0 – C# prisijungimas prie MySQL |
| xUnit | 2.5.3 – vienetų ir integraciniai testai |
| xunit.runner.visualstudio | 2.5.3 – testų vykdymas Visual Studio aplinkoje |
| Microsoft.NET.Test.Sdk | 17.8.0 |
| coverlet.collector | 6.0.0 – kodo padengimo rinkimas |
| Git / GitHub Actions | Versijų kontrolė ir automatinis testų vykdymas |

Vietinėje aplinkoje WampServer naudojamas MySQL tarnybai paleisti ir duomenų bazei administruoti per phpMyAdmin. 
Programa nėra interneto svetainė, ji tiesiogiai jungiasi prie MySQL, todėl Apache ir PHP programos veikimui nėra būtini.

## 3. Projekto struktūra

```text
MiegoPrognozavimoSistema/
├── .github/workflows/tests.yml        # GitHub Actions konfigūracija
├── Database/                         # SQL duomenų bazė ir prisijungimas
├── Forms/                            # Windows Forms naudotojo sąsaja
├── Models/                           # Duomenų modeliai
├── Repositories/                     # Duomenų bazės užklausos
├── Services/                         # Programos verslo logika
├── MiegoPrognozavimoSistema.Tests/
│   ├── Unit/                         # Vienetų testai
│   └── Integraciniai/                 # Integraciniai testai
├── MiegoPrognozavimoSistema.csproj
├── MiegoPrognozavimoSistema.sln
└── README.md
```

## 4. Projekto paruošimas ir paleidimas

### 4.1. Projekto atsisiuntimas

Turint prieigą prie GitHub saugyklos, PowerShell terminale vykdyti:

```powershell
git clone https://github.com/Malunas47/MiegoPrognozavimoSistema.git
cd MiegoPrognozavimoSistema
```

Jeigu projektas jau atsisiųstas, pakanka atsidaryti jo šakninį katalogą.

### 4.2. Duomenų bazės paruošimas naudojant WampServer

1. Paleisti WampServer ir palaukti, kol bus paleista MySQL tarnyba.
2. Atsidaryti phpMyAdmin (įprastai `http://localhost/phpmyadmin/`).
3. Pasirinkti **Import** ir įkelti projekto SQL failą:
   `Database/miego_trumes_prognozavimo_informacine_sistema.sql`.
4. Įsitikinti, kad sukurta duomenų bazė `miego_trumes_prognozavimo_informacine_sistema` su reikalingomis lentelėmis ir pradiniais duomenimis.

SQL skriptas pats sukuria duomenų bazę ir importuoja lenteles. Jei naudojamas originalus SQL failas, importui galima pasirinkti `latin1` koduotę, kaip ir CI aplinkoje.

Pagal numatytąją konfigūraciją programa jungiasi prie vietinio MySQL serverio:

| Parametras | Reikšmė |
| --- | --- |
| Serveris | localhost |
| Prievadas | 3306 (numatytasis MySQL) |
| Duomenų bazė | miego_trumes_prognozavimo_informacine_sistema |
| Naudotojas | root (vietinė kūrimo aplinka) |

Numatytoji projekto konfigūracija skirta lokaliai WAMP aplinkai su tuščiu `root` slaptažodžiu. Jeigu naudojamas kitas naudotojas, prievadas arba slaptažodis, 
prisijungimo eilutę galima nustatyti aplinkos kintamuoju `MIEGO_DB_CONNECTION`, nekeičiant programos kodo. Naudoti savo testinės duomenų bazės duomenis, o 
tikrų slaptažodžių nekelti į GitHub.

### 4.3. Priklausomybių įdiegimas ir kompiliavimas

Projekto šakniniame kataloge vykdyti:

```powershell
dotnet restore MiegoPrognozavimoSistema.sln
dotnet build MiegoPrognozavimoSistema.sln --no-restore
```

### 4.4. Programos paleidimas

```powershell
dotnet run --project MiegoPrognozavimoSistema.csproj
```

Alternatyviai atidaryti `MiegoPrognozavimoSistema.sln` su Visual Studio 2022, nustatyti `MiegoPrognozavimoSistema` 
kaip paleidžiamą projektą ir paspausti **F5**. Atsidarius prisijungimo langui galima pasirinkti registraciją ir susikurti naudotoją.

## 5. Automatinių testų vykdymas

Testai yra atskirame `MiegoPrognozavimoSistema.Tests` projekte. Testuose naudojama Arrange–Act–Assert (AAA) struktūra, tikrinami teigiami, neigiami ir ribinių reikšmių scenarijai.

### Testų tipai

| Testų tipas | Tikrinamos dalys |
| --- | --- |
| Unit testai (43 testavimo atvejai) | Prisijungimo įvesties patikrinimas, miego prognozės skaičiavimas, rekomendacijų generavimas. |
| Integraciniai testai (4 testai) | Naudotojo paieška, egzistavimo patikrinimas, išsaugojimas MySQL duomenų bazėje. |

Integraciniams testams reikalinga veikianti MySQL duomenų bazė. Testai naudoja unikalius testinių naudotojų duomenis, 
o sukurti įrašai pašalinami po testo. Rekomenduojama naudoti tik testinius duomenis.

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

Testus taip pat galima paleisti naudojant Visual Studio meniu **Test → Run All Tests** ir stebėti rezultatus **Test Explorer** lange.

### Kodo padengimo (Code Coverage) ataskaita

```powershell
dotnet test MiegoPrognozavimoSistema.sln --collect:"XPlat Code Coverage"
```

Ataskaita išsaugoma Cobertura XML formatu testų projekto kataloge:

```text
MiegoPrognozavimoSistema.Tests/TestResults/<vykdymo-id>/coverage.cobertura.xml
```

Ataskaitoje pateikiamas eilučių ir sąlygų šakų padengimas. Bendras projekto padengimas apima ir Windows Forms bei automatiškai
generuojamus failus, todėl svarbu atskirai vertinti verslo logikos klasių padengimą.

## 6. CI/CD automatizacija (GitHub Actions)

Automatizacijos konfigūracija: [tests.yml](.github/workflows/tests.yml).

Automatinis vykdymas inicijuojamas po kiekvieno `git push` ir `pull_request` įvykio. Vykdymas atliekamas GitHub serveryje nepriklausomai nuo to, ar testai prieš tai paleisti lokaliai.

GitHub Actions naudoja `windows-2022` aplinką, kurioje:

1. Atsisiunčiamas projekto kodas.
2. Paruošiamas .NET 8 SDK.
3. Inicializuojamas atskiras MySQL serveris `3307` prievadu ir importuojamas SQL skriptas. Vietinis WampServer tam nereikalingas.
4. Atkuriamos priklausomybės (`dotnet restore`).
5. Kompiliuojamas projektas (`dotnet build --no-restore`).
6. Vykdomi visi testai ir renkamas kodo padengimas (`dotnet test --no-build --collect:"XPlat Code Coverage"`).
7. Sėkmingo vykdymo atveju kodo padengimo ataskaita išsaugoma GitHub Actions artefakte `code-coverage`.

### Vykdymo rezultatų įrodymai

- [Naujausio vykdymo būsena ir istorija](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/workflows/tests.yml) – aktualus rezultatas taip pat rodomas puslapio viršuje esančiame būsenos ženklelyje.
- [Sėkmingas vykdymas Nr. 3 – Added additional tests_1](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/runs/49504544277), 2026-12-15 – visi testai sėkmingai įvykdyti.
- [Nesėkmingas demonstracinis vykdymas Nr. 5 – Blogas testas](https://github.com/Malunas47/MiegoPrognozavimoSistema/actions/runs/49506537661), 2026-12-15 – CI aptiko tyčia nesėkmingą Unit testą.

Demonstracijos metu prognozės teste tikėtinas rezultatas buvo 481 min., nors programa grąžino 480 min. Dėl to CI vykdymas gavo `Failure` būseną. Po demonstracijos klaidingas testas užkomentuotas (commit `6cd01c0`), o originalus teisingas testas paliktas.

CI skaičiuoja kodo padengimą, tačiau netaiko privalomo minimalaus padengimo slenksčio. Nesėkmingas testas sustabdo sėkmingą vykdymą; padengimo procentas vertinamas pagal sugeneruotą ataskaitą.

Norint atsisiųsti ataskaitą, GitHub pasirinkti **Actions → Automated Tests → sėkmingas vykdymas → Artifacts → code-coverage**.
