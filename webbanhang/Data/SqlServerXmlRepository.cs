using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;
using webbanhang.Models;

namespace webbanhang.Data
{
    /// <summary>
    /// Lưu DataProtection keys trong SQL Server để tất cả Pod/Container dùng chung key ring,
    /// tránh lỗi HTTP 400 AntiForgery/Session khi Load Balancer điều hướng giữa các bản sao.
    /// </summary>
    public class SqlServerXmlRepository : IXmlRepository
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SqlServerXmlRepository(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public IReadOnlyCollection<XElement> GetAllElements()
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return db.DataProtectionKeys
                .AsNoTracking()
                .Select(k => k.Xml)
                .ToList()
                .Select(xml => XElement.Parse(xml))
                .ToList()
                .AsReadOnly();
        }

        public void StoreElement(XElement element, string friendlyName)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            db.DataProtectionKeys.Add(new DataProtectionKey
            {
                FriendlyName = friendlyName,
                Xml = element.ToString(SaveOptions.DisableFormatting)
            });
            db.SaveChanges();
        }
    }
}
