using CEConsole;

var (ctx, repo, factory) = AppContextInitializer.Initialize();
using (ctx)
using (factory)
{
    new Menu(repo, factory).Run();
}