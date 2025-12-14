using TODOS.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession();
builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
//injection de depandances : Possibilité que nous pouvons donner à une classe  A de travailler Une instance de classe B ,sans l'instancier 
//yA3ni na9der nkhdm b session bla myhtaj 'instancier  haka kankhdmo ==>
// HttpContext.Session.SetString("clé", "valeur");


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();// verifier la presence de cookie de session Id dans la requete 
//si exist  --> recupurer la sesisoin 
//sinon crééer une nouvelle session 

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
