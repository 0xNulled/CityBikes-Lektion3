# Kontrollfrågor

## Varför skriver du förväntat värde från kravet i stället för från vad koden returnerar?

För vi vill testa att koden returnerar värdet vi förväntar från den. Vi vet vad den borde ge tillbaka men vi försöker testa om den faktiskt ger det värde vi förväntar


## Varför ska ett test bara ha en Act-del, och vad händer med felsökningen om det har två?

Något kan gå fel mellan de två Act-delarna. Den ena kan störa den andra och nu testar du inte längre det isolerade funktionaliteten


## Vad hade hänt om du hade skrivit 12,50 som förväntat värde i steg 3?

Vi hade testat för något som inte ska vara enligt speccen, och om det inte märks nu kunde det ha ledit till förvirring senare när någon märker det. 


https://github.com/0xNulled/CityBikes-Lektion3

# Övning 2

## Varför är 60 och 61 sekunder bättre testvärden än 30 och 90?

Eftersom dem är gränsvärden mellan sista sekunden av en minut och första sekunden på en ny påbörjad minut. 30 och 90 är mitt innuti

## Vad skiljer ett gränsvärde från ett vanligt värde i en ekvivalensklass?

Ett gränsvärde är ett värde på en gräns av det vi testar. tillexempel gräns mellan en gammal minut och en ny minut. 

## Hur kan ett test som är grönt ändå inte skydda mot fel? Ge ett exempel från PriceCalculator.

Om testet inte testar beteendet (har något som är alltid sant) eller är inkorrekt implementerat har du grönt men inget testas
