# Gränsfall i PriceCalculator

## Värden jag testar
- 0 sekunder:
- 59 sekunder:
- 60 sekunder:
- 61 sekunder
- 5760 sekunder:
- 5761 sekunder:
- -1 sekunder:
- -0 sekunder: 

## Varför dem är intressanta
- 0, resa ej påbörjad. Vill testa att priset att låsa upp är 10kr (p1)
- 59, 60 ny minut har ej påbörjat, testa att priset är endast 10kr (upplåsning) + 2.5kr (en minut resa) (p2)
- 61 testar att du debateras efter ny påbörjad minut
- 5760, 5761 testar att vi debaterar 250kr efter 96 minuter, men sedan inget mer.
- -10 testar att PriceCalculator inte tar negativa siffror
- -0, 0 och -0 är samma värde. Kollar att vi testar efter värde och inte kollar att det inte finns ett negativt tecken. Edge case

