# Softwaresikkerhed – eksamensprojekt E26

Analyse og forbedring af softwaresikkerheden i WebGoat.NET.

Applikationen er bevidst sårbar og må kun køre lokalt i Docker.
Original dokumentation for applikationen: readme.md

## Afgrænsning

Projektet analyserer brugstilfældet "Svare på blogindlæg".

Risikovurderingen prioriterede dette misbrugstilfælde højest med risiko 12:
En trusselsaktør kan lægge et svar op, der udfører handlinger hos andre besøgende.

Det er det misbrugstilfælde, implementeringen adresserer.

## Metode

Brugstilfælde → Misbrugstilfælde → Risikovurdering → Trusselsmodellering → Implementering → Verifikation

Artefakterne ligger i docs/ som PNG med draw.io-kilderne ved siden af.
De er vist samlet i docs/README.md i den rækkefølge, metoden følger.

## Implementering

Blogsvar blev gemt uden validering og vist med @Html.Raw(...). Et svar med et
script blev derfor udført i andre besøgendes browser. Det er stored XSS.

Løsningen har tre dele.

1. Domæneprimitiv i WebGoat.NET/Models/BlogResponseText.cs
Invarianter håndhæves i konstruktøren: ikke tom, højst 1000 tegn, ingen kontroltegn.
Objektet kan ikke eksistere i en ugyldig tilstand.

2. Valideringsport i WebGoat.NET/Controllers/BlogController.cs
Reply afviser input, der ikke kan blive til en BlogResponseText.
Kun den validerede værdi gemmes.

3. Output-encoding i WebGoat.NET/Views/Blog/Index.cshtml og
WebGoat.NET/Views/Blog/_BlogEntryPartial.cshtml
@Html.Raw(...) er fjernet. Razor HTML-encoder nu indholdet.

Inputvalidering afviser ugyldige data ved tillidsgrænsen. Output-encoding sikrer,
at gyldig tekst ikke fortolkes som HTML. De løser hver sit problem og erstatter
ikke hinanden.

## Verifikation

Unit-tests ligger i WebGoat.NET.Tests/BlogResponseTextTests.cs og køres med:

```sh
dotnet test
```

De tester, at tom tekst, for lang tekst og kontroltegn afvises, og at almindelig
tekst, linjeskift og tekst der ligner HTML accepteres.

Manuel verifikation af XSS-fixet er dokumenteret i docs/verifikation/

## Kendte fravalg

## Kendte fravalg

Vi har fundet følgende gennem trusselsmodelleringen, men har ikke rettet dem i
dette projekt. Hvert punkt svarer til en række i STRIDE-analysen i docs/README.md

Login er ikke påkrævet for at svare på et blogindlæg (BlogController.cs)
Spoofing. Man kan ikke se, hvem der reelt har skrevet et svar. Vi har ikke rettet
det, fordi det er en beslutning om, hvordan bloggen skal fungere, og ikke en fejl
i koden. Misbrugstilfældet fik desuden kun moderat risiko.

Der logges ikke, hvem der opretter et svar (BlogResponseRepository.cs)
Repudiation. Der gemmes hverken bruger-id eller tidsstempel, så en bruger kan nægte
at have skrevet et svar. Vi har valgt det fra, fordi det ikke hører til det
misbrugstilfælde, vi prioriterede.

Cookie.HttpOnly er sat til false (Startup.cs)
Information Disclosure. Et script på siden kan læse login-cookien og dermed overtage
en brugers session. Vi har ikke ændret det, men det betyder, at vores XSS-fix er det
eneste, der beskytter mod det.

UseDeveloperExceptionPage er altid slået til (Startup.cs)
Information Disclosure. Uventede fejl viser stacktrace og filstier til brugeren.
Single() i BlogEntryRepository.cs udløser det, hvis man beder om et blogindlæg-id,
der ikke findes. Fejlhåndtering er ikke en del af vores afgrænsning.

Der er ingen rate limiting på Reply
Denial of Service. Vi begrænser længden på et svar til 1000 tegn i BlogResponseText,
men ikke hvor mange svar man kan sende. Kun delvist løst.

Der sættes ingen Content-Security-Policy (Startup.cs)
Elevation of Privilege. Output-encoding løser XSS i blogfunktionen, men hvis der
findes XSS et andet sted i applikationen, er der ikke noget til at stoppe scriptet.

At noget står på listen betyder ikke, at vi synes, risikoen er i orden. Vi har
bare ikke nået den.

## Kør applikationen

```sh
docker build --pull --rm -t webgoat.net .
docker run --rm -d -p 127.0.0.1:5000:8080 --name webgoat.net webgoat.net
```

Åbn http://localhost:5000 og stop igen med docker stop webgoat.net

Porten bindes til 127.0.0.1, så applikationen ikke er tilgængelig fra netværket.
