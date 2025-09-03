using ScreenSound.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenSound.Filtros;
internal class LinqOrder
{
    public static void OrdenarPorArtista(List<Musica> musica)
    {
        var ArtistasOrdenados = musica.OrderBy(musica => 
            musica.Artist).Select(musica => musica.Artist).Distinct().ToList();
        Console.WriteLine("Artistas ordenados:");

        int contador = 1;
        foreach (var artista in ArtistasOrdenados)
        {
            Console.WriteLine($"{contador}. {artista}");
            contador++;
        }
    }

}
