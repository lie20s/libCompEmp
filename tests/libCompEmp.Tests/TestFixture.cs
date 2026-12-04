using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace libCompEmp.Tests
{
    public class TestFixture
    {
        public ApplicationContext Context { get; }
        public Repository Repository { get; }
        public CEFactory Factory { get; }
        public TestFixture()
        {
            Context = new ApplicationContext();
            Repository = new Repository(Context);
            Factory = new CEFactory(Repository);
            Repository.FactoryRegistration(Factory);
        }
    }
}
