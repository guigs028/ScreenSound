using System.Text.Json.Serialization;

namespace ScreenSound.Modelos;

internal class Musica
{
    [JsonPropertyName("song")]
    public string Name { get; set; }
    [JsonPropertyName("artist")]
    public string Artist { get; set; }
    [JsonPropertyName("duration_ms")]
    public int Duration { get; set; }
    [JsonPropertyName("genre")]
    public string Genre { get; set; }
    [JsonPropertyName("year")]
    public string Year { get; set; }
    [JsonPropertyName("key")]
    public int Key { get; set; }
    //public Musica(string nome, string artista, int duracao, string genero)
    //{
    //    Name = nome;
    //    Duration = duracao;
    //    Artist = artista;
    //    Genre = genero;
    //}

    public string GetKeyName()
    {
        return Key switch
        {
            1 => "C",
            2 => "C#",
            3 => "D",
            4 => "D#",
            5 => "E",
            6 => "F",
            7 => "F#",
            8 => "G",
            9 => "G#",
            10 => "A",
            11 => "A#",
            0 => "B",
            _ => "Desconhecido"
        };
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Nome: {Name}");
        Console.WriteLine($"Artista: {Artist}");
        Console.WriteLine($"Duração: {Duration/1000} seg");
        Console.WriteLine($"Gênero: {Genre}");
        Console.WriteLine($"Ano: {Year}");
        Console.WriteLine($"Key: {GetKeyName()}");
    }
}