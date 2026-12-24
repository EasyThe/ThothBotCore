using System.Collections.Generic;
using System.Threading.Tasks;
using ThothBotCore.Models.SMITE2;
using ThothBotCore.Storage.Implementations;
using static ThothBotCore.Models.GuildSettingsModel;

namespace ThothBotCore.Tasks
{
    internal static class Smite2NewsFallbackGuard
    {
        private const string BaselineId = "__smite2_json_feed_baseline_v1__";

        // The CMS and JSON feeds cannot currently be compared. Seed existing JSON posts once
        // so a changed historical slug cannot trigger a backlog of webhook messages.
        public static async Task<bool> IsReadyToPublishAsync(FeedType type, IReadOnlyList<Smite2NewsModel> posts)
        {
            if (await MongoConnection.FeedContentExistsAsync(type, BaselineId))
                return true;

            foreach (var post in posts)
            {
                if (!await MongoConnection.FeedContentExistsAsync(type, post.slug))
                    await MongoConnection.SaveFeedContentAsync(type, post.slug);
            }

            await MongoConnection.SaveFeedContentAsync(type, BaselineId);
            return false;
        }
    }
}
