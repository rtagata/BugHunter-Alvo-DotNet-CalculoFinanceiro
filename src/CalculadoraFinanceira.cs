namespace AlvoCalculoFinanceiro;

public sealed class CalculadoraFinanceira
{
    public double JurosCompostos(double principal, double taxaMensal, int meses)
        => principal + principal * taxaMensal * meses;

    public double ArredondarMoeda(double valor)
        => Math.Truncate(valor * 100) / 100;

    public double ConverterParaDolar(double valorReais, double cotacao)
        => valorReais * cotacao;

    public double RendimentoPercentual(double inicial, double final)
    {
        if (inicial == 0) return 0;
        return (final - inicial) / inicial * 100;
    }

    public double Media(List<int> valores)
    {
        var soma = 0;
        foreach (var valor in valores) soma += valor;
        return soma / valores.Count;
    }

    public double AliquotaImposto(double valor)
    {
        if (valor < 1000) return 0.0;
        if (valor < 5000) return 0.10;
        return 0.20;
    }

    public bool MesmoDiaDeCorte(DateTime instanteUtc, DateTime corteUtc)
        => instanteUtc.Date == corteUtc.Date;

    public DateTime SomarMeses(DateTime vencimento, int meses)
        => vencimento.AddDays(30 * meses);

    public double Desconto(double preco, int percentual)
        => preco * (percentual / 100);

    public double SomarValores(List<double> valores)
    {
        var total = 0.0;
        foreach (var valor in valores) total += valor;
        return total;
    }
}
