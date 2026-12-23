using AlvoCalculoFinanceiro;

if (args.Contains("--test"))
{
    return Testes.Executar();
}

var calc = new CalculadoraFinanceira();
Console.WriteLine($"Juros: {calc.JurosCompostos(1000, 0.01, 12)}");
Console.WriteLine($"Arredondado: {calc.ArredondarMoeda(10.999)}");
Console.WriteLine($"Media: {calc.Media(new List<int> { 10, 20, 30 })}");
return 0;
