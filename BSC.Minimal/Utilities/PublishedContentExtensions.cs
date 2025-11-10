using System.Globalization;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace BSC.Minimal.Utilities
{
	public static class PublishedContentExtensions
	{
		public static DateTime GetCreatedDate(this IPublishedContent content, string cultureStr = null)
		{
			var culture = cultureStr.IsNullOrWhiteSpace()
				? CultureInfo.CurrentCulture.Name 
				: cultureStr;
            
			var enteredDate = content.Value<DateTime>("createdDate", culture: culture, fallback: Fallback.ToLanguage);

			if (enteredDate != DateTime.MinValue)
				return enteredDate;

			return content.CreateDate;
		}
	}
}