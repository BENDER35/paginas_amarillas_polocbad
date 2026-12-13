# Verificación email + LinkedIn — paginas_amarillas_polocbad (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `(ninguno verificado)`
- Filas con LinkedIn tras la actualización: 0
- Correos con MX correcto en esta pasada: 0
- Correos importados desde enviados.json: 0

## Ficheros de datos

- JSON `dotnet/contacto_policia_badajoz.json` (simple)
- JSON `java/contacto_policia_badajoz.json` (simple)
- JSON `polocbar/guardia_civil/contacto_policia_bar.json` (simple)
- JSON `polocbar/policia_local/contacto_policia_bar.json` (simple)
- JSON `polocbar/policia_nacional/contacto_policia_bar.json` (simple)
- JSON `polocmad/guardia_civil/contacto_policia_mad.json` (simple)
- JSON `polocmad/policia_local/contacto_policia_mad.json` (simple)
- JSON `polocmad/policia_nacional/contacto_policia_mad.json` (simple)
- JSON `polocsev/guardia_civil/contacto_policia_sev.json` (simple)
- JSON `polocsev/policia_local/contacto_policia_sev.json` (simple)
- JSON `polocsev/policia_nacional/contacto_policia_sev.json` (simple)
- JSON `polocval/guardia_civil/contacto_policia_val.json` (simple)
- JSON `polocval/policia_local/contacto_policia_val.json` (simple)
- JSON `polocval/policia_nacional/contacto_policia_val.json` (simple)
- JSON `poloczar/guardia_civil/contacto_policia_zar.json` (simple)
- JSON `poloczar/policia_local/contacto_policia_zar.json` (simple)
- JSON `poloczar/policia_nacional/contacto_policia_zar.json` (simple)

## Idiomas de documentación

- es: `docs/spanish/readme.md`
- en: `docs/english/readme.md`
- eu: `docs/basque/readme.md`
- ast: `docs/bable/readme.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
