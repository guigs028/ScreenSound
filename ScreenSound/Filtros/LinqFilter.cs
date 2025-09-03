using ScreenSound.Modelos;

namespace ScreenSound.Filtros;

internal class LinqFilter
{
    public static void FiltrarTodosOsGeneros(List<Musica> musicas)
    {
        var todosOsGeneros = musicas.Select(generos => 
            generos.Genre).Distinct().ToList();
        foreach (var genero in todosOsGeneros)
        {
            Console.WriteLine($"Generos: {genero}");
        }
    }

    public static void FiltrarArtistasPorGenero(List<Musica> musicas, string genero)
    {
        var artistasPorGenero = musicas.Where(musica =>
            musica.Genre.Contains(genero)).Select(musica => 
            musica.Artist).Distinct().ToList();
        Console.WriteLine($"Artistas do gênero {genero}:");
        
        int contador = 1;
        foreach (var artista in artistasPorGenero)
        {
            Console.WriteLine($"{contador}. {artista}");
            contador++;
        }
    }

    public static void FiltrarMusicasPorArtista(List<Musica>musicas, string artista)
    {
        var musicasPorArtista = musicas.Where(musica =>
            musica.Artist!.Contains(artista)).Select(musica =>
            musica.Name).ToList();
        Console.WriteLine($"Músicas do artista {artista}:");

        int contador = 1;
        foreach (var musica in musicasPorArtista)
        {
            Console.WriteLine($"{contador}. {musica}");
            contador++;
        }
    }

    public static void FiltrarMusicasPorAno(List<Musica>musicas, string ano)
    {
        var musicasFiltradasPorAno = musicas.Where(musicas =>
            musicas.Year == ano).Select(musicas =>
            musicas.Name).ToList();
        Console.WriteLine($"Músicas do ano {ano}:");

        int contador = 1;
        foreach (var musica in musicasFiltradasPorAno)
        {
            Console.WriteLine($"{contador}. {musica}");
            contador++;
        }
    }

    public static void FiltrarMusicasPorC(List<Musica> musicas)
    {
        var musicasFiltradasPorC = musicas.Where(musicas => 
        musicas.Key.Equals(1)).Select(musicas =>
        musicas.Name).ToList();
        Console.WriteLine("Músicas na key de C:");

        int contador = 1;
        foreach (var musica in musicasFiltradasPorC)
        {
            Console.WriteLine($"{contador}. {musica}");
            contador++;
        }
    }

}
