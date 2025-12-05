using OsrsHighscore;
using OsrsHighscore.Services;
using Autofac;
using OsrsHighscore.Handler;

class Program
{
    static async Task Main()
    {
        ContainerBuilder builder = new();

        builder.RegisterType<OsrsHighscoreApp>().AsSelf().InstancePerLifetimeScope();

        builder.RegisterType<ScraperService>().As<IScraperService>().InstancePerLifetimeScope();
        builder.RegisterType<DatabaseService>().As<IDatabaseService>().InstancePerLifetimeScope(); 
        builder.RegisterType<UserRepository>().InstancePerLifetimeScope();
        builder.RegisterType<MyDbContext>().InstancePerLifetimeScope();

        IContainer container = builder.Build();

        await container.Resolve<OsrsHighscoreApp>().Run();
    }
}
