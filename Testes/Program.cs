using App.Models;

// Testes da conta, sem banco de dados e sem biblioteca de teste. Sai com código 1 se algum falhar.
var falhas = 0;

void Conferir<T>(string caso, T esperado, T obtido)
{
    var ok = EqualityComparer<T>.Default.Equals(esperado, obtido);
    if (!ok) falhas++;
    Console.WriteLine($"{(ok ? "ok   " : "FALHA")} {caso}: esperado {esperado}, obtido {obtido}");
}

ListaParede Conta(string largura, string altura, string portas = "0", string janelas = "0", string tipo = "9x19x19") =>
    ListaParede.Calcular(largura, altura, portas, janelas, tipo);

// Parede sem vão: 5 x 2,8 = 14 m²
var lisa = Conta("5", "2,8");
Conferir("sem vão, área", 14m, lisa.Area);
Conferir("sem vão, tijolos", 385, lisa.Tijolos);
Conferir("sem vão, sacos de cimento", 1, lisa.SacosCimento);
Conferir("sem vão, sacos de cal", 3, lisa.SacosCal);
Conferir("sem vão, latas de areia", 16, lisa.LatasAreia);

// Com uma porta e uma janela: 14 - 1,6 - 1,5 = 10,9 m²
var comVaos = Conta("5", "2,8", "1", "1");
Conferir("porta e janela, área", 10.9m, comVaos.Area);
Conferir("porta e janela, vãos no desenho", 2, comVaos.Vaos.Count);
Conferir("porta e janela, tijolos", 300, comVaos.Tijolos);
Conferir("porta e janela, sacos de cimento", 1, comVaos.SacosCimento);
Conferir("porta e janela, sacos de cal", 2, comVaos.SacosCal);
Conferir("porta e janela, latas de areia", 13, comVaos.LatasAreia);

// Perda de 10% sobre os tijolos: 4 m²
Conferir("perda, 100 tijolos viram 110", 110, Conta("4", "1").Tijolos);
Conferir("perda, 52 blocos viram 58", 58, Conta("4", "1", tipo: "14x19x39").Tijolos);

// Sacos para cima, sem sobrar saco quando a conta é exata: 20 m²
var vinte = Conta("10", "2");
Conferir("para cima, 60 kg de cimento", 2, vinte.SacosCimento);
Conferir("exato, 60 kg de cal", 3, vinte.SacosCal);
Conferir("para cima, 400 litros de areia", 23, vinte.LatasAreia);

// Vão maior que a parede: não há conta
foreach (var (caso, lista) in new[]
{
    ("duas portas mais largas que a parede", Conta("1", "2,5", "2")),
    ("porta mais alta que a parede", Conta("3", "1,5", "1")),
    ("porta do tamanho da parede", Conta("0,8", "2", "1"))
})
{
    Conferir($"{caso}, calculada", false, lista.Calculada);
    Conferir($"{caso}, tem aviso", true, lista.Erro != null);
    Conferir($"{caso}, tijolos", 0, lista.Tijolos);
}

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} falha(s).");
return falhas == 0 ? 0 : 1;
