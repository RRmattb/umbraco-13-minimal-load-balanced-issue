using BSC.Minimal.Index;
using Umbraco.Cms.Core.Composing;

namespace BSC.Minimal;

public class DependencyComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        AddCustomIndexing(builder);
    }
    
    private void AddCustomIndexing(IUmbracoBuilder builder)
    {
        builder.Services.ConfigureOptions<ConfigureExternalIndexOptions>();
        builder.AddComponent<IndexComponent>();
    }
}