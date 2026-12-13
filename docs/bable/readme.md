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

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
