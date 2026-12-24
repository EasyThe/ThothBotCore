using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ThothBotCore.Connections;
using ThothBotCore.Discord;
using ThothBotCore.Feeds;
using ThothBotCore.Models.SMITE2;
using ThothBotCore.Storage.Implementations;
using ThothBotCore.Utilities;
using static ThothBotCore.Models.GuildSettingsModel;

namespace ThothBotCore.Modules
{
    [CustomRequireOwner]
    public class Smite2ManualPostComponents : InteractionModuleBase<SocketInteractionContext<SocketMessageComponent>>
    {
        [ComponentInteraction("smite2-post-open")]
        public async Task OpenAsync()
        {
            var options = new List<SelectMenuOptionBuilder>
            {
                new() { Label = "SMITE 2 News", Value = "news" },
                new() { Label = "SMITE 2 Update Notes", Value = "notes" }
            };
            var components = new ComponentBuilder()
                .WithSelectMenu("smite2-post-feed", options, "Choose a feed", row: 0)
                .WithButton("Cancel", "smite2-post-cancel", ButtonStyle.Secondary, row: 1)
                .Build();

            await RespondAsync("Choose the feed for the skipped post.", components: components, ephemeral: true);
        }

        [ComponentInteraction("smite2-post-feed")]
        public async Task SelectFeedAsync(string[] selected)
        {
            await DeferAsync();
            try
            {
                var feed = selected.FirstOrDefault();
                var posts = await Smite2ManualPostFlow.GetPostsAsync(feed);
                if (posts.Count == 0)
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x =>
                    {
                        x.Content = "No posts are available for this feed.";
                        x.Components = null;
                    });
                    return;
                }

                var (content, components) = Smite2ManualPostFlow.BuildPicker(feed, posts, 0);
                await Context.Interaction.ModifyOriginalResponseAsync(x =>
                {
                    x.Content = content;
                    x.Components = components;
                });
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex);
            }
        }

        [ComponentInteraction("smite2-post-page-*-*")]
        public async Task ShowPageAsync(string feed, string pageText)
        {
            await DeferAsync();
            try
            {
                if (!int.TryParse(pageText, NumberStyles.None, CultureInfo.InvariantCulture, out var page))
                    throw new ArgumentException("Invalid page.");

                var posts = await Smite2ManualPostFlow.GetPostsAsync(feed);
                if (posts.Count == 0)
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x =>
                    {
                        x.Content = "No posts are available for this feed.";
                        x.Components = null;
                        x.Embed = null;
                    });
                    return;
                }

                var (content, components) = Smite2ManualPostFlow.BuildPicker(feed, posts, page);
                await Context.Interaction.ModifyOriginalResponseAsync(x =>
                {
                    x.Content = content;
                    x.Components = components;
                    x.Embed = null;
                });
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex);
            }
        }

        [ComponentInteraction("smite2-post-select-*-*")]
        public async Task SelectPostAsync(string feed, string pageText, string[] selected)
        {
            await DeferAsync();
            try
            {
                if (!int.TryParse(pageText, NumberStyles.None, CultureInfo.InvariantCulture, out var page) ||
                    !int.TryParse(selected.FirstOrDefault(), NumberStyles.None, CultureInfo.InvariantCulture, out var postId))
                    throw new ArgumentException("Invalid post selection.");

                var post = (await Smite2ManualPostFlow.GetPostsAsync(feed)).FirstOrDefault(x => x.id == postId);
                if (post == null)
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x =>
                    {
                        x.Content = "That post is no longer available. Run the command again.";
                        x.Components = null;
                    });
                    return;
                }

                var feedType = Smite2ManualPostFlow.GetFeedType(feed);
                var markedSeen = await MongoConnection.FeedContentExistsAsync(feedType, post.slug);
                var subscriberCount = MongoConnection.GetFeedGuilds(feedType).Count;
                var preview = new EmbedBuilder()
                    .WithTitle(Text.Truncate(post.title, 256))
                    .WithUrl($"https://smite2.com/news/{post.slug}")
                    .WithColor(Constants.SMITE2GoldColor)
                    .WithDescription($"**Feed:** {Smite2ManualPostFlow.GetFeedName(feed)}\n" +
                        $"**Slug:** `{post.slug}`\n" +
                        $"**Published:** {post.publishedAt:yyyy-MM-dd HH:mm} UTC\n" +
                        $"**Marked as seen:** {(markedSeen ? "Yes" : "No")}\n" +
                        $"**Subscribed servers:** {subscriberCount}\n\n" +
                        $"{Text.Truncate(Text.RemoveHtmlEntities(post.content), 700)}\n\n" +
                        (markedSeen
                            ? "Confirming broadcasts to all subscribers. This may resend a previously delivered post."
                            : "This post has not been marked as seen. The automatic task may still send it."))
                    .Build();

                var componentBuilder = new ComponentBuilder();
                if (markedSeen)
                    componentBuilder.WithButton("Send to subscribers", $"smite2-post-confirm-{feed}-{post.id}", ButtonStyle.Danger);

                var components = componentBuilder
                    .WithButton("Back", $"smite2-post-page-{feed}-{page}", ButtonStyle.Secondary)
                    .WithButton("Cancel", "smite2-post-cancel", ButtonStyle.Secondary)
                    .Build();

                await Context.Interaction.ModifyOriginalResponseAsync(x =>
                {
                    x.Content = markedSeen ? "Review the post and confirm the broadcast." : "This post cannot be sent manually yet.";
                    x.Embed = preview;
                    x.Components = components;
                });
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex);
            }
        }

        [ComponentInteraction("smite2-post-confirm-*-*")]
        public async Task ConfirmPostAsync(string feed, string postIdText)
        {
            await Context.Interaction.UpdateAsync(x =>
            {
                x.Content = "Sending the selected post...";
                x.Components = null;
                x.Embed = null;
            });

            try
            {
                if (!int.TryParse(postIdText, NumberStyles.None, CultureInfo.InvariantCulture, out var postId))
                    throw new ArgumentException("Invalid post selection.");

                var feedType = Smite2ManualPostFlow.GetFeedType(feed);
                var post = (await Smite2ManualPostFlow.GetPostsAsync(feed)).FirstOrDefault(x => x.id == postId);
                if (post == null)
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x => x.Content = "That post is no longer available. Run the command again.");
                    return;
                }

                if (!await MongoConnection.FeedContentExistsAsync(feedType, post.slug))
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x =>
                        x.Content = "That post has not been marked as seen by this feed. The automatic task may still send it.");
                    return;
                }

                var subscriberCount = MongoConnection.GetFeedGuilds(feedType).Count;
                if (subscriberCount == 0)
                {
                    await Context.Interaction.ModifyOriginalResponseAsync(x => x.Content = "No servers are subscribed to this feed.");
                    return;
                }

                await Feeder.SendFeedWebhooks(Smite2ManualPostFlow.BuildPostEmbed(feed, post), feedType,
                    Text.SplitCamelCase(feedType.ToString()), post.slug);

                await Context.Interaction.ModifyOriginalResponseAsync(x =>
                    x.Content = $"Broadcast attempted for **{post.title}** to {subscriberCount} subscribed servers. Check bot logs for delivery results.");
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex);
            }
        }

        [ComponentInteraction("smite2-post-cancel")]
        public async Task CancelAsync()
        {
            await Context.Interaction.UpdateAsync(x =>
            {
                x.Content = "Cancelled. No post was sent.";
                x.Components = null;
                x.Embed = null;
            });
        }

        private async Task ShowErrorAsync(Exception ex)
        {
            var embed = await Reporter.SlashRespondToCommandOnErrorAsync(ex, Context);
            await Context.Interaction.ModifyOriginalResponseAsync(x =>
            {
                x.Content = "";
                x.Embed = embed;
                x.Components = null;
            });
        }
    }

    internal static class Smite2ManualPostFlow
    {
        private const int PageSize = 25;

        public static FeedType GetFeedType(string feed) => feed switch
        {
            "news" => FeedType.SMITE2News,
            "notes" => FeedType.SMITE2UpdateNotes,
            _ => throw new ArgumentException("Invalid SMITE 2 feed.", nameof(feed))
        };

        public static string GetFeedName(string feed) => feed == "notes" ? "SMITE 2 Update Notes" : "SMITE 2 News";

        public static async Task<List<Smite2NewsModel>> GetPostsAsync(string feed)
        {
            GetFeedType(feed);
            var posts = await APIInteractions.FetchSmite2JsonNewsAsync();
            return posts
                .Where(x => feed == "news" || x.title.Contains("update", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.publishedAt)
                .ToList();
        }

        public static (string Content, MessageComponent Components) BuildPicker(string feed, IReadOnlyList<Smite2NewsModel> posts, int page)
        {
            var pageCount = (posts.Count + PageSize - 1) / PageSize;
            page = Math.Clamp(page, 0, pageCount - 1);
            var options = posts.Skip(page * PageSize).Take(PageSize)
                .Select(x => new SelectMenuOptionBuilder
                {
                    Label = Text.Truncate(x.title, 100),
                    Value = x.id.ToString(CultureInfo.InvariantCulture),
                    Description = Text.Truncate($"{x.publishedAt:yyyy-MM-dd} · {x.slug}", 100)
                })
                .ToList();

            var components = new ComponentBuilder()
                .WithSelectMenu($"smite2-post-select-{feed}-{page}", options, "Pick a post", row: 0)
                .WithButton("Previous", $"smite2-post-page-{feed}-{page - 1}", ButtonStyle.Secondary,
                    disabled: page == 0, row: 1)
                .WithButton("Next", $"smite2-post-page-{feed}-{page + 1}", ButtonStyle.Secondary,
                    disabled: page == pageCount - 1, row: 1)
                .WithButton("Cancel", "smite2-post-cancel", ButtonStyle.Secondary, row: 1)
                .Build();

            return ($"**{GetFeedName(feed)}** · Page {page + 1}/{pageCount}\n" +
                "Choose a post to review. The database cannot distinguish skipped posts from posts already delivered; confirm carefully.",
                components);
        }

        public static Embed BuildPostEmbed(string feed, Smite2NewsModel post)
        {
            var description = Text.RemoveHtmlEntities(post.content);
            return new EmbedBuilder()
                .WithTitle(Text.Truncate(post.title, 256))
                .WithImageUrl(post.header_image?.url)
                .WithDescription(Text.Truncate(description, 4096))
                .WithUrl($"https://smite2.com/news/{post.slug}")
                .WithColor(Constants.SMITE2GoldColor)
                .WithTimestamp(post.publishedAt)
                .WithAuthor(x =>
                {
                    x.Url = "https://www.smite2.com/";
                    x.Name = GetFeedName(feed);
                    x.IconUrl = "https://i.imgur.com/VjciMdI.png";
                })
                .Build();
        }
    }
}
