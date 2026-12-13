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
- **Teléfono principal**: +34 924 210 206
- **Email**: —
- **Dirección**: Calle Gaspar Méndez 2, Badajoz
- **Horario**: Urgencias: 092 / 112
- **Personas de referencia con nombre**: ninguna publicada en la fuente oficial consultada (sin datos inventados).
- **Fuente**: https://www.aytobadajoz.es/es/ayto/policia-local/tramites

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
- El script incluye como respaldo los datos verificados publicados en la fuente oficial (sin datos inventados)
- Se recomienda verificar la información con fuentes oficiales

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Búsqueda por correo y LinkedIn (v1.1.0, 2026-12-13)

Todas las bases de datos de esta serie aceptan búsqueda por correo electrónico y por cuenta de LinkedIn. Herramienta común sin dependencias:

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` indica el estado de cada correo (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contiene la página corporativa verificada cuando existe. Detalle por repositorio: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
