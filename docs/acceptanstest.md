# Acceptanstest för CityBike
 
## US1 Registrera konto
 
Scenario: Kund registerar sig med giltiga uppgifter
  Given Kunden har giltig email och är över 18
  When Kunden sätter in deras uppgifter korrekt
  Then Kundens konto skapas
Spårbarhet: US1
Nivå om det automatiseras: enhetstest

Scenario: Kunden skriver in ogiltiga uppgiften
  Given Kunden vill skapa ett konto
  When Kunden sätter in inkorrekt formaterade uppgifter
  Then Konto registrering nekas
Spårbarhet: US1
Nivå om det automatiseras: enhetstest


## US2 Boka och låsa upp

Scenario: Boka en cykel som redan är bokad
  Given cykel 12 har status Booked
  When kunden försöker boka cykel 12
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas
Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

Scenario: Boka en cykel som är ledig leder endast till en upplåsning
  Given cykel 12 har status Available
  When Kunden försöker boka cykel 12
  Then Upplåsning sker endast en gång
Spårbarhet: US2, B1
Nivå om det automatiseras: enhetstest


## US3 Se Priset

Scenario: Vid avslutad resa kollas priset av resan
  Given Det har varit en resa
  When Resan avställs
  Then Skärm visas med priset av resan
Spårbarhet: US3, S1
Nivå om det automatiseras: Acceptanstest

Scenario: Vid lång resa debateras inte kunden över 250 kr
  Given Resan är över 96 minuter lång
  When Resan avställs
  Then Debiterade priset överstiger inte 250kr
Spårbarhet: US3, P3
Nivå om det automatiseras: Enhetstest


## US4 Få kvitto

Scenario: Kvitto skickas till kund som har rätt till rabatt
  Given Kund är student, Pensionär eller personal
  When Kvitto skickas till deras email
  Then Kvittot innehåller deras rabatt
Spårbarhet: US4
Nivå om det automatiseras: Enhetstest

Scenario: Kvitto skickas till kund utan rätt till rabbat
  Given Kund är inte student, pensionär eller personal
  When Kvittot innehåller rabattpris
  Then Kasta ett fel som loggas
Spårbarhet: US4
Nivå om det automatiseras: Integrationstest


## US5 Underhåll av cykel

Scenario: Cykel underhålls av personal
  Given Cykel 12 har status maintinence
  When Kund försöker boka cykel 12
  Then Neka bokning
Spårbarhet: US5
Nivå om det automatiseras: Enhetstest

Scenario: Cykel har underhållts av personal, men är nu ledig
  Given Cykel 12 har inte status maintinence, utan Available
  When Kund försöker boka cykel 12
  Then Cykelbokning lyckas
Spårbarhet: US5, B1
Nivå om det automatiseras: Enhetstest


## US6 Skydd av kunduppgifter

Scenario: Någon utan admin nyckel kan inte /api/admin/* anropas
  Given Ingen admin nyckel
  When Api anrop
  Then 403 error
Spårbarhet: US6
Nivå om det automatiseras: Enhetstest

Scenario: Någon med admin nyckel kan anropa /api/admin/*
  Given Admin nyckel has
  When Api anrop
  Then 200 ok
Spårbarhet: US6
Nivå om det automatiseras: Enhetstest
