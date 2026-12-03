# Artefakter

Projektets artefakter i den rækkefølge, metoden følger.
Diagrammerne er eksporteret som PNG. Kilderne ligger som .drawio-filer ved siden af
og kan åbnes og redigeres i draw.io.

## Domænemodel

Domænets begreber, relationer, multipliciteter og invarianter.

![Domænemodel](domaenemodel.png)

## Brugstilfælde og misbrugstilfælde

Aktører, brugstilfælde og tilhørende misbrugstilfælde for applikationen.

![Brugstilfælde og misbrugstilfælde](brugstilfaelde-og-misbrugstilfaelde.png)

## Afgive ordre

Brugstilfældet "Afgive ordre" med misbrugstilfælde, sikkerhedsmål og risikovurdering.

![Afgive ordre](afgive-ordre.png)

## Svare på blogindlæg

Det analyserede brugstilfælde. Sporbarheden er delt op i ét artefakt per trin.

### Misbrugstilfælde

Brugstilfældet og de tre misbrugstilfælde, udarbejdet udførligt med trusselsaktør,
forudsætninger, forløb og konsekvens. Herunder de mulige sikkerhedsmål.

![Misbrugstilfælde](svare-paa-blogindlaeg-misbrugstilfaelde.png)

### Risikovurdering

Sandsynligheds- og konsekvensskala med definitioner, vurdering af de tre
misbrugstilfælde, risikomatrix og prioritering.

![Risikovurdering](svare-paa-blogindlaeg-risikovurdering.png)

### Trusselsmodellering

Komponenter, dataflows og tillidsgrænser for blogfunktionen.

![Trusselsmodellering](svare-paa-blogindlaeg-trusselsmodellering.png)
![Trusselsmodellering flow](svare-paa-blogindlaeg-trusselsmodellering-flow.png)

### STRIDE

STRIDE-analyse af de seks kategorier med mulige tekniske trusler og kontroller.

![STRIDE](svare-paa-blogindlaeg-stride.png)

## Verifikation

Dokumentation af den manuelle verifikation af XSS-fixet ligger i verifikation/
