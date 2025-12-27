var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var clientes = new List<Cliente>
{
    new Cliente { Id = 1, Nome = "Caio", Ativo = true },
    new Cliente { Id = 2, Nome = "Letícia", Ativo = true },
    new Cliente { Id = 3, Nome = "João", Ativo = false }
};
var transacoes = new List<Transacao>
{
    new Transacao { Id = 1, ClienteId = 1, Valor = 100.50m, Data = DateTime.Now.AddDays(-3) },
    new Transacao { Id = 2, ClienteId = 2, Valor = 200.00m, Data = DateTime.Now.AddDays(-10) },
    new Transacao { Id = 3, ClienteId = 1, Valor = 50.25m, Data = DateTime.Now.AddMonths(-1) }
};




app.MapGet("/dashboard", () =>
{
    var hoje = DateTime.Now;
    var inicioMes = new DateTime(hoje.Year, hoje.Month,1);
    var inicioProximoMes= inicioMes.AddMonths(1);

    var totalClientesAtivos = clientes.Count(c=>c.Ativo==true);
    var transacoesMes= transacoes.Where(t=> t.Data>=inicioMes && t.Data <inicioProximoMes).ToList();
    var totalTranscoesMes = transacoesMes.Count();
   
    var valorTransacoesMes = transacoesMes.Sum(t=>t.Valor);

    var dashboard = new
    {
        totalClientesAtivos,
        totalTranscoesMes,
        valorTransacoesMes
    };
    return Results.Ok(dashboard);
}

);
app.Run();

class Transacao
{
    public int Id{get;set;}
    public int ClienteId{get;set;}
    public decimal Valor{get;set;}
    public DateTime Data {get;set;}
}
class Cliente
{
    public int Id{get;set;}
    public string Nome{get;set;}="";
    public bool Ativo  {get;set;}=true;
}
