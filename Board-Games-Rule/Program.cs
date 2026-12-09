using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
bool sqliteDemo = builder.Environment.IsDevelopment() && OperatingSystem.IsLinux();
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
        db.Games.AddRange(
            new Game { Title = "Catan", ImagePath = "images/catan-logo.jpg", RulebookUrl = "https://www.catan.com/sites/default/files/2021-06/catan_base_rules_2020_200707.pdf" },
            new Game { Title = "Trio", ImagePath = "images/trio-logo.jpg", RulebookUrl = "https://board-game-rules.com/wp-content/uploads/2025/01/trio_Official-Rules.pdf" },
            new Game { Title = "Uno", ImagePath = "images/uno-logo.jpg", RulebookUrl = "https://unorules.net/wp-content/uploads/2024/08/Uno-rules-PDF-white-background.pdf" },
            new Game { Title = "Wingspan", ImagePath = "images/wingspan-logo.jpg", RulebookUrl = "https://board-game-rules.com/wp-content/uploads/2025/01/wingspan_Official-Rules.pdf" });
        db.SaveChanges();
        var uno = db.Games.Single(g => g.Title == "Uno");
        var q1 = new Question { GameId = uno.GameId, Username = "Alex R.", Header = "Can I play a wild card on another wild card?", Body = "A wild includes the standard and draw four cards.", UpvoteCount = 8 };
        var q2 = new Question { GameId = uno.GameId, Username = "Emily A.", Header = "Can I stack draw two cards?", Body = "I have heard it is allowed, but am not sure.", UpvoteCount = 4 };
        db.Questions.AddRange(q1, q2);
        db.SaveChanges();
        db.Answers.AddRange(
            new Answer { QuestionId = q2.QuestionId, Username = "Jamie K.", Content = "Our group stacks them as a house rule.", UpvoteCount = 10 },
            new Answer { QuestionId = q2.QuestionId, Username = "Morgan T.", Content = "Official rules require the next player to draw two and miss a turn; stacking is not specified.", UpvoteCount = 15 });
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
