using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace libCompEmp.Tests.Tests
{
    public class CompanyTests
    {
        [Fact]
        public void AddCompany_WithoutFactory_ReturnsNull()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            var result = repo.AddCompany("Test");
            Assert.Null(result);
        }
        [Fact]
        public void AddCompany_WithFactory_ReturnsCompanyWithId1()
        {
            var f = new TestFixture();
            var company = f.Repository.AddCompany("Alpha");
            Assert.NotNull(company);
            Assert.Equal(1, company!.Id);
            Assert.Single(f.Context.Companies);
        }
        [Fact]
        public void AddCompanies_AddsAllToList()
        {
            var f = new TestFixture();
            var c1 = f.Factory.CreateCompany("A");
            var c2 = f.Factory.CreateCompany("B");
            var newCtx = new ApplicationContext();
            var newRepo = new Repository(newCtx);
            int count = newRepo.AddCompanies(new List<Company> { c1, c2 });
            Assert.Equal(2, count);
            Assert.Equal(2, newCtx.Companies.Count);
        }
        [Fact]
        public void GetCompanies_ReturnsAll()
        {
            var f = new TestFixture();
            f.Factory.CreateCompany("A");
            f.Factory.CreateCompany("B");
            var all = f.Repository.GetCompanies().ToList();
            Assert.Equal(2, all.Count);
        }
        [Fact]
        public void GetCompany_ById_ReturnsCompany()
        {
            var f = new TestFixture();
            var created = f.Factory.CreateCompany("A");
            var found = f.Repository.GetCompany(created.Id);
            Assert.NotNull(found);
            Assert.Equal("A", found!.Name);
        }
        [Fact]
        public void GetCompany_InvalidId_ReturnsNull()
        {
            var f = new TestFixture();
            Assert.Null(f.Repository.GetCompany(999));
        }
        [Fact]
        public void UpdateCompany_ChangesName()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("Old");
            var updated = new Company("New", c.Id);
            var result = f.Repository.UpdateCompany(updated);
            Assert.NotNull(result);
            Assert.Equal("New", result!.Name);
        }
        [Fact]
        public void RemoveCompany_Removes()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("A");
            f.Repository.RemoveCompany(c);
            Assert.Empty(f.Context.Companies);
        }
    }
}
