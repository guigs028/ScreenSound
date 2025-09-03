using ScreenSound.Filtros;
using ScreenSound.Modelos;
using System.Text.Json;

using (HttpClient client = new HttpClient())
{
    try
    {
        string response = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(response);
        LinqFilter.FiltrarMusicasPorC(musicas);

        //var musicasFavoritasGuigs = new MusicasPreferidas("Guilherme");

        //musicasFavoritasGuigs.AdicionarMusicaFav(musicas[0]);
        //musicasFavoritasGuigs.AdicionarMusicaFav(musicas[377]);
        //musicasFavoritasGuigs.AdicionarMusicaFav(musicas[4]);
        //musicasFavoritasGuigs.AdicionarMusicaFav(musicas[6]);
        //musicasFavoritasGuigs.AdicionarMusicaFav(musicas[1467]);

        //musicasFavoritasGuigs.ExibirMusicasFav();

        //musicasFavoritasGuigs.GerarArquivoJson();

        //musicas[1].ExibirDetalhes();
    }
    catch (Exception e)
    {
        Console.WriteLine("Erro ao acessar o serviço: " + e.Message);
    }
}
