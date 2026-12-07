Dit project kan je gebruiken om via WsSharp wwebsocket library. Data te versturen naar onze api.

## BVH streaming testen
Het test project stuurt frames op basis van de standaard BVH file placeholder die in de websocket testomgeving zit. In het geval van een Sample BVH file, zal dat niet overeen komen. Dit is wel aan te passen.  
De placeholder BVH file kan niet geanalyseerd worden omdat dit een aantal joints mist in de hierarchy. Daarom is er een sample file toegevoegd.

1. Zorg dat de API draait
2. Zorg dat de frontend project draait.
3. Zorg dat je een postgres database hebt draaien die de api gebruikt.
5. Ga vervolgens naar de websocket test pagina in het ontwikkelaars gedeelte op de website, deze is ook te vinden op localhost:3000/wstest
7. Druk op de "stuur post voor bvh" knop om een GUID krijgen (in het bovenste log venster)
8. Kopier deze GUID, en plak deze in het testproject bij de variabele: 
```csharp
    Guid guid = Guid.Parse(
            "GUID"
        ); 
```
9. Ga naar de live pagina. Dit is meestal te vinden op localhost:3000/live/GUID
10. Draai vervolgens het test project. Deze zal dan frames versturen naar de API die vervolgens in de player te zien zijn

### Testen met andere BVH files (met analyse)
Via de "stuur post voor bvh"-knop kunnen ook andere (volledige) BVH bestanden (zoals die in 24s1-qsd-server/samples) naar de back-end worden gestuurd.
BVH-bestanden die op deze manier worden gestuurd hebben op dit moment nog geen geen referenties in de database. 
Om dit te verhelpen is het mogelijk om deze toe te voegen in de administratie console van de database.
Voer hiervoor de volgende stappen uit:

1. Kopieer de GUID van het aangemaakte BVH-bestand  
2. Open de administratie console van de database. In dit geval is dat PostgreSQL admin ('pgadmin')  
3. Navigeer naar de tabel 'bvh_data'  
4. Voeg een entry toe en plak de gekopieerde GUID in het guid kolom  
5. Sla op en onthoudt de aangemaakte primaire sleutel (ID)  
6. Navigeer naar de tabel 'game_exercise'  
7. Voeg een entry toe en voer ID's van een al bestaande sessie en game. Dupliceer desnoods een albestaande entry  
8. Wijzig in de nieuwe entry de 'bvh_data_id' naar de zojuist gemaakte primaire sleutel voor 'bvh_data'  
9. Navigeer naar de analyse pagina, deze is te vinden op localhost:3000/analysis/123e4567-e89b-12d3-a456-426614174000  
10. Een analyse zal gemaakt worden en getoond in de scatterplot  