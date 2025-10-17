using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PilhaDinamicaUndo.PilhaDinamica;

namespace PilhaDinamicaUndo
{
    public class EditorTexto
    {
        public PilhaDinamica Atual { get; set; }
        public PilhaDinamica Historico {  get; set; }

        public EditorTexto()
        {
            this.Historico = new PilhaDinamica();
        }

        public void Digitar(Mensagem texto)
        {
            this.Historico.Push(texto);
        }

        public void Desfazer()
        {
            this.Historico.Pop();
        }

        public void MostrarHistorico()
        {
            this.Historico.ExibirPilha();
        }

    }
}

