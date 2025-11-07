//Przeanalizuj poniższy fragment kodu i odpowiedz na pytania: 

string nazwaAplikacji = "Sklep Online"; 
int liczbaProduktow = 150; 
double sredniaOcena = 4.7; 
bool czyDostepna = true; 
decimal cenaPodstawowa = 99.99m; 
 
int rabat = 15; 
decimal cenaPoRabacie = cenaPodstawowa - (cenaPodstawowa * rabat / 100); 
 
string komunikat = $"Aplikacja {nazwaAplikacji} ma {liczbaProduktow} produktów."; 
string info = $"Średnia ocena: {sredniaOcena}, cena po rabacie: {cenaPoRabacie}"; 
 
bool czyPolecana = (sredniaOcena >= 4.5) && czyDostepna; 
 

/* Jakie typy danych zostały użyte w kodzie i dlaczego są odpowiednie dla tych zastosowań? 
    * Jakie operatory zostały użyte w linii obliczającej cenaPoRabacie? 
    * Co zostanie wyświetlone w zmiennej komunikat? 
    * Jaka będzie wartość zmiennej czyPolecana i dlaczego? 
    * Dlaczego dla ceny użyto typu decimal zamiast double? 
    1.  
string – użyty dla tekstu (nazwaAplikacji, komunikat, info), bo przechowuje ciągi znaków.
int – użyty dla liczb całkowitych (liczbaProduktow, rabat), bo nie ma części dziesiętnej.
double – użyty dla średniej oceny (sredniaOcena), bo to liczba z częścią dziesiętną.
bool – użyty dla wartości logicznych (czyDostepna, czyPolecana), bo przyjmuje true lub false.
decimal – użyty dla ceny (cenaPodstawowa, cenaPoRabacie), bo daje większą dokładność w obliczeniach pieniężnych.
2.  Operatory które zsotale użyte to odejmowanie , mnożenie   , dzielenie 
3. Zostanie wyświetlone : Sklep Online ma 150 punktów 
4. Będzie średnia 4,7 i będzie true 
5. Ponieważ do double moszna dać tylko liczby zmiennoprzecinkoiwe a tam jeszcze dodane m*/