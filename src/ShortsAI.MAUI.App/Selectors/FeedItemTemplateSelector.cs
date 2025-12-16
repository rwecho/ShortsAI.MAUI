using ShortsAI.MAUI.App.Models;

namespace ShortsAI.MAUI.App.Selectors;

public class FeedItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? VideoTemplate { get; set; }
    public DataTemplate? TextTemplate { get; set; }
    public DataTemplate? MusicTemplate { get; set; }
    public DataTemplate? ImageTextTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        if (item is FeedItemModel feedItem)
        {
            var template = feedItem.Type switch
            {
                FeedContentType.Video => VideoTemplate,
                FeedContentType.Text => TextTemplate,
                FeedContentType.Music => MusicTemplate,
                FeedContentType.ImageText => ImageTextTemplate ?? TextTemplate, // Fallback
                _ => VideoTemplate
            };

            return template ?? VideoTemplate ?? new DataTemplate(); // Fallback to avoid null if possible, or just return template
        }

        return VideoTemplate ?? new DataTemplate();
    }
}
