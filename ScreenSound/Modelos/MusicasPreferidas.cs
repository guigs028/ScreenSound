using System.Text.Json;

namespace ScreenSound.Modelos
{
    internal class MusicasPreferidas
    {
        public string Nome { get; set; }
        public List<Musica> MusicasFavoritasLista { get; set; }

        public MusicasPreferidas(string nome)
        {
            Nome = nome;
            MusicasFavoritasLista = new List<Musica>();
        }

        public void AdicionarMusicaFav(Musica musica)
        {
            MusicasFavoritasLista.Add(musica);
        }

        public void ExibirMusicasFav()
        {
            Console.WriteLine($"\nMúsicas favoritas de {Nome}:");
            foreach (var musica in MusicasFavoritasLista)
            {
                Console.WriteLine($"- {musica.Name} por {musica.Artist}");
            }
        }

        public void GerarArquivoJson()
        {
            string json = JsonSerializer.Serialize( new
            {
                Nome = Nome,
                MusicasFavoritas = MusicasFavoritasLista
            });
            string nomeArquivo = $"{Nome}_musicas_favoritas.json";

            //File.WriteAllText(nomeArquivo, json);
            //Console.WriteLine($"\nArquivo '{nomeArquivo}' gerado com sucesso! {Path.GetFullPath(nomeArquivo)}");
        }
    }
}
