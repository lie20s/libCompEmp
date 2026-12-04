using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace libCompEmp.Tests.Tests
{
    public class RepositoryIntegrationTests
    {
        [Fact]
        public void FullScenario_CompanyEmployee_DeleteCompany()
        {
            var f = new TestFixture();
            var company = f.Factory.CreateCompany("Acme");
            f.Factory.CreateEmployee("Ivan", company);
            f.Factory.CreateEmployee("Petr", company);
            Assert.Single(f.Context.Companies);
            Assert.Equal(2, company.Employees.Count);
            f.Repository.RemoveCompany(company);
            Assert.Empty(f.Context.Companies);
        }

        [Fact]
        public void DisposedFactory_Throws()
        {
            var f = new TestFixture();
            f.Factory.Dispose();
            Assert.Throws<ObjectDisposedException>(() => f.Factory.CreateCompany("X"));
        }
    }
}
