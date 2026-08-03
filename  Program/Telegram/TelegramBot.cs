using Telegram.Bot;
using Telegram.Bot.Types.Enums;
namespace CryptoPatternBot.Telegram;

public class TelegramBot
{
    private readonly TelegramBotClient _bot;

    public TelegramBot(string token)
    {
        _bot = new TelegramBotClient(token);
    }

    public async Task SendMessage(long chatId, string message)
    {
        await _bot.SendMessage(
            chatId: chatId,
            text: message,
            parseMode: ParseMode.Markdown);
    }
}