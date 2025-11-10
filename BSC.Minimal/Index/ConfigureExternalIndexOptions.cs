using Examine;
using Examine.Lucene;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Scoping;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Examine;

namespace BSC.Minimal.Index
{
    public class ConfigureExternalIndexOptions(IPublicAccessService publicAccessService, IScopeProvider scopeProvider) : IConfigureNamedOptions<LuceneDirectoryIndexOptions>
    {
        public void Configure(string name, LuceneDirectoryIndexOptions options)
        {
            if (name.Equals(Constants.UmbracoIndexes.ExternalIndexName))
            {
                options.Validator = new ContentValueSetValidator(true, true, publicAccessService, scopeProvider, null, null);
                
                options.FieldDefinitions.AddOrUpdate(new FieldDefinition(SortableStringConstants.UrlName, FieldDefinitionTypes.FullTextSortable));
                options.FieldDefinitions.AddOrUpdate(new FieldDefinition(SortableStringConstants.SortingDate, FieldDefinitionTypes.DateTime));
            }
        }

        // Part of the interface, but does not need to be implemented for this.
        public void Configure(LuceneDirectoryIndexOptions options) { }
    }
}

public class SortableStringConstants
{
    public const string UrlName = "urlName";
    public const string SortingDate = "sortingDate";
    public const string ClosingDate = "closingDate";
    public const string Category = "category";
}