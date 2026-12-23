namespace AlvoCalculoFinanceiro;

public static class Testes
{
    public static int Executar()
    {
        var calc = new CalculadoraFinanceira();
        Verificar(calc.ArredondarMoeda(10.50) == 10.50, "arredondamento basico");
        Verificar(calc.Media(new List<int> { 10, 20, 30 }) == 20, "media basica");
        Verificar(calc.AliquotaImposto(500) == 0.0, "faixa isenta");
        Verificar(calc.SomarValores(new List<double> { 1.0, 2.0 }) == 3.0, "soma basica");
        Console.WriteLine("Todos os testes passaram.");
        return 0;
    }

    private static void Verificar(bool condicao, string nome)
    {
        if (!condicao) throw new InvalidOperationException($"Teste falhou: {nome}");
        Console.WriteLine($"PASSOU: {nome}");
    }
}
