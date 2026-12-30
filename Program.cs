using RoboVagas;

Console.WriteLine("Iniciando RoboVagas...");

try
{
    using (var bot = new LinkedInBot())
    {
        bot.PerformLogin();
    }

    using (var infoVagas = new InfoVagas())
    {
        infoVagas.ExibirInfoVagas();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Erro inesperado na execução: {ex.Message}");
}
finally
{
    Console.WriteLine("\nProcesso finalizado. Pressione qualquer tecla para sair.");
    Console.ReadKey();
}
