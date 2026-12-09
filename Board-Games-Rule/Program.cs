using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
bool sqliteDemo = builder.Environment.IsDevelopment()
    && (OperatingSystem.IsLinux() || builder.Configuration.GetValue<bool>("Database:UseSqliteDemo"));
if (sqliteDemo)
    builder.Services.AddDbContext<BgrMainContext>(o => o.UseSqlite("Data Source=bgr-demo.db"));
else
    builder.Services.AddDbContext<BgrMainContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Michael")));
builder.Services.AddControllersWithViews();
builder.Services.AddDataProtection();
builder.Services.AddSingleton<PrototypeVotes>();
var app = builder.Build();
if (sqliteDemo)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BgrMainContext>();
    db.Database.EnsureCreated();
    if (!db.Games.Any())
    {
        var uno = new Game { Title = "Uno", ImagePath = "images/uno-logo.jpg", RulebookUrl = "https://service.mattel.com/instruction_sheets/W2085-Eng.pdf" };
        db.Games.AddRange(
            new Game { Title = "Catan", ImagePath = "images/catan-logo.jpg", RulebookUrl = "https://www.catan.com/sites/default/files/2021-06/catan_base_rules_2020_200707.pdf" },
            new Game { Title = "Trio", ImagePath = "images/trio-logo.jpg", RulebookUrl = "https://board-game-rules.com/wp-content/uploads/2025/01/trio_Official-Rules.pdf" },
            uno,
            new Game { Title = "Wingspan", ImagePath = "images/wingspan-logo.jpg", RulebookUrl = "https://board-game-rules.com/wp-content/uploads/2025/01/wingspan_Official-Rules.pdf" });
        var q1 = new Question { Game = uno, Username = "Alex R.", Header = "Can I play a wild card on another wild card?", Body = "A wild includes the standard and draw four cards.", UpvoteCount = 8 };
        var q2 = new Question { Game = uno, Username = "Emily A.", Header = "Can I stack draw two cards?", Body = "I have heard it is allowed, but am not sure.", UpvoteCount = 4 };
        db.Questions.AddRange(q1, q2);
        db.Answers.AddRange(
            new Answer { Question = q2, Username = "Jamie K.", Content = "House rule: Our group lets the next player stack another Draw Two if everyone agrees before the game.", UpvoteCount = 10 },
            new Answer { Question = q2, Username = "Morgan T.", Content = $"The next player draws two cards and loses their turn, so they can’t stack another Draw Two in response.\n{uno.RulebookUrl}#page=2", UpvoteCount = 15 });
        db.SaveChanges();
    }
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.Run();
