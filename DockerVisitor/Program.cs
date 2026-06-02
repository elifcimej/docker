using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var redis = ConnectionMultiplexer.Connect("redis:6379,abortConnect=false");
var db = redis.GetDatabase();

app.MapGet("/", async () =>
{
    var count = await db.StringIncrementAsync("hits");

    var html = $$"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="UTF-8">
            <title>Docker Ziyaretçi Sayacı</title>
            <style>
                body { font-family: Arial, sans-serif; text-align: center; margin-top: 100px; background: #f0f4f8; }
                .card { background: white; display: inline-block; padding: 40px 60px; border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.1); }
                h1 { color: #2c3e50; }
                .count { font-size: 64px; font-weight: bold; color: #3498db; }
                p { color: #666; }
            </style>
        </head>
        <body>
            <div class="card">
                <h1>Merhaba Docker!</h1>
                <div class="count">{{count}}</div>
                <p>Bu sayfa toplam <strong>{{count}}</strong> kez ziyaret edildi.</p>
                <p style="font-size:12px; color:#aaa;">ASP.NET Core + Redis + Docker</p>
            </div>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html");
});

app.Run();
