# Scriptu de Búsqueda de Datos de Contacto - Policía Local de Badajoz

## Descripción
Est'o script busca y recupera los datos de contactu y les persones de referencies de la Policía Local de Badajoz. Está disponibles en dos versionases:

### Versión Windows (.NET)
- Tecnoloxía: C# .NET
- Plataforma: Windows
- E axeición: `dotnet run` o aplicaición compilada

### Versión Linux (Java)
- Tecnoloxía: Java
- Plataforma: Linux/Mac
- Requisito: Java 21 o posterior

## Funcionalidaes
- Búsqueda na la página oficial de la Policía Local de Badajoz
- Extraición de direición, teléfonu, e-mail y horaḷḷu
- Búsqueda de persones de referencies (inspectores, officers)
- Búsqueda alternativá usa motores de búsqueda
- Resultancia guardada en formatu JSON

## Instalación y Uso

### Versión Windows (.NET)
1. Asigurar na tener .NET 10 instaláu
2. E axeición: `dotnet run` o axeiciónu compilada
3. Resultancia `contacto_policia_badajoz.json` n'arxivu

### Versión Linux (Java)
1. Asigurar na tener Java 21 instaláu
2. E axeición: `mvn exec:java` o aplicaición compilada JAR
3. Resultancia `contacto_policia_badajoz.json` n'arxivu

## Datos de Contacto de la Policía Local de Badajoz
- **Teléfonu Lospertu**: +34 924 210 206
- **E-mail**: —
- **Direición**: Calle Gaspar Méndez 2, Badajoz
- **Horaḷḷu**: Urgencias: 092 / 112
- **Persones de referencia con nome**: nenguna publicada na fonte oficial consultada (ensin datos inventaos).
- **Fuente**: https://www.aytobadajoz.es/es/ayto/policia-local/tramites

## Resultancia del Script
El script xenera un arquivu `contacto_policia_badajoz.json` con estiructura:
```json
{
  "source": "URL o orígen de los datos",
  "address": "Dirección de la policía",
  "phone": "Númeru de teléfonu",
  "email": "Direición de e-mail",
  "schedule": "HoraḷḤlu de atención",
  "references": [
    {"name": "Nome", "role": "Rol", "phone": "Teléfonu"}
  ]
}
```

## Limitaciones
- La web oficial puede tener cambéu na su estructuración
- El script inclúe datos de.respaldu pa garANTÍA de funcionalesidá
- Ye recomendable verificar la información con fonts oficiliaes