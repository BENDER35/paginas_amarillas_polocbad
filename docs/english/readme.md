# Badajoz Local Police Contact Search Script

## Description
This script searches and retrieves contact data and reference persons from the Badajoz Local Police. Available in two versions:

### .NET Windows Version
- Technology: C# .NET
- Platform: Windows
- Execution: `dotnet run` or compiled Windows application

### Java Linux Version
- Technology: Java
- Platform: Linux/Mac
- Requirement: Java 21 or higher

## Features
- Search on the official Badajoz Local Police website
- Extract address, phone, email and schedule
- Search for reference persons (inspectors, officers)
- Alternative search using search engines
- Results saved in JSON format

## Installation and Use

### .NET Windows Version
1. Ensure .NET 10 is installed
2. Run: `dotnet run` or execute the compiled application
3. Results will be saved in `contacto_policia_badajoz.json`

### Java Linux Version
1. Ensure Java 21 is installed
2. Run: `mvn exec:java` or execute the compiled JAR
3. Results will be saved in `contacto_policia_badajoz.json`

## Badajoz Local Police Contact Information
- **Main Phone**: +34 924 210 206
- **Email**: —
- **Address**: Calle Gaspar Méndez 2, Badajoz
- **Schedule**: Monday-Friday 8:00-15:00
- **Named reference persons**: none published in the official source consulted (no invented data).
- **Fuente**: https://www.aytobadajoz.es/es/ayto/policia-local/tramites

## Script Output
The script generates a `contacto_policia_badajoz.json` file with the following structure:
```json
{
  "source": "URL or data source",
  "address": "Police station address",
  "phone": "Phone number",
  "email": "Email address",
  "schedule": "Opening hours",
  "references": [
    {"name": "Name", "role": "Role", "phone": "Phone"}
  ]
}
```

## Limitations
- The official website structure may change
- The script includes as fallback the verified data published on the official source (no invented data)
- It is recommended to verify information with official sources

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
