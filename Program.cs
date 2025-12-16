
using HtmlAgilityPack;

using System.Text.RegularExpressions;
class Program
{
    static async Task Main(string[] args)
    {
        string ruc = "20614708728";
        var datos = await ObtenerDatosPorRuc(ruc);
        Console.WriteLine($"RUC: {datos.Ruc}\nRazón Social: {datos.RazonSocial}\nNombre Comercial: {datos.NombreComercial}\nEstado Contribuyente: {datos.EstadoContribuyente}\nCondicion Contribuyente: {datos.CondicionContribuyente}\nDomicilio Fiscal: {datos.DomicilioFiscal}\nProvincia: {datos.Provincia}\nDistrito: {datos.Distrito}");
    }

    public static async Task<RucInfo> ObtenerDatosPorRuc(string ruc)
    {
        string url = "https://e-consultaruc.sunat.gob.pe/cl-ti-itmrconsruc/jcrS00Alias";
        var formData = new Dictionary<string, string>
        {
            { "accion", "consPorRuc" },
            { "nroRuc", ruc },
            { "token", "1" },
            { "contexto", "ti-it" },
            { "modo", "1" },
            { "rbtnTipo", "1" },
            { "search1", ruc },
            { "tipdoc", "1" }
        };

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Language", "es-ES,es;q=0.9");
            client.DefaultRequestHeaders.Add("Referer", "https://e-consultaruc.sunat.gob.pe/cl-ti-itmrconsruc/");

            try
            {
                var content = new FormUrlEncodedContent(formData);
                HttpResponseMessage response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    string html = await response.Content.ReadAsStringAsync();
                    return ParseHtml(html, ruc);
                }
                else
                {
                    return new RucInfo { Ruc = ruc, RazonSocial = "Error", NombreComercial = $"❌ Error {response.StatusCode}" };
                }
            }
            catch (Exception ex)
            {
                return new RucInfo { Ruc = ruc, RazonSocial = "Error", NombreComercial = $"⚠️ Error: {ex.Message}" };
            }
        }
    }

    private static RucInfo ParseHtml(string html, string ruc)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        string razonSocial = "No encontrado";
        string nombreComercial = "No registrado";
        string estadoContribuyente = "Sin estado";
        string condicioncontribuyente = "Sin condicion";
        string domiciliofiscal = "Sin domicilio";
        string provincia = "-";
        string distrito = "-";
        var razonSocialNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'list-group-item')]/div/div[h4[contains(text(), 'N&uacute;mero de RUC:')]]/following-sibling::div/h4");
        if (razonSocialNode != null)
        {
            razonSocial = razonSocialNode.InnerText.Trim();
            int index = razonSocial.IndexOf(" - ");
            if (index != -1)
            {
                razonSocial = razonSocial.Substring(index + 3).Trim();
            }
        }

        var nombreComercialNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'list-group-item')]/div/div[h4[text()='Nombre Comercial:']]/following-sibling::div/p");
        if (nombreComercialNode != null)
        {
            nombreComercial = nombreComercialNode.InnerText.Trim();
        }

        var estadoContribuyenteNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'list-group-item')]/div/div[h4[text()='Estado del Contribuyente:']]/following-sibling::div/p");
        if (estadoContribuyenteNode != null)
        {
            estadoContribuyente = estadoContribuyenteNode.InnerText.Trim();
        }

        var condicioncontribuyenteNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'list-group-item')]/div/div[h4[text()='Condici&oacute;n del Contribuyente:']]/following-sibling::div/p");
        if (condicioncontribuyenteNode != null)
        {
            condicioncontribuyente = condicioncontribuyenteNode.InnerText.Trim();
        }

        var domiciliofiscalNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'list-group-item')]/div/div[h4[text()='Domicilio Fiscal:']]/following-sibling::div/p");
        if (domiciliofiscalNode != null)
        {
            domiciliofiscal = Regex.Replace(domiciliofiscalNode.InnerText, @"\s+", " ").Trim();

            if (domiciliofiscal.Contains(" - "))
            {
                int lastDash = domiciliofiscal.LastIndexOf(" - ");
                int secondLastDash = domiciliofiscal.LastIndexOf(" - ", lastDash - 1);

                if (lastDash != -1)
                {
                    distrito = domiciliofiscal.Substring(lastDash + 3).Trim(); // Todo después del último " - "
                }

                if (secondLastDash != -1)
                {
                    provincia = domiciliofiscal.Substring(secondLastDash + 3, lastDash - secondLastDash - 3).Trim(); // Entre los dos últimos " - "
                }
            }

        }


        return new RucInfo { Ruc = ruc, RazonSocial = razonSocial, NombreComercial = nombreComercial, EstadoContribuyente = estadoContribuyente, CondicionContribuyente = condicioncontribuyente, DomicilioFiscal = domiciliofiscal, Provincia = provincia, Distrito = distrito };
    }
}

public class RucInfo
{
    public string Ruc { get; set; }
    public string RazonSocial { get; set; }
    public string NombreComercial { get; set; }
    public string EstadoContribuyente { get; set; }
    public string CondicionContribuyente { get; set; }
    public string DomicilioFiscal { get; set; }
    public string Provincia { get; set; }
    public string Distrito { get; set; }
}
