# Badajoz Lege Zerrenda Bilaketa Script

## Deskribapen Saita
Honek Badajoz Local Polizearen Kontaktuen Data eta Azken Orrialde Erabakiaren bilatu eta amaitzeko scripta da. Ordezketarako dos alike dago:

### .NET Windows Versiona
- Teknologia: C# .NET
- Plataforma: Windows
- Erakustea: `dotnet run` edo kompilatutako Windows aplikazioa

### Java Linux Versiona
- Teknologia: Java
- Plataforma: Linux/Mac
- Sarritasun: Java 21 edo diguetartea

## Egiaztapenak
- Oficialako Badajoz Local Polize webgatik bilbai
- Direkzioa, telefonoa, mail eta ordua aztertzea
- Azken orrialdeko gaztelerako osobaak bilatu (inspektoreak, officers)
- Bilbao-bilbeltik bilbidea erabiliz bilbai
- emaitzak JSON formatuan gordetzeko

## Paso eta Hasieraketapen

### .NET Windows Versiona
1. .NET 10-a irteera MUSTARITZATZAT
2. Erakustea: `dotnet run` edo kompilatutako Windows aplikazioa indize
3. emaitzaak `contacto_policia_badajoz.json` batean gordetzeko

### Java Linux Versiona
1. Java 21-a irteera MUSTARITZATZAT
2. `mvn exec:java`-run edo kompilatutako JAR aplikazioa indize
3. emaitzaak `contacto_policia_badajoz.json` batean gordetzeko

## Badajoz Local Polize Kontakto Data
- **Telefono Lospertua**: +34 924 210 206
- **Mail**: —
- **Dirua**: Calle Gaspar Méndez 2, Badajoz
- **Ordua**: Urgencias: 092 / 112
- **Izena duten erreferentziazko pertsonak**: iturri ofizialean ez dago argitaraturik (asmatutako daturik gabe).
- **Fuente**: https://www.aytobadajoz.es/es/ayto/policia-local/tramites

## Script Emaitza
Scripta `contacto_policia_badajoz.json` izeneko fitxategia sortzen du hau denez array:
```json
{
  "source": "Dataren URL edo buruz",
  "address": "Polizearen hutsik dirua",
  "phone": "Zenezko zenbakia",
  "email": "Mail kantitatea",
  "schedule": "Aldarapen orduak",
  "references": [
    {"name": "Izena", "role": "Tasamena", "phone": "Zenbaki telefonoa"}
  ]
}
```

## Limitazioak
- Ofizial web-gileen aldaketak posibleak dira
- Script fallback data izateko inkluye funtseya
- Ofizial buruz informazioak verifikatu sasi

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
