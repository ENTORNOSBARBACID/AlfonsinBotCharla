using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Net; // 🔥 Necesario para credenciales de red
using System.Net.Mail; // 🔥 Necesario para enviar correos
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

// "Base de datos" en memoria para los suscriptores
HashSet<long> usuariosSuscritos = new();

// Tu token de BotFather
var botClient = new TelegramBotClient("8692671767:AAHo8zXIrGLwa7EzmU6_mUmArFzfQ_ZrVOg");
using CancellationTokenSource cts = new();

// Opciones de recepción
ReceiverOptions receiverOptions = new() { AllowedUpdates = Array.Empty<UpdateType>() };

// Empezamos a escuchar
botClient.StartReceiving(
    updateHandler: HandleUpdateAsync,
    errorHandler: HandleErrorAsync,
    receiverOptions: receiverOptions,
    cancellationToken: cts.Token
);

var me = await botClient.GetMe();
Console.WriteLine($"¡Bot {me.Username} arrancado y escuchando!");
Console.WriteLine("Presiona ENTER para detenerlo...");
Console.ReadLine();

cts.Cancel();

// --- FUNCIONES PRINCIPALES ---

async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    if (update.Message is not { } message) return;
    if (message.Text is not { } messageText) return;

    Console.WriteLine($"Recibido: '{messageText}' en el chat {message.Chat.Id}");

    string textoLimpio = messageText.Trim();
    string comando = textoLimpio.Split(' ')[0].ToLower();

    switch (comando)
    {
        case "/start":
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "¡Hola clase! 👋 Soy un bot hecho en .NET.\n\nComandos:\n/juegos - Ver botones\n/meme - Ver imagen\n/suscribir - Noticias",
                cancellationToken: cancellationToken);
            break;

        case "/juegos":
            var inlineKeyboard = new InlineKeyboardMarkup(new[]
            {
                new []
                {
                    InlineKeyboardButton.WithUrl("WorldGuessr", "https://www.worldguessr.com/es"),
                    InlineKeyboardButton.WithUrl("BubbleGun3D", "https://www.bubbleshooter.com/es/"),
                    InlineKeyboardButton.WithUrl("Chess.com", "https://www.chess.com/es")
                }
            });

            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "Elige una opción:",
                replyMarkup: inlineKeyboard,
                cancellationToken: cancellationToken);
            break;

        case "/meme":
            await botClient.SendChatAction(
                chatId: message.Chat.Id,
                action: ChatAction.UploadPhoto,
                cancellationToken: cancellationToken);

            await botClient.SendPhoto(
                chatId: message.Chat.Id,
                photo: InputFile.FromUri("https://i.imgflip.com/1ur9b0.jpg"),
                caption: "Cuando el código compila a la primera pero no sabes por qué. 😅",
                cancellationToken: cancellationToken);
            break;

        case "/suscribir":
            usuariosSuscritos.Add(message.Chat.Id);
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "¡Te has suscrito a las noticias! 📰 A partir de ahora recibirás avisos importantes.",
                cancellationToken: cancellationToken);
            break;

        case "/difundir":
            if (textoLimpio.Length <= 9)
            {
                await botClient.SendMessage(message.Chat.Id, "Debes escribir un mensaje. Ejemplo: /difundir La clase ha terminado", cancellationToken: cancellationToken);
                break;
            }

            string mensajeDifusion = textoLimpio.Substring(9).Trim();
            int enviados = 0;

            foreach (long idUsuario in usuariosSuscritos)
            {
                try
                {
                    await botClient.SendMessage(
                        chatId: idUsuario,
                        text: $"{mensajeDifusion}",
                        cancellationToken: cancellationToken);
                    enviados++;
                }
                catch { }
            }

            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: $"✅ Mensaje enviado masivamente a {enviados} personas.",
                cancellationToken: cancellationToken);
            break;

        
        default:
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "No conozco ese comando. Prueba con /start, /juegos, /meme, /suscribir o /correo",
                cancellationToken: cancellationToken);
            break;
    }
}

// Control de errores
Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
{
    Console.WriteLine($"Error de Telegram: {exception.Message}");
    return Task.CompletedTask;
}