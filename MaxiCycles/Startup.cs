using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MaxiCycles.Startup))]
namespace MaxiCycles
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

        }
    }
}
