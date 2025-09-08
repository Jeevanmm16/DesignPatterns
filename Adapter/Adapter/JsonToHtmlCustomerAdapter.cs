// Adapter.Service.JsonToHtmlCustomerAdapter.cs
using System.Text;
using System.Text.Json;
using Adapter.Models;

namespace Adapter.Service
{
    public interface ICustomerHtmlService
    {
        string ListCustomersHtml();
    }

    public class JsonToHtmlCustomerAdapter : ICustomerHtmlService
    {
        private readonly CustomerService _service;
        public JsonToHtmlCustomerAdapter(CustomerService service) => _service = service;

        public string ListCustomersHtml()
        {
            var json = _service.GetAll();
            Console.WriteLine(json);// calls your existing JSON method
            var list = JsonSerializer.Deserialize<List<Customer>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

            var sb = new StringBuilder();
            sb.AppendLine("<table border='1' cellpadding='6' cellspacing='0'>");
            sb.AppendLine("<thead><tr><th>Id</th><th>Name</th><th>Email</th><th>CreatedAt (UTC)</th></tr></thead>");
            sb.AppendLine("<tbody>");
            foreach (var c in list)
            {
                sb.AppendLine($"<tr><td>{c.CustomerId}</td><td>{Esc(c.Name)}</td></tr>");
            }
            sb.AppendLine("</tbody></table>");
            return sb.ToString();
        }

        private static string Esc(string s) =>
            (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
