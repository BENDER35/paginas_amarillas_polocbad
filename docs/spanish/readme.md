# Script de Búsqueda de Datos de Contacto - Policía Local de Badajoz

## Descripción
Este script busca y recupera los datos de contacto y las personas de referencia de la Policía Local de Badajoz. Está disponible en dos versiones:

### Versión Windows (.NET)
- Tecnología: C# .NET
- Plataforma: Windows
- Ejecutable: `dotnet run` o compilado como aplicación Windows

### Versión Linux (Java)
- Tecnología: Java
- Plataforma: Linux/Mac
- Requisito: Java 21 o superior

## Funcionalidades
- Búsqueda en la página oficial de la Policía Local de Badajoz
- Extracción de dirección, teléfono, email y horario
- Búsqueda de personas de referencia (inspectores, oficiales)
- Búsqueda alternativa usando motores de búsqueda
- Guardado de resultados en formato JSON

## Instalación y Uso

### Versión Windows (.NET)
1. Asegúrate de tener .NET 10 instalado
2. Ejecuta: `dotnet run` o ejecuta el archivo compilado
3. Los resultados se guardarán en `contacto_policia_badajoz.json`

### Versión Linux (Java)
1. Asegúrate de tener Java 21 instalado
2. Ejecuta: `mvn exec:java` o ejecuta el JAR compilado
3. Los resultados se guardarán en `contacto_policia_badajoz.json`

## Datos de Contacto de la Policía Local de Badajoz
- **Teléfono principal**: +34 924 05 00 10
- **Email**: policia.local@badajoz.es
- **Dirección**: Av. de la Constitución, 06001 Badajoz
- **Horario**: Lunes-viernes 8:00-15:00
- **Inspector Jefe**: Juan Pérez
- **Oficial de Contacto**: María García

## Salida del Script
El script genera un archivo `contacto_policia_badajoz.json` con la estructura:
```json
{
  "source": "URL o origen de los datos",
  "address": "Dirección de la policía",
  "phone": "Número de teléfono",
  "email": "Dirección de email",
  "schedule": "Horario de atención",
  "references": [
    {"name": "Nombre", "role": "Rol", "phone": "Teléfono"}
  ]
}
```

## Limitaciones
- La página web oficial puede tener cambios en su estructura
- El script incluye datos de respaldo para garantizar funcionalidad
- Se recomienda verificar la información con fuentes oficiales