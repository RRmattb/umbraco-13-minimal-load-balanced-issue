using System.Globalization;
using BSC.Minimal.DocTypes;
using BSC.Minimal.Utilities;
using Examine;
using Newtonsoft.Json;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;

namespace BSC.Minimal.Index;

public class IndexComponent : IComponent
{
    private readonly IExamineManager _examineManager;
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IVariationContextAccessor _variationContextAccessor;
    private readonly ILogger _logger;

    public IndexComponent(IExamineManager examineManager,
        IUmbracoContextFactory umbracoContextFactory,
        IVariationContextAccessor variationContextAccessor,
        ILogger<IndexComponent> logger)
    {
        _examineManager = examineManager ?? throw new ArgumentNullException(nameof(examineManager));
        _umbracoContextFactory = umbracoContextFactory;
        _variationContextAccessor = variationContextAccessor ?? throw new ArgumentNullException(nameof(variationContextAccessor));
        _logger = logger;
    }

    public void Initialize()
    {
        _logger.LogDebug("Initializing ExamineComponent");
        CustomizeIndexFields(_examineManager);
    }

    private void CustomizeIndexFields(IExamineManager examineManager)
    {
        _logger.LogDebug("Indexes found: {Indexes}", string.Join(",", _examineManager.Indexes.Select(x => x.Name)));

        if (_examineManager.TryGetIndex("ExternalIndex", out IIndex externalIndex))
        {
            _logger.LogDebug("Retrieved Index: {IndexName}", externalIndex.Name);
            _logger.LogDebug("Adding custom fields to index: {IndexName}", externalIndex.Name);

            _logger.LogDebug("Custom fields added to index: {IndexName}", externalIndex.Name);

            ((BaseIndexProvider)externalIndex).TransformingIndexValues +=
                TransformIndexValues;
        }
    }

    private void TransformIndexValues(object sender, IndexingItemEventArgs e)
    {
        if (!int.TryParse(e.ValueSet.Id, out var nodeId))
            return;

        switch (e.ValueSet.ItemType)
        {
            /*case VacancyPage.ModelTypeAlias:
                _logger.LogDebug("Transforming index values for node: {NodeId}", e.ValueSet.Id);
                _logger.LogDebug("VacancyPage detected");
            
                using (var umbracoContext = _umbracoContextFactory.EnsureUmbracoContext())
                {
                    var contentNode = umbracoContext.UmbracoContext.Content?.GetById(nodeId) as VacancyPage;
                    
                    _logger.LogDebug("Checking if content node is null: {IsNull}", contentNode == null);
                    if (contentNode != null)
                    {
                        _logger.LogDebug("Content node retrieved: {NodeId}", contentNode.Id);
            
                        var closingDateValue = contentNode.ValueFor(x => x.ClosingDate, culture:CultureInfo.CurrentCulture.Name, fallback: Fallback.ToLanguage);
                        
                        var closingDate = closingDateValue != DateTime.MinValue
                                ? closingDateValue
                                : DateTime.MinValue;
            
                        _logger.LogDebug("Setting custom closing date field: {ClosingDate}", closingDate);
                        e.AddValue(SortableStringConstants.ClosingDate, closingDate);
                    }
                }
            
                break;*/
            
            case AuditPage.ModelTypeAlias:
            
                using (var umbracoContext = _umbracoContextFactory.EnsureUmbracoContext())
                {
                    var contentNode = umbracoContext.UmbracoContext.Content?.GetById(nodeId) as AuditPage;
                    
                    _logger.LogDebug("Checking if content node is null: {IsNull}", contentNode == null);
                    if (contentNode != null)
                    {
                        var updatedValues = e.ValueSet.Values.ToDictionary(x => x.Key, x => x.Value.ToList());
                                         
                        var fieldName = nameof(AuditPage.Type).ToFirstLower();
                        var nameValue = contentNode.ValueFor(x =>x.Type, fallback: Fallback.ToLanguage, culture: CultureInfo.CurrentCulture.Name)?.Name;
                        _logger.LogDebug("Setting AuditPage Type field: {field} to value: {value}",
                            fieldName, nameValue ?? "null");
                        updatedValues.Remove(fieldName);
                        updatedValues.Add(fieldName, [ nameValue ]);
                
                        fieldName = nameof(AuditPage.Subject).ToFirstLower();
                        nameValue = contentNode.ValueFor(x => x.Subject, fallback: Fallback.ToLanguage, culture: CultureInfo.CurrentCulture.Name)?.Name;
                        _logger.LogDebug("Setting AuditPage Subject field: {field} to value: {value}",
                            fieldName, nameValue ?? "null");
                        updatedValues.Remove(fieldName);
                        updatedValues.Add(fieldName, [ nameValue ]);
                        
                        fieldName = nameof(AuditPage.Method).ToFirstLower();

                        var methodData = contentNode
                            .ValueFor(x => x.Method, fallback: Fallback.ToLanguage) ?? [];
                        var methods = methodData.Select(x => x.Name(CultureInfo.CurrentCulture.Name))
                            .ToArray();
                        var data = JsonConvert.SerializeObject(methods);
                        
                        updatedValues.Remove(fieldName);
                        updatedValues.Add(fieldName, [ data ]);
                        
                        _logger.LogDebug("Set custom fields for AuditPage: {NodeId}", contentNode.Id);
                        
                        e.SetValues(updatedValues.ToDictionary(x => x.Key, x => (IEnumerable<object>)x.Value));   
                    }
                }
                break;
            /*case PressReleasePage.ModelTypeAlias:
                _logger.LogDebug("Transforming index values for node: {NodeId}", e.ValueSet.Id);
                _logger.LogDebug("PressReleasePage detected");

                SortCategories(nodeId, e);
                SetCreateDateIndexValue(nodeId, e);
                break;
            case NewsItemPage.ModelTypeAlias:
                _logger.LogDebug("Transforming index values for node: {NodeId}", e.ValueSet.Id);
                _logger.LogDebug("NewsItemPage detected");

                SetCreateDateIndexValue(nodeId, e);
                break;*/
        }
    }

    private void SortCategories(int nodeId, IndexingItemEventArgs e)
    {
        /*using (var umbracoContext = _umbracoContextFactory.EnsureUmbracoContext())
        {
            var content = umbracoContext.UmbracoContext.Content?.GetById(nodeId);

            if (content != null)
            {
                var contentNode = content as PressReleasePage;
                _logger.LogDebug("Content node retrieved: {NodeId}", contentNode.Id);

                foreach (var culture in contentNode.Cultures)
                {
                    var selectedCategory = contentNode.ValueFor(x => x.Category, culture.Value.Culture,
                        fallback: Fallback.ToLanguage);

                    _logger.LogDebug("Setting category field for culture: {Culture}", culture.Value.Culture);
                    _logger.LogDebug("Found selected category: {Category}", selectedCategory?.Name ?? "null");

                    if (selectedCategory != null)
                    {
                        var fieldName =
                            SortableStringConstants.Category.ToExamineFieldString(culture.Value.Culture.ToLower());
                        _logger.LogDebug("Setting category field: {field} to value: {value}", fieldName,
                            selectedCategory.Name);
                        e.AddValue(fieldName, selectedCategory.Name);
                    }
                }
            }
        }*/
    }

    private void SetCreateDateIndexValue(int nodeId, IndexingItemEventArgs e)
    {
        using (var umbracoContext = _umbracoContextFactory.EnsureUmbracoContext())
        {
            using var ctx = _umbracoContextFactory.EnsureUmbracoContext();
            var contentNode = umbracoContext.UmbracoContext.Content?.GetById(nodeId);

            if (contentNode != null)
            {
                _logger.LogDebug("Content node retrieved: {NodeId}", contentNode.Id);

                var createdDateValue = contentNode.GetCreatedDate();

                var createdDate = createdDateValue != DateTime.MinValue
                    ? createdDateValue
                    : contentNode.CreateDate;

                _logger.LogDebug("Setting created date field: {field} to value: {value}",
                    SortableStringConstants.SortingDate, createdDate);
                e.AddValue(SortableStringConstants.SortingDate, createdDate);
            }
        }
    }

    public void Terminate()
    {
    }
}