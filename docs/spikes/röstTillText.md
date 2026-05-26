# Undersökning: Röst till text-funktioner (Issue #15)

## Bakgrund
Syftet med denna spike är att ta fram underlag för hur implementering av Röst-till-text-funktion kan ske.
Vad är rimligt inom projektets tidsram? Går det att ha en röstinspelningsfunktion på webbsidan som sedan 
konverterar filen och laddar upp den till det alternativ vi undersökt i spike Issue #14 Hur lagras filer?.

# 1. Använda Web Speech API (WSA)
WSA har två delar - en text till tal-funktion (SpeechSynthesis) och en asynkron taligenkänning 
(SpeechRecognition). Utifrån uppdraget fokuserar denna sammanställning på SpeechRecognition. Det består av ett
interface vilket kan användas för att skapa ett SpeechRecognition-objekt. Detta innehåller ett gäng event handlers som 
känner av om enhetens mikrofon tar upp ljud alternativt om det finns ljud i ett ljudspår. Det går att specificera om 
SpeechRecognition kan använda en service som finns på användarens plattform (default) eller om den ska jobba lokalt i 
webbläsaren. (1). Det funkar både för att plocka upp enstaka ord och längre talsekvenser (2).

## Språkstöd för Web Speech API (WSA)
Om WSA används är den beroende av webbläsarens språk för att ha stöd för svenska.

## Säkerhet
Användare måste aktivt godkänna att de ska påbörja tal-till-text (2) och det måste tydlig indikeras att funktionen
är igång på sidan (t ex genom färg på mikrofonikon). Det finns alltid risk att tal som innehåller känslig information kan 
överhöras av andra vid tal-till-text, men det är samtidigt också användarens ansvar att avgöra när hen använder tjänsten.

## Flöde
Interface används och metoder som start(), start(MediaStreamTrack audioTrack), stop(), abort() kan användas. 
Install(SpeechRecognitionOptions options) försöker ladda ner taligenkänning för alla språk i options.langs . För detaljerad
information om hur WSA kan installeras och användas, se 2.

# 2. Azure Speech Services (ASS)
Passar bra för .NET men kräver mer implementation mot backend än WSA (3). Har stöd för direkt tal men även för redan 
inspelade ljudfiler. 

## Flöde
Angular --> ljudstream --> Azure Speech SDK --> realtidstext tillbaka --> Angular renderar text (live om SignalR-stöd finns).

## Video för hur det funkar
https://youtu.be/qD_ROMiOaDw?si=7b1TiDzn8ZtdpS6h - demo
https://youtu.be/oGrVJQ69tJo?si=0bXL1YpoSRKVl5JS - speech overview

# 3. OpenAI Whisper (OAW)
Kan också transkribera tal till text. API som har stöd för att omvandla till json, text mm (4). Passar bäst för 
kortare kommentarer men har fördelar i form av kvalitet (dialekter, brusreducering, träffsäkerhet). Kan användas antingen
genom att köras via OpenAI API eller att köra Whisper själv via open source (5).

## Flöde
Angular --> spelar in ljud --> upload till OpenAI --> får transkriberad text tillbaka --> Angular renderar text

# 4. Andra tjänster
Det finns ett gäng ytterligare tjänster men ovanstående verkar vara de vanligaste och inom ramen för spike har jag därför 
inte tagit med mer ovanliga lösningar.

# Avvägningar mellan metoder
| Teknik | Fördelar                                                                                                                                                                                                                    | Nackdelar                                                                                                                                                                                                                       |
| ------ |-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| WSA    | Inbyggd funktion i browsern, Fungerar direkt i frontend utan att behöva involvera Backend (Angular --> SpeechRecognition API --> text renderas live, Passar för enkel diktering - snabba kommentarer passar in här! Gratis. | Mindre bra för mer avancerat språk, Används oftare till MVPs än i riktig produktion. Säkerhet? Stöd varierar mellan webbläsare                                                                                                  |
| ASS    | Kan översätta direkt tal eller redan inspelade ljudfiler till text. Mer "riktig" produktionslösning. Byggt för .NET. Stabilt med bra SDK:er.                                                                                | Kräver användning av Azure. Behöver samverka med backend. Kostnad tillkommer (ofta via antal tecken eller transkriberad tid). Finns gratisnivå med begränsning.                                                                 |       
| OAW    | Verkar mestadels hålla god kvalitet. Anpassat för korta kommentarer. Enkelt att implementera.                                                                                                                               | Kan ge edge-cases där den "hallucinerar text" - inte bra om användaren ska "klipp-och klistra" mellan app och Credding. Kostnad per använd minut ljud om körs via OpenAI API. MYCKET jobb att implementera open source Whisper. |
    
# Källor:
1. Mdn: https://developer.mozilla.org/en-US/docs/Web/API/Web_Speech_API
2. W3C Community Group Draft Report: https://webaudio.github.io/web-speech-api/
3. Microsoft Learn: https://learn.microsoft.com/en-gb/azure/ai-services/speech-service/overview
4. OpenAI: https://developers.openai.com/api/docs/guides/speech-to-text
5. Whisper open source: https://github.com/openai/whisper?utm_source=chatgpt.com