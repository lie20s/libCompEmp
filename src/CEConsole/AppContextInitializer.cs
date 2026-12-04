using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace CEConsole
{
    public class AppContextInitializer
    {
         public static (ApplicationContext ctx, Repository repo, CEFactory factory) Initialize()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            return (ctx, repo, factory);
        }
    }
}
