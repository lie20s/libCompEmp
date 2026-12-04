using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace libCompEmp.Tests.Tests
{
    public class EmployeeTests
    {
        [Fact]
        public void AddEmployee_WithoutFactory_ReturnsNull()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            var c = new Company("C", 1);
            Assert.Null(repo.AddEmployee("E", c));
        }
        [Fact]
        public void AddEmployee_ByCompanyObject_AddsToCompany()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var e = f.Repository.AddEmployee("Ivan", c);
            Assert.NotNull(e);
            Assert.Single(c.Employees);
            Assert.Equal(1, e!.Id);
        }
        [Fact]
        public void AddEmployee_ByCompanyId_AddsToCompany()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var e = f.Repository.AddEmployee("Ivan", c.Id);
            Assert.NotNull(e);
            Assert.Single(c.Employees);
        }
        [Fact]
        public void AddEmployees_AddsMultiple()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var list = new List<Employee>
        {
            new("A", 100, c),
            new("B", 101, c)
        };
            int added = f.Repository.AddEmployees(list, c);
            Assert.Equal(2, added);
            Assert.Equal(2, c.Employees.Count);
        }
        [Fact]
        public void GetEmployees_ReturnsCompanyEmployees()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            f.Factory.CreateEmployee("A", c);
            f.Factory.CreateEmployee("B", c);
            var list = f.Repository.GetEmployees(c).ToList();
            Assert.Equal(2, list.Count);
        }
        [Fact]
        public void GetEmployee_ByIds_ReturnsEmployee()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var e = f.Factory.CreateEmployee("A", c);
            var found = f.Repository.GetEmployee(e!.Id, c.Id);
            Assert.NotNull(found);
            Assert.Equal("A", found!.Name);
        }
        [Fact]
        public void GetEmployee_InvalidIds_ReturnsNull()
        {
            var f = new TestFixture();
            Assert.Null(f.Repository.GetEmployee(999, 999));
        }
        [Fact]
        public void UpdateEmployee_ChangesName()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var e = f.Factory.CreateEmployee("Old", c);
            var updated = new Employee("New", e!.Id, c);
            var result = f.Repository.UpdateEmployee(updated, c);
            Assert.NotNull(result);
            Assert.Equal("New", result!.Name);
        }
        [Fact]
        public void RemoveEmployee_Removes()
        {
            var f = new TestFixture();
            var c = f.Factory.CreateCompany("C");
            var e = f.Factory.CreateEmployee("A", c);
            f.Repository.RemoveEmployee(e!, c);
            Assert.Empty(c.Employees);
        }
    }
}
