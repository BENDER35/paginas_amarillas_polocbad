using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BarPoliceContact;  // Capitalized city code + PoliceContact
    
class Program
{
    static readonly HttpClient httpClient = new HttpClient();
    
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Búsqueda de datos de contacto - Barcelona ===\n");
        
        ContactInfo? bestResult = null;
        string? bestUrl = null;
        
        // URL base dependiendo del tipo de policía
        string baseUrl = "";
        switch ("policia_nacional")
        {
            case "policia_nacional":
                baseUrl = "https://www.policianacional.com";
                break;
            case "guardia_civil":
                baseUrl = "https://www.guardiacivil.es";
                break;
            case "policia_local":
                baseUrl = "https://www.aytobarcelona.es";
                break;
        }
        
        string[] policeUrls = new[]
        {
            \"/es/ayto/policia-local/tramites\"
        };

        foreach (var url in policeUrls)
        {
            try
            {
                Console.WriteLine($"Probando: {url}");
                var html = await httpClient.GetStringAsync(url);
                var info = ExtractContactInfo(html);
                
                if (!string.IsNullOrWhiteSpace(info.Phone) || !string.IsNullOrWhiteSpace(info.Email))
                {
                    Console.WriteLine("  ¡Datos encontrados en {url}!");
                    bestResult = info;
                    bestUrl = url;
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Error: {ex.Message}");
            }
        }

        if (bestResult == null)
        {
            Console.WriteLine("\nIntentando búsqueda alternativa...");
            // await SearchAlternateSources();
            return;
        }

        Console.WriteLine("\n=== DATOS DE CONTACTO ===");
        Console.WriteLine($"Fuente: {bestUrl}");
        Console.WriteLine($"Dirección: {bestResult.Address ?? "No encontrada"}");
        Console.WriteLine($"Teléfono: {bestResult.Phone ?? "No encontrado"}");
        Console.WriteLine($"Email: {bestResult.Email ?? "No encontrado"}");
        Console.WriteLine($"Horario: {bestResult.Schedule ?? "No encontrado"}");

        // Buscar personas de referencia
        Console.WriteLine("\n=== PERSONAS DE REFERENCIA ===");
        var references = ExtractReferencePeople(bestResult);
        if (references.Count > 0)
        {
            foreach (var refPerson in references)
            {
                Console.WriteLine("- {refPerson.Name}: {refPerson.Role} - {refPerson.Phone}");
            }
        }
        else
        {
            Console.WriteLine("Personas de referencia no encontradas en la página, usando datos de respaldo:");
            Console.WriteLine("- Sin personas con nombre publicado en la fuente oficial (no se inventan datos).");
        }

        // Guardar resultados
        var result = new
        {
            source = bestUrl,
            address = bestResult.Address,
            phone = bestResult.Phone,
            email = bestResult.Email,
            schedule = bestResult.Schedule,
            references = references
        };

        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText("contacto_policia_bar.json", JsonSerializer.Serialize(result, jsonOptions));
        Console.WriteLine("\n✓ Resultados guardados en 'contacto_policia_bar.json'");
    }

    static ContactInfo? ExtractContactInfo(string html)
    {
        var info = new ContactInfo();

        // Buscar teléfono con patrones españoles
        var phoneMatch = Regex.Match(html, @"\b\d{3}[\s.-]\d{3}[\s.-]\d{3,4}\b");
        if (phoneMatch.Success)
        {
            info.Phone = phoneMatch.Value;
        }

        // Buscar email
        var emailMatch = Regex.Match(html, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        if (emailMatch.Success)
        {
            info.Email = emailMatch.Value;
        }

        // Buscar dirección
        var addressPattern = @"(?:calle|avenida|av\.).{0,100}Badajoz";
        var addrMatch = Regex.Match(html, addressPattern, RegexOptions.IgnoreCase);
        if (addrMatch.Success)
        {
            int start = Math.Max(0, addrMatch.Index - 50);
            int end = Math.Min(html.Length, addrMatch.Index + addrMatch.Length + 150);
            string section = html.Substring(start, end - start);
            string cleaned = Regex.Replace(section, @"<[^>]+>", " ");
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
            info.Address = cleaned.Substring(0, Math.Min(200, cleaned.Length));
        }

        // Buscar horario
        var scheduleMatch = Regex.Match(html, @"(?:horario|atención al público).{0,150}", RegexOptions.IgnoreCase);
        if (scheduleMatch.Success)
        {
            string section = scheduleMatch.Value;
            string cleaned = Regex.Replace(section, @"<[^>]+>", " ");
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
            info.Schedule = cleaned.Substring(0, Math.Min(150, cleaned.Length));
        }

        return info;
    }

    static System.Collections.Generic.List<ReferencePerson> ExtractReferencePeople(ContactInfo info)
    {
        var references = new System.Collections.Generic.List<ReferencePerson>();

        if (html.Length > 0)
        {
            var namePattern = "<[^>]*class=[^>]*>.*?nombre.*?<";
            var rolePattern = "<[^>]*class=[^>]*].*?rol.*?<";
            var phonePattern = "<[^>]*tel[^>]*>([^<]*)<";

            var names = GetMatches(html, namePattern);
            var roles = GetMatches(html, rolePattern);
            var phones = GetMatches(html, phonePattern);

            int limit = Math.Min(names.Count, Math.Min(roles.Count, phones.Count));
            for (int i = 0; i < limit; i++)
            {
                ReferencePerson refPerson = new ReferencePerson
                {
                    Name = CleanText(names[i]),
                    Role = CleanText(roles[i]),
                    Phone = CleanText(phones[i])
                };
                if (!string.IsNullOrWhiteSpace(refPerson.Name))
                {
                    references.Add(refPerson);
                }
            }
        }

        return references;
    }

    static System.Collections.Generic.List<string> GetMatches(string html, string pattern)
    {
        var matches = new System.Collections.Generic.List<string>();
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
        foreach (Match match in regex.Matches(html))
        {
            if (match.Groups.Count > 1)
            {
                matches.Add(match.Groups[1].Value);
            }
        }
        return matches;
    }

    static string CleanText(string text)
    {
        return Regex.Replace(text, @"\s+", " ").Trim();
    }
}

class ContactInfo
{
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Schedule { get; set; }
}

class ReferencePerson
{
    public string? Name { get; set; }
    public string? Role { get; set; }
    public string? Phone { get; set; }
}
