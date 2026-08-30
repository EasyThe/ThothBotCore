# ThothBotCore
[![Build status](https://ci.appveyor.com/api/projects/status/rx5r7wrfvd3iv5x8?svg=true)](https://ci.appveyor.com/project/EasyThe/thothbotcore)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/041b5cfc4b4444669d328156c6a937b1)](https://app.codacy.com/gh/EasyThe/ThothBotCore/dashboard?utm_source=gh&utm_medium=referral&utm_content=&utm_campaign=Badge_grade)
<a href="https://discord.gg/hU6MTbQ">
  <img src="https://img.shields.io/discord/518408306415632384.svg?logo=discord" alt="chat on Discord">
</a>
<a href="https://top.gg/bot/454145330347376651" >
  <img src="https://top.gg/api/widget/status/454145330347376651.svg" alt="Thoth" />
</a>
<a href="https://top.gg/bot/454145330347376651" >
  <img src="https://top.gg/api/widget/servers/454145330347376651.svg" alt="Thoth" />
</a>
<a href="https://top.ggg/bot/454145330347376651" >
  <img src="https://top.gg/api/widget/owner/454145330347376651.svg" alt="Thoth" />
</a>
![Twitter Follow](https://img.shields.io/twitter/follow/ThothDiscordBot?style=social)

Cooler bot for SMITE stats for Discord

## Docker

Copy `.env.example` to `.env`, fill in at least `BOT_TOKEN`, and start the services:

```sh
docker compose up -d --build
```

Docker configuration is supplied through environment variables. `Config/Config.json`
remains an optional fallback when running the project directly for local development;
environment variables take precedence over values in that file.

The bundled MongoDB service is used by default. Set `MONGODB_URL` when using an
external MongoDB deployment. Metrics are exposed at `http://localhost:9284/metrics`
unless `METRICS_PORT` is changed.

__Project is abandoned as Hi-Rez Studios has abandoned the game due to it's "successor" SMITE 2.__

This page does not contain instructions on how to set-up and host Thoth on your own. Instead you can use the one I am hosting [here](https://top.gg/bot/454145330347376651).

If you would like to contribute to this project you can join [Thoth's Support Server](https://discord.gg/hU6MTbQ) to reach out to me.

## Built With 💚

*  [.NET 9](https://dotnet.microsoft.com/)
*  [Discord .NET](https://github.com/discord-net/Discord.Net)
*  SMITE Data provided by the Hi-Rez Public API

## Listed on

[![DiscordBotsOrg](https://top.gg/api/widget/454145330347376651.svg?usernamecolor=FFFFFF&topcolor=000000)](https://top.gg/bot/454145330347376651)
[<img src="https://bots.ondiscord.xyz/bots/454145330347376651/embed?theme=dark&showGuilds=true" width=300 alt="Thoth" />](https://bots.ondiscord.xyz/bots/454145330347376651)
[<img src="https://discordbotlist.com/bots/454145330347376651/widget" width="300" alt="Thoth stats on Discord Bot List">](https://discordbotlist.com/bots/454145330347376651) 
*  [Discord.Bots.gg](https://discord.bots.gg/bots/454145330347376651)
*  [Discord Labs](https://bots.discordlabs.org/bot/thoth)
*  [Discord Services](https://discordservices.net/bot/454145330347376651)

# Legal Disclaimer Surrounding GDPR
__I do not distribute, sell, or use this information for anything other than debugging and reporting abuse to Discord.__

If you have any issues with this, don't use the bot, or contact me if you need clarification on what I'm logging.

## Acknowledgements

*  This bot exists thanks to [Peter](https://www.youtube.com/channel/UC5P4o4uvwae7r3_xvaKTutA)'s Discord BOT tutorials :heart:
