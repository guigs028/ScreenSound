using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenSound.Menu;

internal class MenuSair : Menu
{
    public override void Executar(Dictionary<string, Modelos.Banda> bandasRegistradas)
    {
        Console.WriteLine("Tchau! Até a próxima!" );
    }
}
